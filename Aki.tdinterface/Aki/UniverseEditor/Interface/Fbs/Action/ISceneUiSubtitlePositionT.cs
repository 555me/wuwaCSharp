namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneUiSubtitlePositionT
{
	public ESceneUiSubtitlePositionType Type { get; set; }

	public IPosAndRotT Pos { get; set; }

	public ISceneUiSubtitlePositionT()
	{
		Type = ESceneUiSubtitlePositionType.Position;
		Pos = null;
	}
}
