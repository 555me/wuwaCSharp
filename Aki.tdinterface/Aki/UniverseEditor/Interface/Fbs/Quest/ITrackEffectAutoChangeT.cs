namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrackEffectAutoChangeT
{
	public ETrackEffectType Type { get; set; }

	public int EnterRange { get; set; }

	public int LeaveRange { get; set; }

	public ITrackEffectAutoChangeT()
	{
		Type = ETrackEffectType.AutoChange;
		EnterRange = 0;
		LeaveRange = 0;
	}
}
