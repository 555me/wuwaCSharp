using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDarkTideDropItemWeapon : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDarkTideDropItemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDarkTideDropItemType.Item;
			}
			return (EDarkTideDropItemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDarkTideDropItemWeapon GetRootAsIDarkTideDropItemWeapon(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideDropItemWeapon(_bb, default);
	}

	public static IDarkTideDropItemWeapon GetRootAsIDarkTideDropItemWeapon(ByteBuffer _bb, IDarkTideDropItemWeapon obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideDropItemWeapon __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDarkTideDropItemWeapon> CreateIDarkTideDropItemWeapon(FlatBufferBuilder builder, EDarkTideDropItemType Type = EDarkTideDropItemType.Item)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDarkTideDropItemWeapon(builder);
	}

	public static void StartIDarkTideDropItemWeapon(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDarkTideDropItemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDarkTideDropItemWeapon> EndIDarkTideDropItemWeapon(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideDropItemWeapon>(builder.EndTable());
	}

	public IDarkTideDropItemWeaponT UnPack()
	{
		IDarkTideDropItemWeaponT darkTideDropItemWeaponT = new IDarkTideDropItemWeaponT();
		UnPackTo(darkTideDropItemWeaponT);
		return darkTideDropItemWeaponT;
	}

	public void UnPackTo(IDarkTideDropItemWeaponT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDarkTideDropItemWeapon> Pack(FlatBufferBuilder builder, IDarkTideDropItemWeaponT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDarkTideDropItemWeapon(builder, _o.Type);
	}
}
