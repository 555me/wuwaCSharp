using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveLikeParam : ILiveParamConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveLikeParam Instance;

	public override ELiveParamType Type => (ELiveParamType)Instance.Type;

	public virtual ELiveLikeState State => (ELiveLikeState)Instance.State;

	public static ILiveLikeParam Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveLikeParam? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveLikeParam
		{
			Instance = instance.Value
		};
	}
}
