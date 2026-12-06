namespace PharmacyManagement.Helpers
{
    /// <summary>
    /// Keeps the medicine pictures in an "Images" folder next to the .exe.
    /// The database only stores the FILE NAME (Medicines.ImagePath), never the full path,
    /// so the application folder can be moved without breaking the pictures.
    /// </summary>
    public static class MedicineImageStore
    {
        /// <summary>Largest picture file that is accepted (5 MB).</summary>
        public const long MaxFileSize = 5 * 1024 * 1024;

        /// <summary>Filter for the OpenFileDialog.</summary>
        public const string DialogFilter = "Pictures (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };

        /// <summary>Full path of the Images folder.</summary>
        public static string FolderPath
        {
            get { return Path.Combine(AppContext.BaseDirectory, "Images"); }
        }

        /// <summary>Full path of a stored picture. Only the file name part is used, so the result is always inside the Images folder.</summary>
        public static string GetFullPath(string fileName)
        {
            return Path.Combine(FolderPath, Path.GetFileName(fileName));
        }

        /// <summary>
        /// Checks a file chosen by the user. Returns null when it can be used,
        /// otherwise the reason why not (to show in a warning).
        /// </summary>
        public static string CheckFile(string sourcePath)
        {
            if (string.IsNullOrWhiteSpace(sourcePath) || !File.Exists(sourcePath))
            {
                return "The picture file was not found.";
            }

            string extension = Path.GetExtension(sourcePath).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                return "Please choose a JPG, PNG, BMP or GIF picture.";
            }

            if (new FileInfo(sourcePath).Length > MaxFileSize)
            {
                return "The picture is too large. The maximum size is 5 MB.";
            }

            using (Image image = LoadFromFile(sourcePath))
            {
                if (image == null)
                {
                    return "The file could not be opened as a picture.";
                }
            }

            return null;
        }

        /// <summary>
        /// Copies the picture into the Images folder under a new unique name
        /// and returns that file name (the value to store in ImagePath).
        /// </summary>
        public static string Save(string sourcePath)
        {
            Directory.CreateDirectory(FolderPath);

            // A Guid makes the name unique, so two pictures called "photo.jpg" never overwrite each other.
            string fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(sourcePath).ToLowerInvariant();
            File.Copy(sourcePath, GetFullPath(fileName));
            return fileName;
        }

        /// <summary>
        /// Loads a stored picture. Returns null when there is no picture, or the
        /// file is missing or damaged - a missing picture is never an error.
        /// </summary>
        public static Image Load(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return null;
            }
            return LoadFromFile(GetFullPath(fileName));
        }

        /// <summary>
        /// Loads a picture file WITHOUT keeping the file locked: the bytes are read
        /// into memory and the picture is copied into a new Bitmap. Returns null on any problem.
        /// </summary>
        public static Image LoadFromFile(string fullPath)
        {
            try
            {
                if (!File.Exists(fullPath))
                {
                    return null;
                }

                byte[] bytes = File.ReadAllBytes(fullPath);
                using (MemoryStream stream = new MemoryStream(bytes))
                using (Image original = Image.FromStream(stream))
                {
                    return new Bitmap(original);    // independent copy; stream and file can be closed
                }
            }
            catch (Exception)
            {
                // Not a picture, no permission, file in use, ... : simply show no picture.
                return null;
            }
        }

        /// <summary>True when the stored picture file exists.</summary>
        public static bool Exists(string fileName)
        {
            return !string.IsNullOrWhiteSpace(fileName) && File.Exists(GetFullPath(fileName));
        }

        /// <summary>Removes a stored picture that is no longer used. Problems are ignored: a left-over file does no harm.</summary>
        public static void Delete(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return;
            }

            try
            {
                File.Delete(GetFullPath(fileName));
            }
            catch (Exception)
            {
                // ignored on purpose
            }
        }
    }
}
