using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveDanmakuPool
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveDanmakuPool Instance;

	public virtual int DanmakuPoolId => Instance.DanmakuPoolId;

	public virtual float Weight => Instance.Weight;

	public virtual float DelayTime => Instance.DelayTime;

	public virtual ELiveDanmakuLoopType LoopType => (ELiveDanmakuLoopType)Instance.LoopType;

	public static ILiveDanmakuPool Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveDanmakuPool? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveDanmakuPool
		{
			Instance = instance.Value
		};
	}
}
