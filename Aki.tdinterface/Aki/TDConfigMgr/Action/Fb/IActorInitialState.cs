using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorInitialState
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorInitialState Instance;

	private IActorInitialMontage? _InitialMontageCache;

	private bool _InitialMontageInited;

	private Aki.TDConfigMgr.Action.IActorLookAtData _InitialLookAtCache;

	private bool _InitialLookAtInited;

	private IActorInitialEffect? _InitialEffectsCache;

	private bool _InitialEffectsInited;

	public virtual IActorInitialMontage? InitialMontage
	{
		get
		{
			if (_InitialMontageInited)
			{
				return _InitialMontageCache;
			}
			_InitialMontageInited = true;
			_InitialMontageCache = IActorInitialMontage.Create(Instance.InitialMontage);
			return _InitialMontageCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IActorLookAtData InitialLookAt
	{
		get
		{
			if (_InitialLookAtInited)
			{
				return _InitialLookAtCache;
			}
			_InitialLookAtInited = true;
			_InitialLookAtCache = ActionReadHelper.ReadIActorInitialState_InitialLookAt(Instance);
			return _InitialLookAtCache;
		}
	}

	public virtual IActorInitialEffect? InitialEffects
	{
		get
		{
			if (_InitialEffectsInited)
			{
				return _InitialEffectsCache;
			}
			_InitialEffectsInited = true;
			_InitialEffectsCache = IActorInitialEffect.Create(Instance.InitialEffects);
			return _InitialEffectsCache;
		}
	}

	public virtual int? InitialFaceExpressionId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.InitialFaceExpressionId;
		}
	}

	public static IActorInitialState Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorInitialState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorInitialState
		{
			Instance = instance.Value
		};
	}
}
