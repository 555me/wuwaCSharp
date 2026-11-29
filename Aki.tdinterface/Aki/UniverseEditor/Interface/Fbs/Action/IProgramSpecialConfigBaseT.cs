namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IProgramSpecialConfigBaseT
{
	public EPlayMovieProgramSpecialConfigType Type { get; set; }

	public IProgramSpecialConfigBaseT()
	{
		Type = EPlayMovieProgramSpecialConfigType.Mp4UiReplaceMaterial;
	}
}
