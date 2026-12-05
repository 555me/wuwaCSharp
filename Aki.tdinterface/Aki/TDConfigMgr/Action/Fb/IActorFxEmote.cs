using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorFxEmote
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorFxEmote Instance;

	private Aki.TDConfigMgr.Action.IActorFxEmoteType _FxEmoteCache;

	private bool _FxEmoteInited;

	public virtual int ActorIndex => Instance.ActorIndex;

	public virtual Aki.TDConfigMgr.Action.IActorFxEmoteType FxEmote
	{
		get
		{
			if (_FxEmoteInited)
			{
				return _FxEmoteCache;
			}
			_FxEmoteInited = true;
			_FxEmoteCache = ActionReadHelper.ReadIActorFxEmote_FxEmote(Instance);
			return _FxEmoteCache;
		}
	}

	public static IActorFxEmote Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorFxEmote? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorFxEmote
		{
			Instance = instance.Value
		};
	}
}
