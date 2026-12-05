namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public class ICheckpointDisplayT
{
	public ECheckpointDisplayType Type { get; set; }

	public ICheckpointDisplayT()
	{
		Type = ECheckpointDisplayType.Role;
	}
}
