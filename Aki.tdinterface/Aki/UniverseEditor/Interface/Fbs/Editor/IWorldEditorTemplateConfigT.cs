namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IWorldEditorTemplateConfigT
{
	public string Icon { get; set; }

	public EZoomType ZoomType { get; set; }

	public string MainType { get; set; }

	public string SubType { get; set; }

	public string Tags { get; set; }

	public IWorldEditorTemplateConfigT()
	{
		Icon = null;
		ZoomType = EZoomType.Default;
		MainType = null;
		SubType = null;
		Tags = null;
	}
}
