namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IBuffHasDurationT
{
	public EBuffDurationType Type { get; set; }

	public int Duration { get; set; }

	public IBuffHasDurationT()
	{
		Type = EBuffDurationType.Instant;
		Duration = 0;
	}
}
