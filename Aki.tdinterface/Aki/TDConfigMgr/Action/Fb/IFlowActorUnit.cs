using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFlowActorUnit
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFlowActorUnit Instance;

	private IActorInitialState? _InitialStateCache;

	private bool _InitialStateInited;

	public virtual int EntityId => Instance.EntityId;

	public virtual int TalkerId => Instance.TalkerId;

	public virtual bool IsPlayer => Instance.IsPlayer;

	public virtual bool IsResetPosition => Instance.IsResetPosition;

	public virtual string? SeqFacePath => Instance.SeqFacePath;

	public virtual IActorInitialState? InitialState
	{
		get
		{
			if (_InitialStateInited)
			{
				return _InitialStateCache;
			}
			_InitialStateInited = true;
			_InitialStateCache = IActorInitialState.Create(Instance.InitialState);
			return _InitialStateCache;
		}
	}

	public virtual string? EdTrialCharacterTemplate => null;

	public static IFlowActorUnit Create(Aki.UniverseEditor.Interface.Fbs.Action.IFlowActorUnit? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlowActorUnit
		{
			Instance = instance.Value
		};
	}
}
