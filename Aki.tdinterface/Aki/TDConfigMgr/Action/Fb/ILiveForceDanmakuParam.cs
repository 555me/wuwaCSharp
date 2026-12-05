using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveForceDanmakuParam : ILiveParamConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveForceDanmakuParam Instance;

	public override ELiveParamType Type => (ELiveParamType)Instance.Type;

	public virtual ELiveForceDanmakuState State => (ELiveForceDanmakuState)Instance.State;

	public static ILiveForceDanmakuParam Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveForceDanmakuParam? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveForceDanmakuParam
		{
			Instance = instance.Value
		};
	}
}
