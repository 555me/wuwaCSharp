using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Match;
using Aki.UniverseEditor.Interface.Fbs.Shape;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHookLockPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ISphereTriggerShape? Range
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ISphereTriggerShape).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float NonInteractiveInnerRadius
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int MatchRoleOptionTypeLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int MatchRoleOptionLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool IgnorePlayCollision
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool UseRangeComponent
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ICameraGaze? CameraGaze
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(ICameraGaze).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IGazeNextPointAfterInteract? GazeNextPointAfterInteract
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(IGazeNextPointAfterInteract).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool InheritSpeed
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string NormalEffect
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsClimb
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int PlayerStateRestritionId
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IConditionGroup? HookEnableCondition
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float HookLockCd
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool IsDestroyedSelf
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsHideSelf
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public THookLockScreenDetectType ScreenDetectTypeType
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return THookLockScreenDetectType.NONE;
			}
			return (THookLockScreenDetectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public THookInteractConfig HookInteractConfigType
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return THookInteractConfig.NONE;
			}
			return (THookInteractConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IMechHookInteractConfig? MechHookInteractConfig
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return null;
			}
			return default(IMechHookInteractConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IMotorHookConfig? MotorHookConfig
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return null;
			}
			return default(IMotorHookConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IHookGravityConfig? GravityConfig
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return null;
			}
			return default(IHookGravityConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool DisableAtCreateStage
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IHookPerformanceConfig? HookPerformanceConfig
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return null;
			}
			return default(IHookPerformanceConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ushort NullMask
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public static IHookLockPoint GetRootAsIHookLockPoint(ByteBuffer _bb)
	{
		return GetRootAsIHookLockPoint(_bb, default);
	}

	public static IHookLockPoint GetRootAsIHookLockPoint(ByteBuffer _bb, IHookLockPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHookLockPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TMatchRoleOption MatchRoleOptionType(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return TMatchRoleOption.NONE;
		}
		return (TMatchRoleOption)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? MatchRoleOption<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public TTable? ScreenDetectType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IHookLockScreenDetectTypeCentralEllipse ScreenDetectTypeAsIHookLockScreenDetectTypeCentralEllipse()
	{
		return this.ScreenDetectType<IHookLockScreenDetectTypeCentralEllipse>().Value;
	}

	public IHookLockScreenDetectTypeFullScreen ScreenDetectTypeAsIHookLockScreenDetectTypeFullScreen()
	{
		return this.ScreenDetectType<IHookLockScreenDetectTypeFullScreen>().Value;
	}

	public TTable? HookInteractConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICableWay HookInteractConfigAsICableWay()
	{
		return this.HookInteractConfig<ICableWay>().Value;
	}

	public IChargeSlashHook HookInteractConfigAsIChargeSlashHook()
	{
		return this.HookInteractConfig<IChargeSlashHook>().Value;
	}

	public IChongLouHook HookInteractConfigAsIChongLouHook()
	{
		return this.HookInteractConfig<IChongLouHook>().Value;
	}

	public IFixedPointHook HookInteractConfigAsIFixedPointHook()
	{
		return this.HookInteractConfig<IFixedPointHook>().Value;
	}

	public IFlyingFeather HookInteractConfigAsIFlyingFeather()
	{
		return this.HookInteractConfig<IFlyingFeather>().Value;
	}

	public IFollowerShoot HookInteractConfigAsIFollowerShoot()
	{
		return this.HookInteractConfig<IFollowerShoot>().Value;
	}

	public IFoxJumpingPoint HookInteractConfigAsIFoxJumpingPoint()
	{
		return this.HookInteractConfig<IFoxJumpingPoint>().Value;
	}

	public IGravityHook HookInteractConfigAsIGravityHook()
	{
		return this.HookInteractConfig<IGravityHook>().Value;
	}

	public IHookSpaceStationEnergyCore HookInteractConfigAsIHookSpaceStationEnergyCore()
	{
		return this.HookInteractConfig<IHookSpaceStationEnergyCore>().Value;
	}

	public IKiteHook HookInteractConfigAsIKiteHook()
	{
		return this.HookInteractConfig<IKiteHook>().Value;
	}

	public IMechTransformHook HookInteractConfigAsIMechTransformHook()
	{
		return this.HookInteractConfig<IMechTransformHook>().Value;
	}

	public IMotorEjectHook HookInteractConfigAsIMotorEjectHook()
	{
		return this.HookInteractConfig<IMotorEjectHook>().Value;
	}

	public IMotorPullInteract HookInteractConfigAsIMotorPullInteract()
	{
		return this.HookInteractConfig<IMotorPullInteract>().Value;
	}

	public IMovementPointHook HookInteractConfigAsIMovementPointHook()
	{
		return this.HookInteractConfig<IMovementPointHook>().Value;
	}

	public IPilotThrow HookInteractConfigAsIPilotThrow()
	{
		return this.HookInteractConfig<IPilotThrow>().Value;
	}

	public IRagDollClimbingPoint HookInteractConfigAsIRagDollClimbingPoint()
	{
		return this.HookInteractConfig<IRagDollClimbingPoint>().Value;
	}

	public IRagDollJumpingPoint HookInteractConfigAsIRagDollJumpingPoint()
	{
		return this.HookInteractConfig<IRagDollJumpingPoint>().Value;
	}

	public ISlashHook HookInteractConfigAsISlashHook()
	{
		return this.HookInteractConfig<ISlashHook>().Value;
	}

	public ISuiGuangHook HookInteractConfigAsISuiGuangHook()
	{
		return this.HookInteractConfig<ISuiGuangHook>().Value;
	}

	public ISunSpiritLauncher HookInteractConfigAsISunSpiritLauncher()
	{
		return this.HookInteractConfig<ISunSpiritLauncher>().Value;
	}

	public IWaterBoxBigWeaponHook HookInteractConfigAsIWaterBoxBigWeaponHook()
	{
		return this.HookInteractConfig<IWaterBoxBigWeaponHook>().Value;
	}
}
