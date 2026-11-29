namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneTextTypeBaseT
{
	public ESceneTextType Type { get; set; }

	public ISceneTextTypeBaseT()
	{
		Type = ESceneTextType.SubtitleWithVoice;
	}
}
