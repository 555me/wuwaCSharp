using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInteractPoint
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInteractPoint Instance;

	private List<Aki.TDConfigMgr.Action.IInteractEffect> _InteractEffectsCache;

	private bool _InteractEffectsInited;

	private IDragInteractPointInteraction? _InteractionConfigCache;

	private bool _InteractionConfigInited;

	public virtual int Tag => Instance.Tag;

	public virtual List<Aki.TDConfigMgr.Action.IInteractEffect> InteractEffects
	{
		get
		{
			if (_InteractEffectsInited)
			{
				return _InteractEffectsCache;
			}
			_InteractEffectsInited = true;
			_InteractEffectsCache = ActionReadHelper.ReadIInteractPoint_InteractEffects(Instance);
			return _InteractEffectsCache;
		}
	}

	public virtual bool IsValidPoint => Instance.IsValidPoint;

	public virtual float? ProtectTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.ProtectTime;
		}
	}

	public virtual bool? CancelRaycast
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.CancelRaycast;
		}
	}

	public virtual IDragInteractPointInteraction? InteractionConfig
	{
		get
		{
			if (_InteractionConfigInited)
			{
				return _InteractionConfigCache;
			}
			_InteractionConfigInited = true;
			_InteractionConfigCache = IDragInteractPointInteraction.Create(Instance.InteractionConfig);
			return _InteractionConfigCache;
		}
	}

	public virtual bool? IsResetObjectAfterInteract
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.IsResetObjectAfterInteract;
		}
	}

	public static IInteractPoint Create(Aki.UniverseEditor.Interface.Fbs.Action.IInteractPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractPoint
		{
			Instance = instance.Value
		};
	}
}
