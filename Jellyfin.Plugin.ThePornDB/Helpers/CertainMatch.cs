using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using MediaBrowser.Controller.Providers;
using ThePornDB.Helpers.Utils;
using ThePornDB.Models;

namespace ThePornDB.Helpers
{
    /// <summary>
    /// Finds the search result that surely is the file, so that nobody has to check it.
    /// </summary>
    internal sealed class CertainMatch
    {
        private const double MinSimilarity = 0.6;

        // "Site - 2016-10-20 - {Performer, Performer} - Title" or similar
        private static readonly Regex DatedName = new Regex(@"^(?<site>.*?)[\s._-]*(?<!\d)(?<date>(?:19|20)\d{2}[-._ ]\d{2}[-._ ]\d{2})(?!\d)[\s._-]*(?<rest>.*)$", RegexOptions.Compiled);

        private static readonly Regex Brackets = new Regex(@"\{[^}]*\}|\[[^\]]*\]", RegexOptions.Compiled);

        private readonly string oshash;

        private readonly int? year;

        private readonly string site;

        private readonly DateTime? date;

        private readonly string rest;

        private readonly string[] titles;

        private readonly CollectionAliases aliases;

        /// <summary>
        /// Initializes a new instance of the <see cref="CertainMatch"/> class.
        /// </summary>
        /// <param name="info">What is known of the item.</param>
        /// <param name="oshash">The hash of the file, or an empty string.</param>
        public CertainMatch(MovieInfo info, string oshash)
        {
            this.oshash = oshash;
            this.year = info.Year;
            this.aliases = new CollectionAliases(Plugin.Instance.Configuration.CollectionAliases);

            var fileName = string.IsNullOrEmpty(info.Path) ? info.Name : Path.GetFileNameWithoutExtension(info.Path);
            var match = DatedName.Match(fileName ?? string.Empty);
            if (match.Success
                && DateTime.TryParseExact(Regex.Replace(match.Groups["date"].Value, "[._ ]", "-"), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
            {
                this.site = match.Groups["site"].Value;
                this.date = parsedDate;
                this.rest = Normalize(match.Groups["rest"].Value);
                fileName = match.Groups["rest"].Value;
            }

            this.titles = new[] { Brackets.Replace(fileName ?? string.Empty, " "), info.Name }
                .Select(Normalize)
                .Where(o => o.Length > 0)
                .Distinct()
                .ToArray();
        }

        /// <summary>
        /// Gets the search text for all items of the site on that day, or null if the file name does not tell them.
        /// </summary>
        public string SiteAndDate
        {
            get
            {
                var name = Normalize(this.site);
                return this.date.HasValue && name.Length > 0 ? $"{name}.{this.date.Value:yyyy-MM-dd}" : null;
            }
        }

        /// <summary>
        /// Finds the certain match.
        /// </summary>
        /// <param name="results">The search results.</param>
        /// <returns>The match, or null if none is certain.</returns>
        public Scene? Find(IReadOnlyCollection<Scene> results)
        {
            if (!string.IsNullOrEmpty(this.oshash))
            {
                foreach (var result in results)
                {
                    if (result.Hashes?.Any(o => string.Equals(o.Type, "OSHASH", StringComparison.OrdinalIgnoreCase) && string.Equals(o.Value, this.oshash, StringComparison.OrdinalIgnoreCase)) == true)
                    {
                        return result;
                    }
                }
            }

            List<Scene> certain;
            if (this.date.HasValue)
            {
                // Some sites have several releases on one day
                var sameDay = results
                    .Where(o => o.Date?.Date == this.date && this.IsSite(o.Site))
                    .Select(o => (Scene: o, Similarity: this.GetSimilarity(o.Title)))
                    .OrderByDescending(o => o.Similarity)
                    .ToList();
                certain = sameDay.Count > 0 && sameDay[0].Similarity >= MinSimilarity
                    ? new List<Scene> { sameDay[0].Scene }
                    : sameDay.Select(o => o.Scene).Where(this.HasPerformer).ToList();
            }
            else
            {
                certain = results
                    .Where(o => this.titles.Contains(Normalize(o.Title)) && (!this.year.HasValue || !o.Date.HasValue || o.Date.Value.Year == this.year))
                    .ToList();
            }

            return certain.Count == 1 ? certain[0] : (Scene?)null;
        }

        private static string Normalize(string text)
            => new string((text ?? string.Empty)
                .Normalize(NormalizationForm.FormD)
                .Where(char.IsLetterOrDigit)
                .Select(char.ToLowerInvariant)
                .ToArray());

        private static bool IsPartOf(string part, string text, int minLength)
            => part.Length >= minLength && text.Contains(part, StringComparison.Ordinal);

        private bool IsSite(Site result)
        {
            var own = new[] { this.site, this.aliases.GetName(this.site) }.Select(Normalize).ToList();

            return new[] { result.Name, result.Parent?.Name, result.Network?.Name }
                .Where(o => !string.IsNullOrEmpty(o))
                .SelectMany(o => new[] { Normalize(o), Normalize(this.aliases.GetName(o)) })
                .Any(o => own.Any(i => i == o || IsPartOf(i, o, 4) || IsPartOf(o, i, 4)));
        }

        private double GetSimilarity(string title)
        {
            var normalized = Normalize(title);
            if (normalized.Length == 0)
            {
                return 0;
            }

            return this.titles
                .Select(o => IsPartOf(normalized, o, 8) || IsPartOf(o, normalized, 8)
                    ? 1
                    : 1 - ((double)LevenshteinDistance.Calculate(o, normalized) / Math.Max(o.Length, normalized.Length)))
                .DefaultIfEmpty(0)
                .Max();
        }

        private bool HasPerformer(Scene result)
            => result.Performers?.Any(o => IsPartOf(Normalize(o.Name), this.rest, 5) || IsPartOf(Normalize(o.Parent?.Name), this.rest, 5)) == true;
    }
}
