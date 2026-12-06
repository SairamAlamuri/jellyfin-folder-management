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

    [HttpPost("RemoveMissingLibraries")]
    public async Task<ActionResult<object>> RemoveMissingLibraries()
    {
        var virtualFolders = _libraryManager.GetVirtualFolders();
        int removedLibraries = 0;

        foreach (var vf in virtualFolders.ToList())
        {
            if (vf.Locations == null || vf.Locations.Length == 0) continue;

            var allMissing = vf.Locations.All(loc => !Directory.Exists(loc));

            if (allMissing)
            {
                await _libraryManager.RemoveVirtualFolder(vf.Name, true).ConfigureAwait(false);
                removedLibraries++;
            }
        }

        return Ok(new { removed = removedLibraries });
    }

    [HttpPost("RemoveAllSubfolderLibraries")]
    public async Task<ActionResult<object>> RemoveAllSubfolderLibraries()
    {
        var virtualFolders = _libraryManager.GetVirtualFolders();
        int removedLibraries = 0;

        foreach (var vf in virtualFolders.ToList())
        {
            await _libraryManager.RemoveVirtualFolder(vf.Name, true).ConfigureAwait(false);
            removedLibraries++;
        }

        return Ok(new { removed = removedLibraries });
    }
}
