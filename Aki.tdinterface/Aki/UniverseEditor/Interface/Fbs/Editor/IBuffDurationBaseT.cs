namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IBuffDurationBaseT
{
	public EBuffDurationType Type { get; set; }

	public IBuffDurationBaseT()
	{
		Type = EBuffDurationType.Instant;
	}
}
