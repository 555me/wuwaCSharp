namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMp4UiReplaceMaterialT
{
	public EPlayMovieProgramSpecialConfigType Type { get; set; }

	public string Mp4UiReplaceMaterial { get; set; }

	public IMp4UiReplaceMaterialT()
	{
		Type = EPlayMovieProgramSpecialConfigType.Mp4UiReplaceMaterial;
		Mp4UiReplaceMaterial = null;
	}
}
