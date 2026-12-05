namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IBuffDurationPermanentT
{
	public EBuffDurationType Type { get; set; }

	public IBuffDurationPermanentT()
	{
		Type = EBuffDurationType.Instant;
	}
}
