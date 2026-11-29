using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INpcSitDown : INpcLeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INpcSitDown Instance;

	private IMontageId? _MontageIdCache;

	private bool _MontageIdInited;

	public override ENpcLeisureInteract Type => (ENpcLeisureInteract)Instance.Type;

	public override bool? KeepState
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.KeepState;
		}
	}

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

	public virtual int PosEntityId => Instance.PosEntityId;

	public virtual float Duration => Instance.Duration;

	public static INpcSitDown Create(Aki.UniverseEditor.Interface.Fbs.Action.INpcSitDown? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcSitDown
		{
			Instance = instance.Value
		};
	}
}
