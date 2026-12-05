using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IFormationRoleInfoType_UnionUnion
{
	public IFormationRoleInfoType_Union Type { get; set; }

	public object Value { get; set; }

	public IFormationRoleInfoType_UnionUnion()
	{
		Type = IFormationRoleInfoType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFormationRoleInfoTypeT AsIFormationRoleInfoType()
	{
		return As<IFormationRoleInfoTypeT>();
	}

	public static IFormationRoleInfoType_UnionUnion FromIFormationRoleInfoType(IFormationRoleInfoTypeT _iformationroleinfotype)
	{
		return new IFormationRoleInfoType_UnionUnion
		{
			Type = IFormationRoleInfoType_Union.IFormationRoleInfoType,
			Value = _iformationroleinfotype
		};
	}

	public IRoleLevelT AsIRoleLevel()
	{
		return As<IRoleLevelT>();
	}

	public static IFormationRoleInfoType_UnionUnion FromIRoleLevel(IRoleLevelT _irolelevel)
	{
		return new IFormationRoleInfoType_UnionUnion
		{
			Type = IFormationRoleInfoType_Union.IRoleLevel,
			Value = _irolelevel
		};
	}

	public IWeaponLevelT AsIWeaponLevel()
	{
		return As<IWeaponLevelT>();
	}

	public static IFormationRoleInfoType_UnionUnion FromIWeaponLevel(IWeaponLevelT _iweaponlevel)
	{
		return new IFormationRoleInfoType_UnionUnion
		{
			Type = IFormationRoleInfoType_Union.IWeaponLevel,
			Value = _iweaponlevel
		};
	}

	public IHasEquippedVisionT AsIHasEquippedVision()
	{
		return As<IHasEquippedVisionT>();
	}

	public static IFormationRoleInfoType_UnionUnion FromIHasEquippedVision(IHasEquippedVisionT _ihasequippedvision)
	{
		return new IFormationRoleInfoType_UnionUnion
		{
			Type = IFormationRoleInfoType_Union.IHasEquippedVision,
			Value = _ihasequippedvision
		};
	}

	public IHasUpgradableVisionT AsIHasUpgradableVision()
	{
		return As<IHasUpgradableVisionT>();
	}

	public static IFormationRoleInfoType_UnionUnion FromIHasUpgradableVision(IHasUpgradableVisionT _ihasupgradablevision)
	{
		return new IFormationRoleInfoType_UnionUnion
		{
			Type = IFormationRoleInfoType_Union.IHasUpgradableVision,
			Value = _ihasupgradablevision
		};
	}

	public IFeatureCollectionLevelT AsIFeatureCollectionLevel()
	{
		return As<IFeatureCollectionLevelT>();
	}

	public static IFormationRoleInfoType_UnionUnion FromIFeatureCollectionLevel(IFeatureCollectionLevelT _ifeaturecollectionlevel)
	{
		return new IFormationRoleInfoType_UnionUnion
		{
			Type = IFormationRoleInfoType_Union.IFeatureCollectionLevel,
			Value = _ifeaturecollectionlevel
		};
	}

	public static int Pack(FlatBufferBuilder builder, IFormationRoleInfoType_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IFormationRoleInfoType_Union.IFormationRoleInfoType => IFormationRoleInfoType.Pack(builder, _o.AsIFormationRoleInfoType()).Value, 
			IFormationRoleInfoType_Union.IRoleLevel => IRoleLevel.Pack(builder, _o.AsIRoleLevel()).Value, 
			IFormationRoleInfoType_Union.IWeaponLevel => IWeaponLevel.Pack(builder, _o.AsIWeaponLevel()).Value, 
			IFormationRoleInfoType_Union.IHasEquippedVision => IHasEquippedVision.Pack(builder, _o.AsIHasEquippedVision()).Value, 
			IFormationRoleInfoType_Union.IHasUpgradableVision => IHasUpgradableVision.Pack(builder, _o.AsIHasUpgradableVision()).Value, 
			IFormationRoleInfoType_Union.IFeatureCollectionLevel => IFeatureCollectionLevel.Pack(builder, _o.AsIFeatureCollectionLevel()).Value, 
			_ => 0, 
		};
	}
}
