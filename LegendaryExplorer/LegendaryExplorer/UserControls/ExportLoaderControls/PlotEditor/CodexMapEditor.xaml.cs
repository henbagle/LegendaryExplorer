using LegendaryExplorerCore.Packages;

namespace LegendaryExplorer.UserControls.ExportLoaderControls.PlotEditor;

public partial class CodexMapEditor
{
    public CodexMapEditor() : base("Codex Map Editor")
    {
        InitializeComponent();
    }

    public override bool CanParse(ExportEntry exportEntry) => !exportEntry.IsDefaultObject 
                                                              && exportEntry.ClassName == "BioCodexMap";

    public override void LoadExport(ExportEntry exportEntry)
    {
        CurrentLoadedExport = exportEntry;
    }

    public override void UnloadExport()
    {
        CurrentLoadedExport = null;
    }

    public override void PopOut()
    {
        if (CurrentLoadedExport != null)
        {
            ExportLoaderHostedWindow elhw = new ExportLoaderHostedWindow(new CodexMapEditor(), CurrentLoadedExport)
            {
                Title = $"Codex Map Editor - {CurrentLoadedExport.UIndex} {CurrentLoadedExport.InstancedFullPath} - {CurrentLoadedExport.FileRef.FilePath}"
            };
            elhw.Show();
        }
    }

    public override void Dispose()
    {
    }
}