using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace ThePornDB.Helpers
{
    /// <summary>
    /// Maps the names of studios to the names of their collections, so that similar ones share a collection.
    /// </summary>
    internal sealed class CollectionAliases
    {
        private readonly List<(string Text, Regex Pattern, string Name)> aliases = new List<(string Text, Regex Pattern, string Name)>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CollectionAliases"/> class.
        /// </summary>
        /// <param name="mappings">One mapping "pattern:name" per line. The last colon separates, the pattern may have others.</param>
        public CollectionAliases(string mappings)
        {
            foreach (var line in (mappings ?? string.Empty).Split('\n').Select(o => o.Trim().Trim('"')).Where(o => o.Length > 0))
            {
                var separator = line.LastIndexOf(':');
                var text = separator < 0 ? string.Empty : line.Substring(0, separator).Trim();
                var name = line.Substring(separator + 1).Trim();
                if (text.Length == 0 || name.Length == 0)
                {
                    Logger.Warning($"Collection alias \"{line}\" is ignored, it has to be \"pattern:name\"");
                    continue;
                }

                Regex pattern = null;
                try
                {
                    pattern = new Regex($"^(?:{text})$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
                }
                catch (ArgumentException e)
                {
                    Logger.Warning($"Collection alias \"{line}\" is only used as plain text: {e.Message}");
                }

                this.aliases.Add((text, pattern, name));
            }
        }

        /// <summary>
        /// Gets the name of the collection of a studio.
        /// </summary>
        /// <param name="studio">The name of the studio.</param>
        /// <returns>The name of the first mapping whose pattern is the whole name of the studio, as plain text or as regular expression. Else the name of the studio.</returns>
        public string GetName(string studio)
        {
            foreach (var (text, pattern, name) in this.aliases)
            {
                if (string.Equals(text, studio, StringComparison.OrdinalIgnoreCase) || pattern?.IsMatch(studio) == true)
                {
                    return name;
                }
            }

            return studio;
        }
    }
}
