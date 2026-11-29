using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveDanmakuIntervalParam : ILiveParamConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveDanmakuIntervalParam Instance;

	public override ELiveParamType Type => (ELiveParamType)Instance.Type;

	public virtual float SendInterval => Instance.SendInterval;

	public static ILiveDanmakuIntervalParam Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveDanmakuIntervalParam? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveDanmakuIntervalParam
		{
			Instance = instance.Value
		};
	}
}
