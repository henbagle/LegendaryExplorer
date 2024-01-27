#nullable enable
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using LegendaryExplorerCore.Gammtek.Extensions.Collections.Generic;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Unreal.BinaryConverters;

namespace LegendaryExplorer.UserControls.ExportLoaderControls.PlotEditor.ViewModels;

public class BioCodexMapViewModel : ObservableObject
{
    private ExportEntry export;

    public BioCodexMapViewModel(ExportEntry exp)
    {
        export = exp;
        UpdateData();
    }
    
    public ObservableCollection<BioCodexSection> Sections = new();

    private BioCodexSection? selectedSection;

    public BioCodexSection? SelectedSection
    {
        get => selectedSection;
        set => SetProperty(ref selectedSection, value);
    }
    
    public ObservableCollection<BioCodexPage> Pages = new();

    private BioCodexPage? selectedPage;

    public BioCodexPage? SelectedPage
    {
        get => selectedPage;
        set => SetProperty(ref selectedPage, value);
    }

    private void UpdateData()
    {
        var map = ObjectBinary.From<BioCodexMap>(export);
        Sections.ReplaceAll(map.Sections);
        Pages.ReplaceAll(map.Pages);
        if (SelectedSection != null)
        {
            SelectedSection = Sections.FirstOrDefault(s => s.ID == SelectedSection.ID);
        }
        
        if (SelectedPage != null)
        {
            SelectedPage = Pages.FirstOrDefault(s => s.ID == SelectedPage.ID);
        }
    }
}