using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorInitialState
{
	protected Aki.TDConfigMgr.Action.Fb.IActorInitialState? FbInstance;

	protected IActorInitialState_SetValue? PocoInterface;

	private IActorInitialMontage _InitialMontageCache;

	private bool _InitialMontageInited;

	private IActorInitialEffect _InitialEffectsCache;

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
			if (FbInstance != null)
			{
				_InitialMontageCache = IActorInitialMontage.Create(FbInstance.InitialMontage);
			}
			else
			{
				_InitialMontageCache = PocoInterface?.InitialMontage;
			}
			return _InitialMontageCache;
		}
		set
		{
			GetOrCreatePoco().InitialMontage = value;
			_InitialMontageInited = false;
		}
	}

	public virtual IActorLookAtData? InitialLookAt
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InitialLookAt;
			}
			return PocoInterface?.InitialLookAt;
		}
		set
		{
			GetOrCreatePoco().InitialLookAt = value;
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
			if (FbInstance != null)
			{
				_InitialEffectsCache = IActorInitialEffect.Create(FbInstance.InitialEffects);
			}
			else
			{
				_InitialEffectsCache = PocoInterface?.InitialEffects;
			}
			return _InitialEffectsCache;
		}
		set
		{
			GetOrCreatePoco().InitialEffects = value;
			_InitialEffectsInited = false;
		}
	}

	public virtual int? InitialFaceExpressionId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InitialFaceExpressionId;
			}
			return PocoInterface?.InitialFaceExpressionId;
		}
		set
		{
			GetOrCreatePoco().InitialFaceExpressionId = value;
		}
	}

	private IActorInitialState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorInitialState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorInitialState_SetValue());
	}

	public static IActorInitialState Create(Aki.TDConfigMgr.Action.Fb.IActorInitialState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorInitialState
		{
			FbInstance = instance
		};
	}

	public static IActorInitialState CreateFromSetValue(IActorInitialState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorInitialState
		{
			PocoInterface = value
		};
	}

	public IActorInitialState_SetValue ToSetValue()
	{
		return new IActorInitialState_SetValue
		{
			InitialMontage = InitialMontage,
			InitialLookAt = InitialLookAt,
			InitialEffects = InitialEffects,
			InitialFaceExpressionId = InitialFaceExpressionId
		};
	}
}
