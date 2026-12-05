using MediaBrowser.Controller.Library;
using Microsoft.AspNetCore.Mvc;

namespace SubfolderLibrarySync.Api;

[ApiController]
[Route("FolderManagement")]
public class FolderManagementController : ControllerBase
{
    private readonly ILibraryManager _libraryManager;

    public FolderManagementController(ILibraryManager libraryManager)
    {
        _libraryManager = libraryManager;
    }

    [HttpPost("RemoveAllSubfolderLibraries")]
    public async Task<ActionResult<object>> RemoveAllSubfolderLibraries([FromQuery] bool deleteFromDisk = false)
    {
        var config = Plugin.Instance?.Configuration;
        if (config == null || string.IsNullOrWhiteSpace(config.ParentFolderPath) || !Directory.Exists(config.ParentFolderPath))
        {
            return BadRequest(new { message = "Parent folder path is not configured or does not exist." });
        }

        var parentFullPath = Path.GetFullPath(config.ParentFolderPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        var virtualFolders = _libraryManager.GetVirtualFolders();
        int removedLibraries = 0;
        int deletedFolders = 0;

        foreach (var vf in virtualFolders.ToList())
        {
            if (vf.Locations == null || vf.Locations.Length == 0) continue;

            var isManagedChild = vf.Locations.All(loc =>
            {
                var normalizedLoc = Path.GetFullPath(loc).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                var parentOfLoc = Path.GetDirectoryName(normalizedLoc);
                return string.Equals(parentOfLoc, parentFullPath, StringComparison.OrdinalIgnoreCase);
            });

            if (isManagedChild)
            {
                await _libraryManager.RemoveVirtualFolder(vf.Name, true).ConfigureAwait(false);
                removedLibraries++;
            }
        }

        if (deleteFromDisk)
        {
            foreach (var dir in Directory.GetDirectories(parentFullPath))
            {
                Directory.Delete(dir, true);
                deletedFolders++;
            }
        }

        return Ok(new { removed = removedLibraries, deletedFolders = deletedFolders });
    }
}
