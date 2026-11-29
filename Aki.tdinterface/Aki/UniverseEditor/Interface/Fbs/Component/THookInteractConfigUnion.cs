using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class THookInteractConfigUnion
{
	public THookInteractConfig Type { get; set; }

	public object Value { get; set; }

	public THookInteractConfigUnion()
	{
		Type = THookInteractConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICableWayT AsICableWay()
	{
		return As<ICableWayT>();
	}

	public static THookInteractConfigUnion FromICableWay(ICableWayT _icableway)
	{
		return new THookInteractConfigUnion
		{
			Type = THookInteractConfig.ICableWay,
			Value = _icableway
		};
	}

	public IChargeSlashHookT AsIChargeSlashHook()
	{
		return As<IChargeSlashHookT>();
	}

	public static THookInteractConfigUnion FromIChargeSlashHook(IChargeSlashHookT _ichargeslashhook)
	{
		return new THookInteractConfigUnion
		{
			Type = THookInteractConfig.IChargeSlashHook,
			Value = _ichargeslashhook
		};
	}

	public IChongLouHookT AsIChongLouHook()
	{
		return As<IChongLouHookT>();
	}

	public static THookInteractConfigUnion FromIChongLouHook(IChongLouHookT _ichonglouhook)
	{
		return new THookInteractConfigUnion
		{
			Type = THookInteractConfig.IChongLouHook,
			Value = _ichonglouhook
		};
	}

	public IFixedPointHookT AsIFixedPointHook()
	{
		return As<IFixedPointHookT>();
	}

	public static THookInteractConfigUnion FromIFixedPointHook(IFixedPointHookT _ifixedpointhook)
	{
		return new THookInteractConfigUnion
		{
			Type = THookInteractConfig.IFixedPointHook,
			Value = _ifixedpointhook
		};
	}

	public IFlyingFeatherT AsIFlyingFeather()
	{
		return As<IFlyingFeatherT>();
	}

	public static THookInteractConfigUnion FromIFlyingFeather(IFlyingFeatherT _iflyingfeather)
	{
		return new THookInteractConfigUnion
		{
			Type = THookInteractConfig.IFlyingFeather,
			Value = _iflyingfeather
		};
	}

	public IFollowerShootT AsIFollowerShoot()
	{
		return As<IFollowerShootT>();
	}

	public static THookInteractConfigUnion FromIFollowerShoot(IFollowerShootT _ifollowershoot)
	{
		return new THookInteractConfigUnion
		{
			Type = THookInteractConfig.IFollowerShoot,
			Value = _ifollowershoot
		};
	}

	public IFoxJumpingPointT AsIFoxJumpingPoint()
	{
		return As<IFoxJumpingPointT>();
	}

	public static THookInteractConfigUnion FromIFoxJumpingPoint(IFoxJumpingPointT _ifoxjumpingpoint)
	{
		return new THookInteractConfigUnion
		{
			Type = THookInteractConfig.IFoxJumpingPoint,
			Value = _ifoxjumpingpoint
		};
	}

	public IGravityHookT AsIGravityHook()
	{
		return As<IGravityHookT>();
	}

	public static THookInteractConfigUnion FromIGravityHook(IGravityHookT _igravityhook)
	{
		return new THookInteractConfigUnion
		{
			Type = THookInteractConfig.IGravityHook,
			Value = _igravityhook
		};
	}

	public IHookSpaceStationEnergyCoreT AsIHookSpaceStationEnergyCore()
	{
		return As<IHookSpaceStationEnergyCoreT>();
	}

	public static THookInteractConfigUnion FromIHookSpaceStationEnergyCore(IHookSpaceStationEnergyCoreT _ihookspacestationenergycore)
	{
		return new THookInteractConfigUnion
		{
			Type = THookInteractConfig.IHookSpaceStationEnergyCore,
			Value = _ihookspacestationenergycore
		};
	}

	public IKiteHookT AsIKiteHook()
	{
		return As<IKiteHookT>();
	}

	public static THookInteractConfigUnion FromIKiteHook(IKiteHookT _ikitehook)
	{
		return new THookInteractConfigUnion
		{
			Type = THookInteractConfig.IKiteHook,
			Value = _ikitehook
		};
	}

	public IMechTransformHookT AsIMechTransformHook()
	{
		return As<IMechTransformHookT>();
	}

	public static THookInteractConfigUnion FromIMechTransformHook(IMechTransformHookT _imechtransformhook)
	{
		return new THookInteractConfigUnion
		{
			Type = THookInteractConfig.IMechTransformHook,
			Value = _imechtransformhook
		};
	}

	public IMotorEjectHookT AsIMotorEjectHook()
	{
		return As<IMotorEjectHookT>();
	}

	public static THookInteractConfigUnion FromIMotorEjectHook(IMotorEjectHookT _imotorejecthook)
	{
		return new THookInteractConfigUnion
		{
			Type = THookInteractConfig.IMotorEjectHook,
			Value = _imotorejecthook
		};
	}

	public IMotorPullInteractT AsIMotorPullInteract()
	{
		return As<IMotorPullInteractT>();
	}

	public static THookInteractConfigUnion FromIMotorPullInteract(IMotorPullInteractT _imotorpullinteract)
	{
		return new THookInteractConfigUnion
		{
			Type = THookInteractConfig.IMotorPullInteract,
			Value = _imotorpullinteract
		};
	}

	public IMovementPointHookT AsIMovementPointHook()
	{
		return As<IMovementPointHookT>();
	}

	public static THookInteractConfigUnion FromIMovementPointHook(IMovementPointHookT _imovementpointhook)
	{
		return new THookInteractConfigUnion
		{
			Type = THookInteractConfig.IMovementPointHook,
			Value = _imovementpointhook
		};
	}

	public IPilotThrowT AsIPilotThrow()
	{
		return As<IPilotThrowT>();
	}

	public static THookInteractConfigUnion FromIPilotThrow(IPilotThrowT _ipilotthrow)
	{
		return new THookInteractConfigUnion
		{
			Type = THookInteractConfig.IPilotThrow,
			Value = _ipilotthrow
		};
	}

	public IRagDollClimbingPointT AsIRagDollClimbingPoint()
	{
		return As<IRagDollClimbingPointT>();
	}

	public static THookInteractConfigUnion FromIRagDollClimbingPoint(IRagDollClimbingPointT _iragdollclimbingpoint)
	{
		return new THookInteractConfigUnion
		{
			Type = THookInteractConfig.IRagDollClimbingPoint,
			Value = _iragdollclimbingpoint
		};
	}

	public IRagDollJumpingPointT AsIRagDollJumpingPoint()
	{
		return As<IRagDollJumpingPointT>();
	}

	public static THookInteractConfigUnion FromIRagDollJumpingPoint(IRagDollJumpingPointT _iragdolljumpingpoint)
	{
		return new THookInteractConfigUnion
		{
			Type = THookInteractConfig.IRagDollJumpingPoint,
			Value = _iragdolljumpingpoint
		};
	}

	public ISlashHookT AsISlashHook()
	{
		return As<ISlashHookT>();
	}

	public static THookInteractConfigUnion FromISlashHook(ISlashHookT _islashhook)
	{
		return new THookInteractConfigUnion
		{
			Type = THookInteractConfig.ISlashHook,
			Value = _islashhook
		};
	}

	public ISuiGuangHookT AsISuiGuangHook()
	{
		return As<ISuiGuangHookT>();
	}

	public static THookInteractConfigUnion FromISuiGuangHook(ISuiGuangHookT _isuiguanghook)
	{
		return new THookInteractConfigUnion
		{
			Type = THookInteractConfig.ISuiGuangHook,
			Value = _isuiguanghook
		};
	}

	public ISunSpiritLauncherT AsISunSpiritLauncher()
	{
		return As<ISunSpiritLauncherT>();
	}

	public static THookInteractConfigUnion FromISunSpiritLauncher(ISunSpiritLauncherT _isunspiritlauncher)
	{
		return new THookInteractConfigUnion
		{
			Type = THookInteractConfig.ISunSpiritLauncher,
			Value = _isunspiritlauncher
		};
	}

	public IWaterBoxBigWeaponHookT AsIWaterBoxBigWeaponHook()
	{
		return As<IWaterBoxBigWeaponHookT>();
	}

	public static THookInteractConfigUnion FromIWaterBoxBigWeaponHook(IWaterBoxBigWeaponHookT _iwaterboxbigweaponhook)
	{
		return new THookInteractConfigUnion
		{
			Type = THookInteractConfig.IWaterBoxBigWeaponHook,
			Value = _iwaterboxbigweaponhook
		};
	}

	public static int Pack(FlatBufferBuilder builder, THookInteractConfigUnion _o)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			THookInteractConfig.ICableWay => ICableWay.Pack(builder, _o.AsICableWay()).Value, 
			THookInteractConfig.IChargeSlashHook => IChargeSlashHook.Pack(builder, _o.AsIChargeSlashHook()).Value, 
			THookInteractConfig.IChongLouHook => IChongLouHook.Pack(builder, _o.AsIChongLouHook()).Value, 
			THookInteractConfig.IFixedPointHook => IFixedPointHook.Pack(builder, _o.AsIFixedPointHook()).Value, 
			THookInteractConfig.IFlyingFeather => IFlyingFeather.Pack(builder, _o.AsIFlyingFeather()).Value, 
			THookInteractConfig.IFollowerShoot => IFollowerShoot.Pack(builder, _o.AsIFollowerShoot()).Value, 
			THookInteractConfig.IFoxJumpingPoint => IFoxJumpingPoint.Pack(builder, _o.AsIFoxJumpingPoint()).Value, 
			THookInteractConfig.IGravityHook => IGravityHook.Pack(builder, _o.AsIGravityHook()).Value, 
			THookInteractConfig.IHookSpaceStationEnergyCore => IHookSpaceStationEnergyCore.Pack(builder, _o.AsIHookSpaceStationEnergyCore()).Value, 
			THookInteractConfig.IKiteHook => IKiteHook.Pack(builder, _o.AsIKiteHook()).Value, 
			THookInteractConfig.IMechTransformHook => IMechTransformHook.Pack(builder, _o.AsIMechTransformHook()).Value, 
			THookInteractConfig.IMotorEjectHook => IMotorEjectHook.Pack(builder, _o.AsIMotorEjectHook()).Value, 
			THookInteractConfig.IMotorPullInteract => IMotorPullInteract.Pack(builder, _o.AsIMotorPullInteract()).Value, 
			THookInteractConfig.IMovementPointHook => IMovementPointHook.Pack(builder, _o.AsIMovementPointHook()).Value, 
			THookInteractConfig.IPilotThrow => IPilotThrow.Pack(builder, _o.AsIPilotThrow()).Value, 
			THookInteractConfig.IRagDollClimbingPoint => IRagDollClimbingPoint.Pack(builder, _o.AsIRagDollClimbingPoint()).Value, 
			THookInteractConfig.IRagDollJumpingPoint => IRagDollJumpingPoint.Pack(builder, _o.AsIRagDollJumpingPoint()).Value, 
			THookInteractConfig.ISlashHook => ISlashHook.Pack(builder, _o.AsISlashHook()).Value, 
			THookInteractConfig.ISuiGuangHook => ISuiGuangHook.Pack(builder, _o.AsISuiGuangHook()).Value, 
			THookInteractConfig.ISunSpiritLauncher => ISunSpiritLauncher.Pack(builder, _o.AsISunSpiritLauncher()).Value, 
			THookInteractConfig.IWaterBoxBigWeaponHook => IWaterBoxBigWeaponHook.Pack(builder, _o.AsIWaterBoxBigWeaponHook()).Value, 
			_ => 0, 
		};
	}
}
