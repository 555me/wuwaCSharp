namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveDanmakuPoolT
{
	public int DanmakuPoolId { get; set; }

	public float Weight { get; set; }

	public float DelayTime { get; set; }

	public ELiveDanmakuLoopType LoopType { get; set; }

	public ILiveDanmakuPoolT()
	{
		DanmakuPoolId = 0;
		Weight = 0f;
		DelayTime = 0f;
		LoopType = ELiveDanmakuLoopType.OrderOnce;
	}
}
