namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveStopInteractDanmakuConfigT
{
	public ELiveDanmakuOperationType Type { get; set; }

	public ELiveDanmakuClearType ClearType { get; set; }

	public ILiveStopInteractDanmakuConfigT()
	{
		Type = ELiveDanmakuOperationType.Load;
		ClearType = ELiveDanmakuClearType.FinishCurrent;
	}
}
