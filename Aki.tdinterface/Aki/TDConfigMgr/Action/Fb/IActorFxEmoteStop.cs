using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorFxEmoteStop : IActorFxEmoteType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorFxEmoteStop Instance;

	private Aki.TDConfigMgr.Action.IActorFxEmoteStopSubType _StopTypeCache;

	private bool _StopTypeInited;

	public override EActorFxEmoteType Type => (EActorFxEmoteType)Instance.Type;

	public virtual Aki.TDConfigMgr.Action.IActorFxEmoteStopSubType StopType
	{
		get
		{
			if (_StopTypeInited)
			{
				return _StopTypeCache;
			}
			_StopTypeInited = true;
			_StopTypeCache = ActionReadHelper.ReadIActorFxEmoteStop_StopType(Instance);
			return _StopTypeCache;
		}
	}

	public virtual float? DelayTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.DelayTime;
		}
	}

	public static IActorFxEmoteStop Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorFxEmoteStop? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorFxEmoteStop
		{
			Instance = instance.Value
		};
	}
}
