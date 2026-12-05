using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHookInteractType_UnionUnion
{
	public IHookInteractType_Union Type { get; set; }

	public object Value { get; set; }

	public IHookInteractType_UnionUnion()
	{
		Type = IHookInteractType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IHookInteractTypeT AsIHookInteractType()
	{
		return As<IHookInteractTypeT>();
	}

	public static IHookInteractType_UnionUnion FromIHookInteractType(IHookInteractTypeT _ihookinteracttype)
	{
		return new IHookInteractType_UnionUnion
		{
			Type = IHookInteractType_Union.IHookInteractType,
			Value = _ihookinteracttype
		};
	}

	public IFixedPointHookT AsIFixedPointHook()
	{
		return As<IFixedPointHookT>();
	}

	public static IHookInteractType_UnionUnion FromIFixedPointHook(IFixedPointHookT _ifixedpointhook)
	{
		return new IHookInteractType_UnionUnion
		{
			Type = IHookInteractType_Union.IFixedPointHook,
			Value = _ifixedpointhook
		};
	}

	public IMovementPointHookT AsIMovementPointHook()
	{
		return As<IMovementPointHookT>();
	}

	public static IHookInteractType_UnionUnion FromIMovementPointHook(IMovementPointHookT _imovementpointhook)
	{
		return new IHookInteractType_UnionUnion
		{
			Type = IHookInteractType_Union.IMovementPointHook,
			Value = _imovementpointhook
		};
	}

	public ISuiGuangHookT AsISuiGuangHook()
	{
		return As<ISuiGuangHookT>();
	}

	public static IHookInteractType_UnionUnion FromISuiGuangHook(ISuiGuangHookT _isuiguanghook)
	{
		return new IHookInteractType_UnionUnion
		{
			Type = IHookInteractType_Union.ISuiGuangHook,
			Value = _isuiguanghook
		};
	}

	public IWaterBoxBigWeaponHookT AsIWaterBoxBigWeaponHook()
	{
		return As<IWaterBoxBigWeaponHookT>();
	}

	public static IHookInteractType_UnionUnion FromIWaterBoxBigWeaponHook(IWaterBoxBigWeaponHookT _iwaterboxbigweaponhook)
	{
		return new IHookInteractType_UnionUnion
		{
			Type = IHookInteractType_Union.IWaterBoxBigWeaponHook,
			Value = _iwaterboxbigweaponhook
		};
	}

	public IMechTransformHookT AsIMechTransformHook()
	{
		return As<IMechTransformHookT>();
	}

	public static IHookInteractType_UnionUnion FromIMechTransformHook(IMechTransformHookT _imechtransformhook)
	{
		return new IHookInteractType_UnionUnion
		{
			Type = IHookInteractType_Union.IMechTransformHook,
			Value = _imechtransformhook
		};
	}

	public IKiteHookT AsIKiteHook()
	{
		return As<IKiteHookT>();
	}

	public static IHookInteractType_UnionUnion FromIKiteHook(IKiteHookT _ikitehook)
	{
		return new IHookInteractType_UnionUnion
		{
			Type = IHookInteractType_Union.IKiteHook,
			Value = _ikitehook
		};
	}

	public IRagDollJumpingPointT AsIRagDollJumpingPoint()
	{
		return As<IRagDollJumpingPointT>();
	}

	public static IHookInteractType_UnionUnion FromIRagDollJumpingPoint(IRagDollJumpingPointT _iragdolljumpingpoint)
	{
		return new IHookInteractType_UnionUnion
		{
			Type = IHookInteractType_Union.IRagDollJumpingPoint,
			Value = _iragdolljumpingpoint
		};
	}

	public IRagDollClimbingPointT AsIRagDollClimbingPoint()
	{
		return As<IRagDollClimbingPointT>();
	}

	public static IHookInteractType_UnionUnion FromIRagDollClimbingPoint(IRagDollClimbingPointT _iragdollclimbingpoint)
	{
		return new IHookInteractType_UnionUnion
		{
			Type = IHookInteractType_Union.IRagDollClimbingPoint,
			Value = _iragdollclimbingpoint
		};
	}

	public IFoxJumpingPointT AsIFoxJumpingPoint()
	{
		return As<IFoxJumpingPointT>();
	}

	public static IHookInteractType_UnionUnion FromIFoxJumpingPoint(IFoxJumpingPointT _ifoxjumpingpoint)
	{
		return new IHookInteractType_UnionUnion
		{
			Type = IHookInteractType_Union.IFoxJumpingPoint,
			Value = _ifoxjumpingpoint
		};
	}

	public ISlashHookT AsISlashHook()
	{
		return As<ISlashHookT>();
	}

	public static IHookInteractType_UnionUnion FromISlashHook(ISlashHookT _islashhook)
	{
		return new IHookInteractType_UnionUnion
		{
			Type = IHookInteractType_Union.ISlashHook,
			Value = _islashhook
		};
	}

	public IChargeSlashHookT AsIChargeSlashHook()
	{
		return As<IChargeSlashHookT>();
	}

	public static IHookInteractType_UnionUnion FromIChargeSlashHook(IChargeSlashHookT _ichargeslashhook)
	{
		return new IHookInteractType_UnionUnion
		{
			Type = IHookInteractType_Union.IChargeSlashHook,
			Value = _ichargeslashhook
		};
	}

	public IGravityHookT AsIGravityHook()
	{
		return As<IGravityHookT>();
	}

	public static IHookInteractType_UnionUnion FromIGravityHook(IGravityHookT _igravityhook)
	{
		return new IHookInteractType_UnionUnion
		{
			Type = IHookInteractType_Union.IGravityHook,
			Value = _igravityhook
		};
	}

	public IFlyingFeatherT AsIFlyingFeather()
	{
		return As<IFlyingFeatherT>();
	}

	public static IHookInteractType_UnionUnion FromIFlyingFeather(IFlyingFeatherT _iflyingfeather)
	{
		return new IHookInteractType_UnionUnion
		{
			Type = IHookInteractType_Union.IFlyingFeather,
			Value = _iflyingfeather
		};
	}

	public IPilotThrowT AsIPilotThrow()
	{
		return As<IPilotThrowT>();
	}

	public static IHookInteractType_UnionUnion FromIPilotThrow(IPilotThrowT _ipilotthrow)
	{
		return new IHookInteractType_UnionUnion
		{
			Type = IHookInteractType_Union.IPilotThrow,
			Value = _ipilotthrow
		};
	}

	public ISunSpiritLauncherT AsISunSpiritLauncher()
	{
		return As<ISunSpiritLauncherT>();
	}

	public static IHookInteractType_UnionUnion FromISunSpiritLauncher(ISunSpiritLauncherT _isunspiritlauncher)
	{
		return new IHookInteractType_UnionUnion
		{
			Type = IHookInteractType_Union.ISunSpiritLauncher,
			Value = _isunspiritlauncher
		};
	}

	public ICableWayT AsICableWay()
	{
		return As<ICableWayT>();
	}

	public static IHookInteractType_UnionUnion FromICableWay(ICableWayT _icableway)
	{
		return new IHookInteractType_UnionUnion
		{
			Type = IHookInteractType_Union.ICableWay,
			Value = _icableway
		};
	}

	public IFollowerShootT AsIFollowerShoot()
	{
		return As<IFollowerShootT>();
	}

	public static IHookInteractType_UnionUnion FromIFollowerShoot(IFollowerShootT _ifollowershoot)
	{
		return new IHookInteractType_UnionUnion
		{
			Type = IHookInteractType_Union.IFollowerShoot,
			Value = _ifollowershoot
		};
	}

	public IMotorPullInteractT AsIMotorPullInteract()
	{
		return As<IMotorPullInteractT>();
	}

	public static IHookInteractType_UnionUnion FromIMotorPullInteract(IMotorPullInteractT _imotorpullinteract)
	{
		return new IHookInteractType_UnionUnion
		{
			Type = IHookInteractType_Union.IMotorPullInteract,
			Value = _imotorpullinteract
		};
	}

	public IHookSpaceStationEnergyCoreT AsIHookSpaceStationEnergyCore()
	{
		return As<IHookSpaceStationEnergyCoreT>();
	}

	public static IHookInteractType_UnionUnion FromIHookSpaceStationEnergyCore(IHookSpaceStationEnergyCoreT _ihookspacestationenergycore)
	{
		return new IHookInteractType_UnionUnion
		{
			Type = IHookInteractType_Union.IHookSpaceStationEnergyCore,
			Value = _ihookspacestationenergycore
		};
	}

	public IMotorEjectHookT AsIMotorEjectHook()
	{
		return As<IMotorEjectHookT>();
	}

	public static IHookInteractType_UnionUnion FromIMotorEjectHook(IMotorEjectHookT _imotorejecthook)
	{
		return new IHookInteractType_UnionUnion
		{
			Type = IHookInteractType_Union.IMotorEjectHook,
			Value = _imotorejecthook
		};
	}

	public IChongLouHookT AsIChongLouHook()
	{
		return As<IChongLouHookT>();
	}

	public static IHookInteractType_UnionUnion FromIChongLouHook(IChongLouHookT _ichonglouhook)
	{
		return new IHookInteractType_UnionUnion
		{
			Type = IHookInteractType_Union.IChongLouHook,
			Value = _ichonglouhook
		};
	}

	public static int Pack(FlatBufferBuilder builder, IHookInteractType_UnionUnion _o)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IHookInteractType_Union.IHookInteractType => IHookInteractType.Pack(builder, _o.AsIHookInteractType()).Value, 
			IHookInteractType_Union.IFixedPointHook => IFixedPointHook.Pack(builder, _o.AsIFixedPointHook()).Value, 
			IHookInteractType_Union.IMovementPointHook => IMovementPointHook.Pack(builder, _o.AsIMovementPointHook()).Value, 
			IHookInteractType_Union.ISuiGuangHook => ISuiGuangHook.Pack(builder, _o.AsISuiGuangHook()).Value, 
			IHookInteractType_Union.IWaterBoxBigWeaponHook => IWaterBoxBigWeaponHook.Pack(builder, _o.AsIWaterBoxBigWeaponHook()).Value, 
			IHookInteractType_Union.IMechTransformHook => IMechTransformHook.Pack(builder, _o.AsIMechTransformHook()).Value, 
			IHookInteractType_Union.IKiteHook => IKiteHook.Pack(builder, _o.AsIKiteHook()).Value, 
			IHookInteractType_Union.IRagDollJumpingPoint => IRagDollJumpingPoint.Pack(builder, _o.AsIRagDollJumpingPoint()).Value, 
			IHookInteractType_Union.IRagDollClimbingPoint => IRagDollClimbingPoint.Pack(builder, _o.AsIRagDollClimbingPoint()).Value, 
			IHookInteractType_Union.IFoxJumpingPoint => IFoxJumpingPoint.Pack(builder, _o.AsIFoxJumpingPoint()).Value, 
			IHookInteractType_Union.ISlashHook => ISlashHook.Pack(builder, _o.AsISlashHook()).Value, 
			IHookInteractType_Union.IChargeSlashHook => IChargeSlashHook.Pack(builder, _o.AsIChargeSlashHook()).Value, 
			IHookInteractType_Union.IGravityHook => IGravityHook.Pack(builder, _o.AsIGravityHook()).Value, 
			IHookInteractType_Union.IFlyingFeather => IFlyingFeather.Pack(builder, _o.AsIFlyingFeather()).Value, 
			IHookInteractType_Union.IPilotThrow => IPilotThrow.Pack(builder, _o.AsIPilotThrow()).Value, 
			IHookInteractType_Union.ISunSpiritLauncher => ISunSpiritLauncher.Pack(builder, _o.AsISunSpiritLauncher()).Value, 
			IHookInteractType_Union.ICableWay => ICableWay.Pack(builder, _o.AsICableWay()).Value, 
			IHookInteractType_Union.IFollowerShoot => IFollowerShoot.Pack(builder, _o.AsIFollowerShoot()).Value, 
			IHookInteractType_Union.IMotorPullInteract => IMotorPullInteract.Pack(builder, _o.AsIMotorPullInteract()).Value, 
			IHookInteractType_Union.IHookSpaceStationEnergyCore => IHookSpaceStationEnergyCore.Pack(builder, _o.AsIHookSpaceStationEnergyCore()).Value, 
			IHookInteractType_Union.IMotorEjectHook => IMotorEjectHook.Pack(builder, _o.AsIMotorEjectHook()).Value, 
			IHookInteractType_Union.IChongLouHook => IChongLouHook.Pack(builder, _o.AsIChongLouHook()).Value, 
			_ => 0, 
		};
	}
}
