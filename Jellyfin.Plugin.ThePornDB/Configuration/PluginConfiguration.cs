#if __EMBY__
using Emby.Web.GenericEdit;
#else
using MediaBrowser.Model.Plugins;
#endif

namespace ThePornDB.Configuration
{
    public enum OrderStyle
    {
        Default = 0,
        DistanceByTitle = 1,
    }

    public enum TagStyle
    {
        Genre = 0,
        Tag = 1,
        Disabled = 2,
    }

    public enum CollectionType
    {
        Scene = 0,
        Movie = 1,
        JAV = 2,
        All = 3,
    }

    public enum StudioStyle
    {
        Site = 0,
        Network = 1,
        All = 2,
        Parent = 3,
    }

    public enum ScenesImageStyle
    {
        Poster = 0,
        Background = 1,
    }

    public enum ActorsOverviewStyle
    {
        None = 0,
        Default = 1,
        CustomExtras = 2,
    }

    public enum ActorsRoleStyle
    {
        None = 0,
        Gender = 1,
        NameByScene = 2,
    }

    public enum ActorsImageStyle
    {
        Poster = 0,
        Face = 1,
    }

#if __EMBY__
    public class PluginConfiguration : EditableOptionsBase
    {
#else
    public class PluginConfiguration : BasePluginConfiguration
    {
#endif
        /// <summary>
        /// The default format of the titles of scenes.
        /// </summary>
        public const string DefaultTitleScene = "{title} [{studio}]";

        /// <summary>
        /// The default format of the titles of movies and JAV.
        /// </summary>
        public const string DefaultTitle = "{title}";

        /// <summary>
        /// The default format of the text about actors. Without HTML, not every client shows it.
        /// </summary>
        public const string DefaultActorsOverview = "{bio}\n\n- Geboren: {birthday}, {birthplace}\n- Maße: {measurements}\n- Tattoos: {tattoos}\n- Piercings: {piercings}";

        public PluginConfiguration()
        {
            this.MetadataAPIToken = string.Empty;

            this.UseFilePath = true;
            this.UseOSHash = true;

            this.OrderStyle = OrderStyle.Default;
            this.TagStyle = TagStyle.Tag;

            this.OfficialRating = "XXX";
            this.Genre = "Porno";

            this.AddCollectionOnSite = false;

            this.CreateStudioCollections = true;
            this.CollectionType = CollectionType.All;
            this.CollectionAliases = string.Empty;

            this.StudioStyle = StudioStyle.Site;

            this.UseCustomTitle = false;
            this.CustomTitle = DefaultTitleScene;
            this.CustomTitleMovie = DefaultTitle;
            this.CustomTitleJAV = DefaultTitle;

            this.DisableMediaAutoIdentify = false;
            this.DisableActorsAutoIdentify = false;
            this.DisableMaleActors = false;
            this.DisableActors = false;
            this.DisableDirectors = false;
            this.DisableGenres = false;

            this.ScenesImage = ScenesImageStyle.Poster;

            this.AddDisambiguation = true;
            this.ActorsRole = ActorsRoleStyle.Gender;
            this.ActorsImage = ActorsImageStyle.Poster;
            this.ActorsOverview = ActorsOverviewStyle.Default;
            this.ActorsOverviewFormat = DefaultActorsOverview;
        }

#if __EMBY__
        public override string EditorTitle => Plugin.Instance.Name;
#endif

        public string MetadataAPIToken { get; set; }

        public bool UseFilePath { get; set; }

        public bool UseOSHash { get; set; }

        public OrderStyle OrderStyle { get; set; }

        public TagStyle TagStyle { get; set; }

        /// <summary>
        /// Gets or sets the parental rating of every match, none if empty.
        /// </summary>
        public string OfficialRating { get; set; }

        /// <summary>
        /// Gets or sets the genre every match gets in addition, none if empty.
        /// </summary>
        public string Genre { get; set; }

        public bool AddCollectionOnSite { get; set; }

        public bool CreateStudioCollections { get; set; }

        public CollectionType CollectionType { get; set; }

        /// <summary>
        /// Gets or sets the mappings from studios to collections, one "pattern:name" per line.
        /// </summary>
        public string CollectionAliases { get; set; }

        public StudioStyle StudioStyle { get; set; }

        public bool UseCustomTitle { get; set; }

        /// <summary>
        /// Gets or sets the format of the titles of scenes, the default if empty.
        /// </summary>
        public string CustomTitle { get; set; }

        /// <summary>
        /// Gets or sets the format of the titles of movies, the default if empty.
        /// </summary>
        public string CustomTitleMovie { get; set; }

        /// <summary>
        /// Gets or sets the format of the titles of JAV, the default if empty.
        /// </summary>
        public string CustomTitleJAV { get; set; }

        public bool DisableMediaAutoIdentify { get; set; }

        public bool DisableActorsAutoIdentify { get; set; }

        public bool DisableMaleActors { get; set; }

        public bool DisableActors { get; set; }

        public bool DisableDirectors { get; set; }

        public bool DisableGenres { get; set; }

        public ScenesImageStyle ScenesImage { get; set; }

        public bool AddDisambiguation { get; set; }

        public ActorsRoleStyle ActorsRole { get; set; }

        public ActorsImageStyle ActorsImage { get; set; }

        public ActorsOverviewStyle ActorsOverview { get; set; }

        public string ActorsOverviewFormat { get; set; }
    }
}
