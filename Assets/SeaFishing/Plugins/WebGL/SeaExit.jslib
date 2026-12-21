mergeInto(LibraryManager.library, {
  SeaFishingExit: function () {
    FS.syncfs(false, function (error) {
      window.dispatchEvent(new CustomEvent('sea-fishing-exit', { detail: !error }));
    });
  }
});
