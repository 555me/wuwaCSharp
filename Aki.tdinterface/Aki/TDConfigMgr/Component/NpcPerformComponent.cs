using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class NpcPerformComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.NpcPerformComponent? FbInstance;

	protected new NpcPerformComponent_SetValue? PocoInterface;

	private IBaseRoleNpcPerform _SpecialNpcPerformConfigCache;

	private bool _SpecialNpcPerformConfigInited;

	private INpcHitShow _NpcHitShowCache;

	private bool _NpcHitShowInited;

	private INpcBumpShow _NpcBumpShowCache;

	private bool _NpcBumpShowInited;

	private INpcAwakeShow _ShowOnAwakeCache;

	private bool _ShowOnAwakeInited;

	private INpcPerformOnInteract _ShowOnInteractCache;

	private bool _ShowOnInteractInited;

	private List<IConditionalNpcPerformOnInteract>? _ConditionalShowOnInteractsCache;

	private bool _ConditionalShowOnInteractsInited;

	private INpcPerformOnMonsterCloseby _NpcMonsterClosePerformCache;

	private bool _NpcMonsterClosePerformInited;

	private INpcPerformState _NpcPerformStateCache;

	private bool _NpcPerformStateInited;

	private INpcDeathInteract _DeathInteractCache;

	private bool _DeathInteractInited;

	private INpcDefaultPerform _DefaultPerformCache;

	private bool _DefaultPerformInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual IBaseRoleNpcPerform? SpecialNpcPerformConfig
	{
		get
		{
			if (_SpecialNpcPerformConfigInited)
			{
				return _SpecialNpcPerformConfigCache;
			}
			_SpecialNpcPerformConfigInited = true;
			if (FbInstance != null)
			{
				_SpecialNpcPerformConfigCache = IBaseRoleNpcPerform.Create(FbInstance.SpecialNpcPerformConfig);
			}
			else
			{
				_SpecialNpcPerformConfigCache = PocoInterface?.SpecialNpcPerformConfig;
			}
			return _SpecialNpcPerformConfigCache;
		}
		set
		{
			GetOrCreatePoco().SpecialNpcPerformConfig = value;
			_SpecialNpcPerformConfigInited = false;
		}
	}

	public virtual bool IsStare
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsStare;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsStare;
		}
		set
		{
			GetOrCreatePoco().IsStare = value;
		}
	}

	public virtual INpcHitShow? NpcHitShow
	{
		get
		{
			if (_NpcHitShowInited)
			{
				return _NpcHitShowCache;
			}
			_NpcHitShowInited = true;
			if (FbInstance != null)
			{
				_NpcHitShowCache = INpcHitShow.Create(FbInstance.NpcHitShow);
			}
			else
			{
				_NpcHitShowCache = PocoInterface?.NpcHitShow;
			}
			return _NpcHitShowCache;
		}
		set
		{
			GetOrCreatePoco().NpcHitShow = value;
			_NpcHitShowInited = false;
		}
	}

	public virtual bool IsShowStrike
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsShowStrike;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsShowStrike;
		}
		set
		{
			GetOrCreatePoco().IsShowStrike = value;
		}
	}

	public virtual INpcBumpShow? NpcBumpShow
	{
		get
		{
			if (_NpcBumpShowInited)
			{
				return _NpcBumpShowCache;
			}
			_NpcBumpShowInited = true;
			if (FbInstance != null)
			{
				_NpcBumpShowCache = INpcBumpShow.Create(FbInstance.NpcBumpShow);
			}
			else
			{
				_NpcBumpShowCache = PocoInterface?.NpcBumpShow;
			}
			return _NpcBumpShowCache;
		}
		set
		{
			GetOrCreatePoco().NpcBumpShow = value;
			_NpcBumpShowInited = false;
		}
	}

	public virtual INpcAwakeShow? ShowOnAwake
	{
		get
		{
			if (_ShowOnAwakeInited)
			{
				return _ShowOnAwakeCache;
			}
			_ShowOnAwakeInited = true;
			if (FbInstance != null)
			{
				_ShowOnAwakeCache = INpcAwakeShow.Create(FbInstance.ShowOnAwake);
			}
			else
			{
				_ShowOnAwakeCache = PocoInterface?.ShowOnAwake;
			}
			return _ShowOnAwakeCache;
		}
		set
		{
			GetOrCreatePoco().ShowOnAwake = value;
			_ShowOnAwakeInited = false;
		}
	}

	public virtual INpcStandbyShowMode? ShowOnStandby
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowOnStandby;
			}
			return PocoInterface?.ShowOnStandby;
		}
		set
		{
			GetOrCreatePoco().ShowOnStandby = value;
		}
	}

	public virtual INpcPerformOnInteract? ShowOnInteract
	{
		get
		{
			if (_ShowOnInteractInited)
			{
				return _ShowOnInteractCache;
			}
			_ShowOnInteractInited = true;
			if (FbInstance != null)
			{
				_ShowOnInteractCache = INpcPerformOnInteract.Create(FbInstance.ShowOnInteract);
			}
			else
			{
				_ShowOnInteractCache = PocoInterface?.ShowOnInteract;
			}
			return _ShowOnInteractCache;
		}
		set
		{
			GetOrCreatePoco().ShowOnInteract = value;
			_ShowOnInteractInited = false;
		}
	}

	public virtual List<IConditionalNpcPerformOnInteract>? ConditionalShowOnInteracts
	{
		get
		{
			if (_ConditionalShowOnInteractsInited)
			{
				return _ConditionalShowOnInteractsCache;
			}
			_ConditionalShowOnInteractsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IConditionalNpcPerformOnInteract> conditionalShowOnInteracts = FbInstance.ConditionalShowOnInteracts;
				if (conditionalShowOnInteracts != null)
				{
					_ConditionalShowOnInteractsCache = new List<IConditionalNpcPerformOnInteract>(conditionalShowOnInteracts.Count);
					for (int i = 0; i < conditionalShowOnInteracts.Count; i++)
					{
						_ConditionalShowOnInteractsCache.Add(IConditionalNpcPerformOnInteract.Create(conditionalShowOnInteracts[i]));
					}
				}
			}
			else
			{
				_ConditionalShowOnInteractsCache = PocoInterface?.ConditionalShowOnInteracts;
			}
			return _ConditionalShowOnInteractsCache;
		}
		set
		{
			GetOrCreatePoco().ConditionalShowOnInteracts = value;
			_ConditionalShowOnInteractsInited = false;
		}
	}

	public virtual INpcUiInteractType? ShowOnUiInteract
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowOnUiInteract;
			}
			return PocoInterface?.ShowOnUiInteract;
		}
		set
		{
			GetOrCreatePoco().ShowOnUiInteract = value;
		}
	}

	public virtual List<INpcRideInVehiclePerformType>? ShowOnRideInVehicle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowOnRideInVehicle;
			}
			return PocoInterface?.ShowOnRideInVehicle;
		}
		set
		{
			GetOrCreatePoco().ShowOnRideInVehicle = value;
		}
	}

	public virtual INpcPerformOnMonsterCloseby? NpcMonsterClosePerform
	{
		get
		{
			if (_NpcMonsterClosePerformInited)
			{
				return _NpcMonsterClosePerformCache;
			}
			_NpcMonsterClosePerformInited = true;
			if (FbInstance != null)
			{
				_NpcMonsterClosePerformCache = INpcPerformOnMonsterCloseby.Create(FbInstance.NpcMonsterClosePerform);
			}
			else
			{
				_NpcMonsterClosePerformCache = PocoInterface?.NpcMonsterClosePerform;
			}
			return _NpcMonsterClosePerformCache;
		}
		set
		{
			GetOrCreatePoco().NpcMonsterClosePerform = value;
			_NpcMonsterClosePerformInited = false;
		}
	}

	public virtual INpcPerformState? NpcPerformState
	{
		get
		{
			if (_NpcPerformStateInited)
			{
				return _NpcPerformStateCache;
			}
			_NpcPerformStateInited = true;
			if (FbInstance != null)
			{
				_NpcPerformStateCache = INpcPerformState.Create(FbInstance.NpcPerformState);
			}
			else
			{
				_NpcPerformStateCache = PocoInterface?.NpcPerformState;
			}
			return _NpcPerformStateCache;
		}
		set
		{
			GetOrCreatePoco().NpcPerformState = value;
			_NpcPerformStateInited = false;
		}
	}

	public virtual INpcDeathInteract? DeathInteract
	{
		get
		{
			if (_DeathInteractInited)
			{
				return _DeathInteractCache;
			}
			_DeathInteractInited = true;
			if (FbInstance != null)
			{
				_DeathInteractCache = INpcDeathInteract.Create(FbInstance.DeathInteract);
			}
			else
			{
				_DeathInteractCache = PocoInterface?.DeathInteract;
			}
			return _DeathInteractCache;
		}
		set
		{
			GetOrCreatePoco().DeathInteract = value;
			_DeathInteractInited = false;
		}
	}

	public virtual bool? FixedPosition
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FixedPosition;
			}
			return PocoInterface?.FixedPosition;
		}
		set
		{
			GetOrCreatePoco().FixedPosition = value;
		}
	}

	public virtual string? DefaultAbpState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DefaultAbpState;
			}
			return PocoInterface?.DefaultAbpState;
		}
		set
		{
			GetOrCreatePoco().DefaultAbpState = value;
		}
	}

	public virtual int? DefaultFaceExpressionId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DefaultFaceExpressionId;
			}
			return PocoInterface?.DefaultFaceExpressionId;
		}
		set
		{
			GetOrCreatePoco().DefaultFaceExpressionId = value;
		}
	}

	public virtual INpcDefaultPerform? DefaultPerform
	{
		get
		{
			if (_DefaultPerformInited)
			{
				return _DefaultPerformCache;
			}
			_DefaultPerformInited = true;
			if (FbInstance != null)
			{
				_DefaultPerformCache = INpcDefaultPerform.Create(FbInstance.DefaultPerform);
			}
			else
			{
				_DefaultPerformCache = PocoInterface?.DefaultPerform;
			}
			return _DefaultPerformCache;
		}
		set
		{
			GetOrCreatePoco().DefaultPerform = value;
			_DefaultPerformInited = false;
		}
	}

	public virtual List<INpcSpecialMarkBase>? NpcSpecialMarks
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NpcSpecialMarks;
			}
			return PocoInterface?.NpcSpecialMarks;
		}
		set
		{
			GetOrCreatePoco().NpcSpecialMarks = value;
		}
	}

	public virtual List<EExtraMovementAbility>? ExtraMovementAbilities
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ExtraMovementAbilities;
			}
			return PocoInterface?.ExtraMovementAbilities;
		}
		set
		{
			GetOrCreatePoco().ExtraMovementAbilities = value;
		}
	}

	private NpcPerformComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("NpcPerformComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new NpcPerformComponent_SetValue());
	}

	public static NpcPerformComponent Create(Aki.TDConfigMgr.Component.Fb.NpcPerformComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new NpcPerformComponent
		{
			FbInstance = instance
		};
	}

	public static NpcPerformComponent CreateFromSetValue(NpcPerformComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new NpcPerformComponent
		{
			PocoInterface = value
		};
	}

	public new NpcPerformComponent_SetValue ToSetValue()
	{
		return new NpcPerformComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			SpecialNpcPerformConfig = SpecialNpcPerformConfig,
			IsStare = IsStare,
			NpcHitShow = NpcHitShow,
			IsShowStrike = IsShowStrike,
			NpcBumpShow = NpcBumpShow,
			ShowOnAwake = ShowOnAwake,
			ShowOnStandby = ShowOnStandby,
			ShowOnInteract = ShowOnInteract,
			ConditionalShowOnInteracts = ConditionalShowOnInteracts,
			ShowOnUiInteract = ShowOnUiInteract,
			ShowOnRideInVehicle = ShowOnRideInVehicle,
			NpcMonsterClosePerform = NpcMonsterClosePerform,
			NpcPerformState = NpcPerformState,
			DeathInteract = DeathInteract,
			FixedPosition = FixedPosition,
			DefaultAbpState = DefaultAbpState,
			DefaultFaceExpressionId = DefaultFaceExpressionId,
			DefaultPerform = DefaultPerform,
			NpcSpecialMarks = NpcSpecialMarks,
			ExtraMovementAbilities = ExtraMovementAbilities
		};
	}
}
