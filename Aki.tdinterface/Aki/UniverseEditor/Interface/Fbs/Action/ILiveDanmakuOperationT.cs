namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveDanmakuOperationT
{
	public ELiveDanmakuOperationType Type { get; set; }

	public ILiveDanmakuOperationT()
	{
		Type = ELiveDanmakuOperationType.Load;
	}
}
