namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHeadStyleVoiceOnlyT
{
	public EHeadStyle Type { get; set; }

	public int WhoId { get; set; }

	public IHeadStyleVoiceOnlyT()
	{
		Type = EHeadStyle.Normal;
		WhoId = 0;
	}
}
