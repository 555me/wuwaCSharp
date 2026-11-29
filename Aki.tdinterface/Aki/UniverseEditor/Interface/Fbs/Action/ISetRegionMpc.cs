using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetRegionMpc : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERegionConfigType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERegionConfigType.Mpc;
			}
			return (ERegionConfigType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RegionMpcId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetRegionMpc GetRootAsISetRegionMpc(ByteBuffer _bb)
	{
		return GetRootAsISetRegionMpc(_bb, default);
	}

	public static ISetRegionMpc GetRootAsISetRegionMpc(ByteBuffer _bb, ISetRegionMpc obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetRegionMpc __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetRegionMpc> CreateISetRegionMpc(FlatBufferBuilder builder, ERegionConfigType Type = ERegionConfigType.Mpc, int RegionMpcId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRegionMpcId(builder, RegionMpcId);
		AddType(builder, Type);
		return EndISetRegionMpc(builder);
	}

	public static void StartISetRegionMpc(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ERegionConfigType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRegionMpcId(FlatBufferBuilder builder, int regionMpcId)
	{
		builder.AddInt(1, regionMpcId, 0);
	}

	public static Offset<ISetRegionMpc> EndISetRegionMpc(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetRegionMpc>(builder.EndTable());
	}

	public ISetRegionMpcT UnPack()
	{
		ISetRegionMpcT setRegionMpcT = new ISetRegionMpcT();
		UnPackTo(setRegionMpcT);
		return setRegionMpcT;
	}

	public void UnPackTo(ISetRegionMpcT _o)
	{
		_o.Type = Type;
		_o.RegionMpcId = RegionMpcId;
	}

	public static Offset<ISetRegionMpc> Pack(FlatBufferBuilder builder, ISetRegionMpcT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISetRegionMpc(builder, _o.Type, _o.RegionMpcId);
	}
}
