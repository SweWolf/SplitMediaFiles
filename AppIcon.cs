using System.Reflection;

namespace SplitMediaFiles
{
    /// <summary>
    /// Loads the application icon from the copy embedded in the executable
    /// (Resources\SplitMediaFiles.ico), so it also works in the single-file release.
    /// </summary>
    internal static class AppIcon
    {
        private const string ResourceName = "SplitMediaFiles.Resources.SplitMediaFiles.ico";

        /// <summary>The icon in its default size, or null if it can't be loaded.</summary>
        public static Icon? Load() => Load(null);

        /// <summary>The icon in the given size (e.g. 48 for the About window), or null if it can't be loaded.</summary>
        public static Icon? Load(Size? size)
        {
            try
            {
                using Stream? stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourceName);
                if (stream == null) return null;
                return size is Size s ? new Icon(stream, s) : new Icon(stream);
            }
            catch
            {
                return null;
            }
        }
    }
}
