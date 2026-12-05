using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDurabilityWorn : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int SlightWear
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SevereWear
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDurabilityWorn GetRootAsIDurabilityWorn(ByteBuffer _bb)
	{
		return GetRootAsIDurabilityWorn(_bb, default);
	}

	public static IDurabilityWorn GetRootAsIDurabilityWorn(ByteBuffer _bb, IDurabilityWorn obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDurabilityWorn __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDurabilityWorn> CreateIDurabilityWorn(FlatBufferBuilder builder, int SlightWear = 0, int SevereWear = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddSevereWear(builder, SevereWear);
		AddSlightWear(builder, SlightWear);
		AddNullMask(builder, NullMask);
		return EndIDurabilityWorn(builder);
	}

	public static void StartIDurabilityWorn(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddSlightWear(FlatBufferBuilder builder, int slightWear)
	{
		builder.AddInt(0, slightWear, 0);
	}

	public static void AddSevereWear(FlatBufferBuilder builder, int severeWear)
	{
		builder.AddInt(1, severeWear, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IDurabilityWorn> EndIDurabilityWorn(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDurabilityWorn>(builder.EndTable());
	}

	public IDurabilityWornT UnPack()
	{
		IDurabilityWornT durabilityWornT = new IDurabilityWornT();
		UnPackTo(durabilityWornT);
		return durabilityWornT;
	}

	public void UnPackTo(IDurabilityWornT _o)
	{
		_o.SlightWear = SlightWear;
		_o.SevereWear = SevereWear;
		_o.NullMask = NullMask;
	}

	public static Offset<IDurabilityWorn> Pack(FlatBufferBuilder builder, IDurabilityWornT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDurabilityWorn(builder, _o.SlightWear, _o.SevereWear, _o.NullMask);
	}
}
