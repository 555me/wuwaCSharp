using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorInitialMontage
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorInitialMontage Instance;

	private IMontageId? _MontageIdCache;

	private bool _MontageIdInited;

	public virtual IMontageId MontageId
	{
		get
		{
			if (_MontageIdInited)
			{
				return _MontageIdCache;
			}
			_MontageIdInited = true;
			_MontageIdCache = IMontageId.Create(Instance.MontageId);
			return _MontageIdCache;
		}
	}

	public static IActorInitialMontage Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorInitialMontage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorInitialMontage
		{
			Instance = instance.Value
		};
	}
}
