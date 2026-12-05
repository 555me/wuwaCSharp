namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveUnloadDanmakuConfigT
{
	public ELiveDanmakuOperationType Type { get; set; }

	public ELiveDanmakuClearType ClearType { get; set; }

	public ILiveUnloadDanmakuConfigT()
	{
		Type = ELiveDanmakuOperationType.Load;
		ClearType = ELiveDanmakuClearType.FinishCurrent;
	}
}
