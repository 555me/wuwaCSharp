namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneUiSubtitlePositionEntityT
{
	public ESceneUiSubtitlePositionType Type { get; set; }

	public int EntityId { get; set; }

	public ISceneUiSubtitlePositionEntityT()
	{
		Type = ESceneUiSubtitlePositionType.Position;
		EntityId = 0;
	}
}
