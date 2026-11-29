using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IWeaponLevelType : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWeaponLevelType GetRootAsIWeaponLevelType(ByteBuffer _bb)
	{
		return GetRootAsIWeaponLevelType(_bb, default);
	}

	public static IWeaponLevelType GetRootAsIWeaponLevelType(ByteBuffer _bb, IWeaponLevelType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWeaponLevelType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWeaponLevelType> CreateIWeaponLevelType(FlatBufferBuilder builder, EWeaponLevelType Type = EWeaponLevelType.SpecifyRole)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIWeaponLevelType(builder);
	}

	public static void StartIWeaponLevelType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EWeaponLevelType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IWeaponLevelType> EndIWeaponLevelType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWeaponLevelType>(builder.EndTable());
	}

	public IWeaponLevelTypeT UnPack()
	{
		IWeaponLevelTypeT weaponLevelTypeT = new IWeaponLevelTypeT();
		UnPackTo(weaponLevelTypeT);
		return weaponLevelTypeT;
	}

	public void UnPackTo(IWeaponLevelTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IWeaponLevelType> Pack(FlatBufferBuilder builder, IWeaponLevelTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWeaponLevelType(builder, _o.Type);
	}
}
