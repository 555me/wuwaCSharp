namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class ICustomTextGmT
{
	public EGmCommand Type { get; set; }

	public string Text { get; set; }

	public ICustomTextGmT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		Text = null;
	}
}
