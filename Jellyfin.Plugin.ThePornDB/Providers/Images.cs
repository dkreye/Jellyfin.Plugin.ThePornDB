using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Controller.Providers;
using MediaBrowser.Model.Entities;
using MediaBrowser.Model.Providers;
using ThePornDB.Helpers;

#if __EMBY__
using MediaBrowser.Common.Net;
using MediaBrowser.Model.Configuration;
#else
using System.Net.Http;
using MediaBrowser.Controller.Drawing;
#endif

namespace ThePornDB.Providers
{
    public class Images : IRemoteImageProvider
    {
#if !__EMBY__
        private readonly IImageProcessor imageProcessor;

        public Images(IImageProcessor imageProcessor)
        {
            this.imageProcessor = imageProcessor;
        }

#endif
        public string Name => Plugin.Instance.Name;

        public bool Supports(BaseItem item) => item is Movie;

        public IEnumerable<ImageType> GetSupportedImages(BaseItem item)
            => new List<ImageType>
            {
                ImageType.Primary,
                ImageType.Backdrop,
            };

#if __EMBY__
        public async Task<IEnumerable<RemoteImageInfo>> GetImages(BaseItem item, LibraryOptions libraryOptions, CancellationToken cancellationToken)
#else
        public async Task<IEnumerable<RemoteImageInfo>> GetImages(BaseItem item, CancellationToken cancellationToken)
#endif
        {
#if __EMBY__
            return await Base.GetImages(item, cancellationToken).ConfigureAwait(false);
#else
            var result = new List<RemoteImageInfo>();
            foreach (var image in await Base.GetImages(item, cancellationToken).ConfigureAwait(false))
            {
                // The background of some titles is the cover
                if (image.Type != ImageType.Backdrop || await this.IsLandscape(image.Url, cancellationToken).ConfigureAwait(false))
                {
                    result.Add(image);
                }
            }

            return result;
#endif
        }

#if __EMBY__
        public Task<HttpResponseInfo> GetImageResponse(string url, CancellationToken cancellationToken)
#else
        public Task<HttpResponseMessage> GetImageResponse(string url, CancellationToken cancellationToken)
#endif
        {
            return UGetImageResponse.SendAsync(url, cancellationToken);
        }

#if !__EMBY__

        private async Task<bool> IsLandscape(string url, CancellationToken cancellationToken)
        {
            var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            try
            {
                using (var response = await this.GetImageResponse(url, cancellationToken).ConfigureAwait(false))
                {
                    response.EnsureSuccessStatusCode();
                    var file = File.Create(path);
                    await using (file.ConfigureAwait(false))
                    {
                        await response.Content.CopyToAsync(file, cancellationToken).ConfigureAwait(false);
                    }
                }

                var size = this.imageProcessor.GetImageDimensions(path);
                Logger.Info($"Background {url}: {size.Width}x{size.Height}");

                return size.Width > size.Height;
            }
            catch (Exception e) when (!cancellationToken.IsCancellationRequested)
            {
                Logger.Error($"Background {url} is left out, its size is not known: \"{e.Message}\"");

                return false;
            }
            finally
            {
                File.Delete(path);
            }
        }
#endif
    }
}
