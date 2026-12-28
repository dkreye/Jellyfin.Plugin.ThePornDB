#if !__EMBY__
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Jellyfin.Data.Enums;
using MediaBrowser.Controller.Collections;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.IO;
using ThePornDB.Helpers;
using ThePornDB.Providers;

namespace ThePornDB.LibraryTasks
{
    /// <summary>
    /// Puts all matched items into the collections of their studios after a library scan.
    /// </summary>
    public class StudioCollections : ILibraryPostScanTask
    {
        private const string FolderSuffix = " [boxset]";

        private readonly ILibraryManager libraryManager;

        private readonly ICollectionManager collectionManager;

        private readonly IFileSystem fileSystem;

        public StudioCollections(ILibraryManager libraryManager, ICollectionManager collectionManager, IFileSystem fileSystem)
        {
            this.libraryManager = libraryManager;
            this.collectionManager = collectionManager;
            this.fileSystem = fileSystem;
        }

        /// <summary>
        /// Gets a value indicating whether to run after the scan of a single library as well. Only Jellyfin+ knows this member
        /// of the interface. It has to be virtual, so that the runtime finds it without the compiler knowing it.
        /// </summary>
        public virtual bool RunAfterLibraryRefresh => true;

        public async Task Run(IProgress<double> progress, CancellationToken cancellationToken)
        {
            var configuration = Plugin.Instance.Configuration;
            if (!configuration.CreateStudioCollections)
            {
                return;
            }

            var items = this.libraryManager
                .GetItemList(new InternalItemsQuery { IncludeItemTypes = [BaseItemKind.Movie], IsVirtualItem = false })
                .Where(o => o.ProviderIds.ContainsKey(Plugin.Instance.Name));
            if (configuration.CollectionType != Configuration.CollectionType.All)
            {
                var (prefixID, _, _) = Base.GetSettings((SceneType)configuration.CollectionType);
                items = items.Where(o => o.ProviderIds[Plugin.Instance.Name].StartsWith(prefixID, StringComparison.OrdinalIgnoreCase));
            }

            // Studios with the same alias share a collection
            var aliases = new CollectionAliases(configuration.CollectionAliases);
            var collections = items
                .SelectMany(o => o.Studios
                    .Where(studio => !string.IsNullOrWhiteSpace(studio))
                    .Select(aliases.GetName)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Select(name => (Name: name, o.Id)))
                .GroupBy(o => o.Name, o => o.Id, StringComparer.OrdinalIgnoreCase)
                .Where(o => o.Count() >= configuration.CollectionMinSize)
                .ToList();

            var existing = this.libraryManager.GetItemList(new InternalItemsQuery
            {
                IncludeItemTypes = [BaseItemKind.BoxSet],
                CollapseBoxSetItems = false,
                Recursive = true,
            });

            foreach (var (idx, collection) in collections.WithIndex())
            {
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    var boxSet = this.Find(existing, collection.Key);
                    if (boxSet is null)
                    {
                        await this.collectionManager.CreateCollectionAsync(new CollectionCreationOptions
                        {
                            Name = collection.Key,
                            ItemIdList = collection.Select(o => o.ToString()).ToArray(),
                        }).ConfigureAwait(false);
                    }
                    else
                    {
                        // Only adds those that are missing
                        await this.collectionManager.AddToCollectionAsync(boxSet.Id, collection).ConfigureAwait(false);
                    }
                }
                catch (Exception e)
                {
                    Logger.Error($"Collection \"{collection.Key}\" error: \"{e}\"");
                }

                progress.Report((idx + 1) * 100d / collections.Count);
            }
        }

        /// <summary>
        /// Finds the collection by its folder, as it may have been renamed, or else by its name.
        /// </summary>
        private BaseItem Find(IReadOnlyList<BaseItem> collections, string name)
        {
            var folder = this.fileSystem.GetValidFilename(name) + FolderSuffix;

            // Jellyfin+ makes collections from tags in folders of their own
            return collections.FirstOrDefault(o => string.Equals(Path.GetFileName(o.Path), folder, StringComparison.OrdinalIgnoreCase))
                ?? collections.FirstOrDefault(o => string.Equals(o.Name, name, StringComparison.OrdinalIgnoreCase) && o.Path?.EndsWith(" [tag]" + FolderSuffix, StringComparison.Ordinal) != true);
        }
    }
}
#endif
