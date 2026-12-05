using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetNpcSupportedWalkingPerform : ISetNpcGroupPerformType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetNpcSupportedWalkingPerform Instance;

	private IPlayerInitiator? _InitiatorCache;

	private bool _InitiatorInited;

	public override ENpcGroupPerformType Type => (ENpcGroupPerformType)Instance.Type;

	public virtual IPlayerInitiator Initiator
	{
		get
		{
			if (_InitiatorInited)
			{
				return _InitiatorCache;
			}
			_InitiatorInited = true;
			_InitiatorCache = IPlayerInitiator.Create(Instance.Initiator);
			return _InitiatorCache;
		}
	}

	public virtual int Target => Instance.Target;

	public static ISetNpcSupportedWalkingPerform Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetNpcSupportedWalkingPerform? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetNpcSupportedWalkingPerform
		{
			Instance = instance.Value
		};
	}
}
