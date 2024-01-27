using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;
using LegendaryExplorerCore.Unreal.BinaryConverters;

namespace LegendaryExplorer.UserControls.ExportLoaderControls.PlotEditor.ViewModels;

public class BioCodexSectionViewModel : ObservableRecipient, IRecipient<PropertyChangedMessage<BioCodexSection>>
{
    private BioCodexSection section;

    public BioCodexSection Section
    {
        get => section;
        private set => SetProperty(ref section, value);
    }

    public BioCodexSectionViewModel(BioCodexSection section) => this.section = section;

    public int Title
    {
        get => section.Title;
        set => SetProperty(section.Title, value, section, (s, i) => s.Title = i);
    }
    
    public int Description
    {
        get => section.Description;
        set => SetProperty(section.Description, value, section, (s, i) => s.Description = i);
    }
    
    public bool IsPrimary
    {
        get => section.IsPrimary;
        set => SetProperty(section.IsPrimary, value, section, (s, i) => s.IsPrimary = i);
    }
    
    public int TextureIndex
    {
        get => section.TextureIndex;
        set => SetProperty(section.TextureIndex, value, section, (s, i) => s.TextureIndex = i);
    }
    
    public int Priority
    {
        get => section.Priority;
        set => SetProperty(section.Priority, value, section, (s, i) => s.Priority = i);
    }
    
    public int CodexSound
    {
        get => section.CodexSound;
        set => SetProperty(section.CodexSound, value, section, (s, i) => s.CodexSound= i);
    }

    public void Receive(PropertyChangedMessage<BioCodexSection> message)
    {
        Section = message.NewValue;
    }
}