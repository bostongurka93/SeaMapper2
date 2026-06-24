using System.Threading.Tasks;
using Avalonia.Platform.Storage;
using Avalonia.Controls;
using Avalonia.Media;

namespace SeaMapper2.res.Services
{
    public interface IFilesService
    {
        public Task<IStorageFile?> OpenFileAsync(string title, string[]? allowedExtensions, string fileType, bool allowMultiple);
        public Task<IStorageFile?> SaveFileAsync(string title, string fileType, string[]? suggestedFiletype = null, string suggestedFilename = "");
    }
    public class FilesService : IFilesService
    {
        private readonly Window _target;

        public FilesService(Window target)
        {
            _target = target;
        }

        public async Task<IStorageFile?> OpenFileAsync(string title, string[]? allowedExtensions, string fileType, bool allowMultiple)
        {
            var options = new FilePickerOpenOptions
            {
                Title = title,
                AllowMultiple = allowMultiple
            };

            if (allowedExtensions != null && allowedExtensions.Length > 0)
            {
                options.FileTypeFilter = new FilePickerFileType[] { new(fileType) { Patterns = allowedExtensions }, FilePickerFileTypes.All };
            }

            var files = await _target.StorageProvider.OpenFilePickerAsync(options);

            return files.Count >= 1 ? files[0] : null;
        }

        public async Task<IStorageFile?> SaveFileAsync(string title, string fileType, string[]? suggestedFiletype = null, string suggestedFilename = "")
        {
            var options = new FilePickerSaveOptions
            {
                Title = title,
            };

            if (suggestedFiletype != null && suggestedFiletype.Length > 0)
            {
                options.FileTypeChoices = new FilePickerFileType[] { new(fileType) { Patterns = suggestedFiletype }, FilePickerFileTypes.All };
            }
            if (suggestedFilename != null && suggestedFilename.Length > 0)
            {
                options.SuggestedFileName = suggestedFilename;
            }

            return await _target.StorageProvider.SaveFilePickerAsync(options);
        }
    }
}