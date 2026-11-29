namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IEditorIndentationDisplaySettingT
{
	public bool EnabledShowStructureIndentLine { get; set; }

	public bool EnabledShowStructureBlock { get; set; }

	public bool EnabledShowArrayElementPrefixLine { get; set; }

	public float BaseGray { get; set; }

	public float MaxGray { get; set; }

	public int MaxDepth { get; set; }

	public float SameLevelChangeStrength { get; set; }

	public IEditorIndentationDisplaySettingT()
	{
		EnabledShowStructureIndentLine = false;
		EnabledShowStructureBlock = false;
		EnabledShowArrayElementPrefixLine = false;
		BaseGray = 0f;
		MaxGray = 0f;
		MaxDepth = 0;
		SameLevelChangeStrength = 0f;
	}
}
