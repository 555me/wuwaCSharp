namespace Aki.TDConfigMgr.Action;

public class ISpawnSceneUiSubtitle_SetValue
{
	public ESceneUiSubtitleOperationType Type;

	public string Mark;

	public ISceneUiSubtitleStyleBase Style;

	public ISceneUiSubtitleTextBase Text;

	public bool? RemoveAfterPlay;
}
