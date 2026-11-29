namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISubtitleStyleBaseT
{
	public ESubtitleStyle Type { get; set; }

	public ISubtitleStyleBaseT()
	{
		Type = ESubtitleStyle.LevelA;
	}
}
