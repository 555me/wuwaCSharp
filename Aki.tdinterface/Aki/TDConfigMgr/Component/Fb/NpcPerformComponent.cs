using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class NpcPerformComponent : IComponentBase
{
	private INpcPerformComponent Instance;

	private IBaseRoleNpcPerform? _SpecialNpcPerformConfigCache;

	private bool _SpecialNpcPerformConfigInited;

	private INpcHitShow? _NpcHitShowCache;

	private bool _NpcHitShowInited;

	private INpcBumpShow? _NpcBumpShowCache;

	private bool _NpcBumpShowInited;

	private INpcAwakeShow? _ShowOnAwakeCache;

	private bool _ShowOnAwakeInited;

	private Aki.TDConfigMgr.Component.INpcStandbyShowMode _ShowOnStandbyCache;

	private bool _ShowOnStandbyInited;

	private INpcPerformOnInteract? _ShowOnInteractCache;

	private bool _ShowOnInteractInited;

	private List<IConditionalNpcPerformOnInteract>? _ConditionalShowOnInteractsCache;

	private bool _ConditionalShowOnInteractsInited;

	private Aki.TDConfigMgr.Component.INpcUiInteractType _ShowOnUiInteractCache;

	private bool _ShowOnUiInteractInited;

	private List<Aki.TDConfigMgr.Component.INpcRideInVehiclePerformType>? _ShowOnRideInVehicleCache;

	private bool _ShowOnRideInVehicleInited;

	private INpcPerformOnMonsterCloseby? _NpcMonsterClosePerformCache;

	private bool _NpcMonsterClosePerformInited;

	private INpcPerformState? _NpcPerformStateCache;

	private bool _NpcPerformStateInited;

	private INpcDeathInteract? _DeathInteractCache;

	private bool _DeathInteractInited;

	private INpcDefaultPerform? _DefaultPerformCache;

	private bool _DefaultPerformInited;

	private List<Aki.TDConfigMgr.Component.INpcSpecialMarkBase>? _NpcSpecialMarksCache;

	private bool _NpcSpecialMarksInited;

	private List<EExtraMovementAbility>? _ExtraMovementAbilitiesCache;

	private bool _ExtraMovementAbilitiesInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual IBaseRoleNpcPerform? SpecialNpcPerformConfig
	{
		get
		{
			if (_SpecialNpcPerformConfigInited)
			{
				return _SpecialNpcPerformConfigCache;
			}
			_SpecialNpcPerformConfigInited = true;
			_SpecialNpcPerformConfigCache = IBaseRoleNpcPerform.Create(Instance.SpecialNpcPerformConfig);
			return _SpecialNpcPerformConfigCache;
		}
	}

	public virtual bool IsStare => Instance.IsStare;

	public virtual INpcHitShow? NpcHitShow
	{
		get
		{
			if (_NpcHitShowInited)
			{
				return _NpcHitShowCache;
			}
			_NpcHitShowInited = true;
			_NpcHitShowCache = INpcHitShow.Create(Instance.NpcHitShow);
			return _NpcHitShowCache;
		}
	}

	public virtual bool IsShowStrike => Instance.IsShowStrike;

	public virtual INpcBumpShow? NpcBumpShow
	{
		get
		{
			if (_NpcBumpShowInited)
			{
				return _NpcBumpShowCache;
			}
			_NpcBumpShowInited = true;
			_NpcBumpShowCache = INpcBumpShow.Create(Instance.NpcBumpShow);
			return _NpcBumpShowCache;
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
			_ShowOnAwakeCache = INpcAwakeShow.Create(Instance.ShowOnAwake);
			return _ShowOnAwakeCache;
		}
	}

	public virtual Aki.TDConfigMgr.Component.INpcStandbyShowMode ShowOnStandby
	{
		get
		{
			if (_ShowOnStandbyInited)
			{
				return _ShowOnStandbyCache;
			}
			_ShowOnStandbyInited = true;
			_ShowOnStandbyCache = ComponentReadHelper.ReadNpcPerformComponent_ShowOnStandby(Instance);
			return _ShowOnStandbyCache;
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
			_ShowOnInteractCache = INpcPerformOnInteract.Create(Instance.ShowOnInteract);
			return _ShowOnInteractCache;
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
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int conditionalShowOnInteractsLength = Instance.ConditionalShowOnInteractsLength;
			_ConditionalShowOnInteractsCache = new List<IConditionalNpcPerformOnInteract>(conditionalShowOnInteractsLength);
			for (int i = 0; i < conditionalShowOnInteractsLength; i++)
			{
				_ConditionalShowOnInteractsCache.Add(IConditionalNpcPerformOnInteract.Create(Instance.ConditionalShowOnInteracts(i)));
			}
			return _ConditionalShowOnInteractsCache;
		}
	}

	public virtual Aki.TDConfigMgr.Component.INpcUiInteractType ShowOnUiInteract
	{
		get
		{
			if (_ShowOnUiInteractInited)
			{
				return _ShowOnUiInteractCache;
			}
			_ShowOnUiInteractInited = true;
			_ShowOnUiInteractCache = ComponentReadHelper.ReadNpcPerformComponent_ShowOnUiInteract(Instance);
			return _ShowOnUiInteractCache;
		}
	}

	public virtual List<Aki.TDConfigMgr.Component.INpcRideInVehiclePerformType>? ShowOnRideInVehicle
	{
		get
		{
			if (_ShowOnRideInVehicleInited)
			{
				return _ShowOnRideInVehicleCache;
			}
			_ShowOnRideInVehicleInited = true;
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			_ShowOnRideInVehicleCache = ComponentReadHelper.ReadNpcPerformComponent_ShowOnRideInVehicle(Instance);
			return _ShowOnRideInVehicleCache;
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
			_NpcMonsterClosePerformCache = INpcPerformOnMonsterCloseby.Create(Instance.NpcMonsterClosePerform);
			return _NpcMonsterClosePerformCache;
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
			_NpcPerformStateCache = INpcPerformState.Create(Instance.NpcPerformState);
			return _NpcPerformStateCache;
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
			_DeathInteractCache = INpcDeathInteract.Create(Instance.DeathInteract);
			return _DeathInteractCache;
		}
	}

	public virtual bool? FixedPosition
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.FixedPosition;
		}
	}

	public virtual string? DefaultAbpState => Instance.DefaultAbpState;

	public virtual int? DefaultFaceExpressionId
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.DefaultFaceExpressionId;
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
			_DefaultPerformCache = INpcDefaultPerform.Create(Instance.DefaultPerform);
			return _DefaultPerformCache;
		}
	}

	public virtual List<Aki.TDConfigMgr.Component.INpcSpecialMarkBase>? NpcSpecialMarks
	{
		get
		{
			if (_NpcSpecialMarksInited)
			{
				return _NpcSpecialMarksCache;
			}
			_NpcSpecialMarksInited = true;
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			_NpcSpecialMarksCache = ComponentReadHelper.ReadNpcPerformComponent_NpcSpecialMarks(Instance);
			return _NpcSpecialMarksCache;
		}
	}

	public virtual List<EExtraMovementAbility>? ExtraMovementAbilities
	{
		get
		{
			if (_ExtraMovementAbilitiesInited)
			{
				return _ExtraMovementAbilitiesCache;
			}
			_ExtraMovementAbilitiesInited = true;
			if ((Instance.NullMask & 0x40) == 0)
			{
				return null;
			}
			int extraMovementAbilitiesLength = Instance.ExtraMovementAbilitiesLength;
			_ExtraMovementAbilitiesCache = new List<EExtraMovementAbility>(extraMovementAbilitiesLength);
			for (int i = 0; i < extraMovementAbilitiesLength; i++)
			{
				_ExtraMovementAbilitiesCache.Add((EExtraMovementAbility)Instance.ExtraMovementAbilities(i));
			}
			return _ExtraMovementAbilitiesCache;
		}
	}

	public static NpcPerformComponent Create(INpcPerformComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new NpcPerformComponent
		{
			Instance = instance.Value
		};
	}
}
