mergeInto(LibraryManager.library, {
  ReportScore: function (score, lines, level) {
    if (window.submitTetrisScore) {
      window.submitTetrisScore(score, lines, level);
    }
  }
});