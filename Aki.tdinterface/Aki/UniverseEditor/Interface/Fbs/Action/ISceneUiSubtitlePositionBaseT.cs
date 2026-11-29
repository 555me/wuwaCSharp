namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneUiSubtitlePositionBaseT
{
	public ESceneUiSubtitlePositionType Type { get; set; }

	public ISceneUiSubtitlePositionBaseT()
	{
		Type = ESceneUiSubtitlePositionType.Position;
	}
}
