namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IBuffDurationInstantT
{
	public EBuffDurationType Type { get; set; }

	public IBuffDurationInstantT()
	{
		Type = EBuffDurationType.Instant;
	}
}
