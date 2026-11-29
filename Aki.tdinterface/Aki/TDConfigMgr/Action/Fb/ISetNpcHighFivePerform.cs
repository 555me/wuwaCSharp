using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetNpcHighFivePerform : ISetNpcGroupPerformType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetNpcHighFivePerform Instance;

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

	public virtual ENpcGroupPerformNpcType NpcType => (ENpcGroupPerformNpcType)Instance.NpcType;

	public static ISetNpcHighFivePerform Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetNpcHighFivePerform? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetNpcHighFivePerform
		{
			Instance = instance.Value
		};
	}
}
