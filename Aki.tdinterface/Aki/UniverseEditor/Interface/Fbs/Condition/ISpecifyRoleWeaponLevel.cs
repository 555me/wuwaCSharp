using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ISpecifyRoleWeaponLevel : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWeaponLevelType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWeaponLevelType.SpecifyRole;
			}
			return (EWeaponLevelType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Index
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Level
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISpecifyRoleWeaponLevel GetRootAsISpecifyRoleWeaponLevel(ByteBuffer _bb)
	{
		return GetRootAsISpecifyRoleWeaponLevel(_bb, default);
	}

	public static ISpecifyRoleWeaponLevel GetRootAsISpecifyRoleWeaponLevel(ByteBuffer _bb, ISpecifyRoleWeaponLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpecifyRoleWeaponLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISpecifyRoleWeaponLevel> CreateISpecifyRoleWeaponLevel(FlatBufferBuilder builder, EWeaponLevelType Type = EWeaponLevelType.SpecifyRole, int Index = 0, ECompare Compare = ECompare.Eq, int Level = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddLevel(builder, Level);
		AddIndex(builder, Index);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndISpecifyRoleWeaponLevel(builder);
	}

	public static void StartISpecifyRoleWeaponLevel(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EWeaponLevelType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIndex(FlatBufferBuilder builder, int index)
	{
		builder.AddInt(1, index, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(2, (byte)compare, (byte)0);
	}

	public static void AddLevel(FlatBufferBuilder builder, int level)
	{
		builder.AddInt(3, level, 0);
	}

	public static Offset<ISpecifyRoleWeaponLevel> EndISpecifyRoleWeaponLevel(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpecifyRoleWeaponLevel>(builder.EndTable());
	}

	public ISpecifyRoleWeaponLevelT UnPack()
	{
		ISpecifyRoleWeaponLevelT specifyRoleWeaponLevelT = new ISpecifyRoleWeaponLevelT();
		UnPackTo(specifyRoleWeaponLevelT);
		return specifyRoleWeaponLevelT;
	}

	public void UnPackTo(ISpecifyRoleWeaponLevelT _o)
	{
		_o.Type = Type;
		_o.Index = Index;
		_o.Compare = Compare;
		_o.Level = Level;
	}

	public static Offset<ISpecifyRoleWeaponLevel> Pack(FlatBufferBuilder builder, ISpecifyRoleWeaponLevelT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISpecifyRoleWeaponLevel(builder, _o.Type, _o.Index, _o.Compare, _o.Level);
	}
}
