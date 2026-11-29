using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetNpcHandInHandPerform : ISetNpcGroupPerformType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetNpcHandInHandPerform Instance;

	private IHandInHandInitiator? _InitiatorCache;

	private bool _InitiatorInited;

	public override ENpcGroupPerformType Type => (ENpcGroupPerformType)Instance.Type;

	public virtual IHandInHandInitiator Initiator
	{
		get
		{
			if (_InitiatorInited)
			{
				return _InitiatorCache;
			}
			_InitiatorInited = true;
			_InitiatorCache = IHandInHandInitiator.Create(Instance.Initiator);
			return _InitiatorCache;
		}
	}

	public virtual int Follower => Instance.Follower;

	public static ISetNpcHandInHandPerform Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetNpcHandInHandPerform? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetNpcHandInHandPerform
		{
			Instance = instance.Value
		};
	}
}
