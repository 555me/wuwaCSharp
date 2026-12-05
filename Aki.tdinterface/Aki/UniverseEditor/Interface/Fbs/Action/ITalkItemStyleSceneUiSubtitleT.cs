namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkItemStyleSceneUiSubtitleT
{
	public ETalkItemStyle Type { get; set; }

	public TSceneUiSubtitleStyleUnion Style { get; set; }

	public ITalkItemStyleSceneUiSubtitleT()
	{
		Type = ETalkItemStyle.InnerVoice;
		Style = null;
	}
}
