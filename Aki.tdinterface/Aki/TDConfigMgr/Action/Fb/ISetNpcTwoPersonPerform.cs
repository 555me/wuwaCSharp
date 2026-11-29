using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetNpcTwoPersonPerform : ISetNpcGroupPerformType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetNpcTwoPersonPerform Instance;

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

	public virtual string GroupPerformMark => Instance.GroupPerformMark;

	public virtual ENpcGroupPerformNpcType NpcType => (ENpcGroupPerformNpcType)Instance.NpcType;

	public virtual EWaitInteractNpcMontageWaitType? WaitInteractNpcType
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EWaitInteractNpcMontageWaitType)Instance.WaitInteractNpcType;
		}
	}

	public static ISetNpcTwoPersonPerform Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetNpcTwoPersonPerform? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetNpcTwoPersonPerform
		{
			Instance = instance.Value
		};
	}
}
