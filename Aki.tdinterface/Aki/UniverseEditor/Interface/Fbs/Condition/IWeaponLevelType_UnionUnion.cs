using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IWeaponLevelType_UnionUnion
{
	public IWeaponLevelType_Union Type { get; set; }

	public object Value { get; set; }

	public IWeaponLevelType_UnionUnion()
	{
		Type = IWeaponLevelType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IWeaponLevelTypeT AsIWeaponLevelType()
	{
		return As<IWeaponLevelTypeT>();
	}

	public static IWeaponLevelType_UnionUnion FromIWeaponLevelType(IWeaponLevelTypeT _iweaponleveltype)
	{
		return new IWeaponLevelType_UnionUnion
		{
			Type = IWeaponLevelType_Union.IWeaponLevelType,
			Value = _iweaponleveltype
		};
	}

	public ISpecifyRoleWeaponLevelT AsISpecifyRoleWeaponLevel()
	{
		return As<ISpecifyRoleWeaponLevelT>();
	}

	public static IWeaponLevelType_UnionUnion FromISpecifyRoleWeaponLevel(ISpecifyRoleWeaponLevelT _ispecifyroleweaponlevel)
	{
		return new IWeaponLevelType_UnionUnion
		{
			Type = IWeaponLevelType_Union.ISpecifyRoleWeaponLevel,
			Value = _ispecifyroleweaponlevel
		};
	}

	public static int Pack(FlatBufferBuilder builder, IWeaponLevelType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IWeaponLevelType_Union.IWeaponLevelType => IWeaponLevelType.Pack(builder, _o.AsIWeaponLevelType()).Value, 
			IWeaponLevelType_Union.ISpecifyRoleWeaponLevel => ISpecifyRoleWeaponLevel.Pack(builder, _o.AsISpecifyRoleWeaponLevel()).Value, 
			_ => 0, 
		};
	}
}
