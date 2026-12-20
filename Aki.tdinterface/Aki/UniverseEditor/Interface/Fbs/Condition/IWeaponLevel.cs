using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IWeaponLevel : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFormationRoleInfoType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFormationRoleInfoType.RoleLevel;
			}
			return (EFormationRoleInfoType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ISpecifyRoleWeaponLevel? Option
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ISpecifyRoleWeaponLevel).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IWeaponLevel GetRootAsIWeaponLevel(ByteBuffer _bb)
	{
		return GetRootAsIWeaponLevel(_bb, default);
	}

	public static IWeaponLevel GetRootAsIWeaponLevel(ByteBuffer _bb, IWeaponLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWeaponLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
