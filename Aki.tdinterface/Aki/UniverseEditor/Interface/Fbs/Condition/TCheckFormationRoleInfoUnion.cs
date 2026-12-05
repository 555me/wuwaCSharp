using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class TCheckFormationRoleInfoUnion
{
	public TCheckFormationRoleInfo Type { get; set; }

	public object Value { get; set; }

	public TCheckFormationRoleInfoUnion()
	{
		Type = TCheckFormationRoleInfo.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFeatureCollectionLevelT AsIFeatureCollectionLevel()
	{
		return As<IFeatureCollectionLevelT>();
	}

	public static TCheckFormationRoleInfoUnion FromIFeatureCollectionLevel(IFeatureCollectionLevelT _ifeaturecollectionlevel)
	{
		return new TCheckFormationRoleInfoUnion
		{
			Type = TCheckFormationRoleInfo.IFeatureCollectionLevel,
			Value = _ifeaturecollectionlevel
		};
	}

	public IHasEquippedVisionT AsIHasEquippedVision()
	{
		return As<IHasEquippedVisionT>();
	}

	public static TCheckFormationRoleInfoUnion FromIHasEquippedVision(IHasEquippedVisionT _ihasequippedvision)
	{
		return new TCheckFormationRoleInfoUnion
		{
			Type = TCheckFormationRoleInfo.IHasEquippedVision,
			Value = _ihasequippedvision
		};
	}

	public IHasUpgradableVisionT AsIHasUpgradableVision()
	{
		return As<IHasUpgradableVisionT>();
	}

	public static TCheckFormationRoleInfoUnion FromIHasUpgradableVision(IHasUpgradableVisionT _ihasupgradablevision)
	{
		return new TCheckFormationRoleInfoUnion
		{
			Type = TCheckFormationRoleInfo.IHasUpgradableVision,
			Value = _ihasupgradablevision
		};
	}

	public IRoleLevelT AsIRoleLevel()
	{
		return As<IRoleLevelT>();
	}

	public static TCheckFormationRoleInfoUnion FromIRoleLevel(IRoleLevelT _irolelevel)
	{
		return new TCheckFormationRoleInfoUnion
		{
			Type = TCheckFormationRoleInfo.IRoleLevel,
			Value = _irolelevel
		};
	}

	public IWeaponLevelT AsIWeaponLevel()
	{
		return As<IWeaponLevelT>();
	}

	public static TCheckFormationRoleInfoUnion FromIWeaponLevel(IWeaponLevelT _iweaponlevel)
	{
		return new TCheckFormationRoleInfoUnion
		{
			Type = TCheckFormationRoleInfo.IWeaponLevel,
			Value = _iweaponlevel
		};
	}

	public static int Pack(FlatBufferBuilder builder, TCheckFormationRoleInfoUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TCheckFormationRoleInfo.IFeatureCollectionLevel => IFeatureCollectionLevel.Pack(builder, _o.AsIFeatureCollectionLevel()).Value, 
			TCheckFormationRoleInfo.IHasEquippedVision => IHasEquippedVision.Pack(builder, _o.AsIHasEquippedVision()).Value, 
			TCheckFormationRoleInfo.IHasUpgradableVision => IHasUpgradableVision.Pack(builder, _o.AsIHasUpgradableVision()).Value, 
			TCheckFormationRoleInfo.IRoleLevel => IRoleLevel.Pack(builder, _o.AsIRoleLevel()).Value, 
			TCheckFormationRoleInfo.IWeaponLevel => IWeaponLevel.Pack(builder, _o.AsIWeaponLevel()).Value, 
			_ => 0, 
		};
	}
}
