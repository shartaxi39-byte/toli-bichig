using System.ComponentModel;

namespace WinFormsApp2;

/// <summary>Shows the built-in examples on the design surface without opening the user's database.</summary>
public class DictionaryPreviewGrid : DataGridView
{
    private bool previewAdded;

    public override ISite? Site
    {
        get => base.Site;
        set
        {
            base.Site = value;
            AddDesignPreview();
        }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        AddDesignPreview();
    }

    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        AddDesignPreview();
    }

    private void AddDesignPreview()
    {
        if (previewAdded || Columns.Count != 4 ||
            !(DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)) return;
        previewAdded = true;
        int id = 1;
        foreach (var word in DictionaryStore.Seed)
            Rows.Add(id++, word.English, word.Mongolian, word.Russian);
        ClearSelection();
    }
}