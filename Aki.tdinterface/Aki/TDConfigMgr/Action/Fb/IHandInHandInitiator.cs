using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHandInHandInitiator
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHandInHandInitiator Instance;

	private Aki.TDConfigMgr.Action.IHandInHandInitiatorType _InitiatorCache;

	private bool _InitiatorInited;

	public virtual Aki.TDConfigMgr.Action.IHandInHandInitiatorType Initiator
	{
		get
		{
			if (_InitiatorInited)
			{
				return _InitiatorCache;
			}
			_InitiatorInited = true;
			_InitiatorCache = ActionReadHelper.ReadIHandInHandInitiator_Initiator(Instance);
			return _InitiatorCache;
		}
	}

	public virtual EHandType HandType => (EHandType)Instance.HandType;

	public static IHandInHandInitiator Create(Aki.UniverseEditor.Interface.Fbs.Action.IHandInHandInitiator? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHandInHandInitiator
		{
			Instance = instance.Value
		};
	}
}
