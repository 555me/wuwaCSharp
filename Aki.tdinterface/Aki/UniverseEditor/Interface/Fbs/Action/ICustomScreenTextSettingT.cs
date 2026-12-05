namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICustomScreenTextSettingT
{
	public bool IsShowTextInfo { get; set; }

	public string TidTextContent { get; set; }

	public byte NullMask { get; set; }

	public ICustomScreenTextSettingT()
	{
		IsShowTextInfo = false;
		TidTextContent = null;
		NullMask = 0;
	}
}
