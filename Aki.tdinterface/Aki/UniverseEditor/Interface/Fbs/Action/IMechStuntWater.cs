using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMechStuntWater : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMechStuntType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMechStuntType.Dive;
			}
			return (EMechStuntType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMechStuntWater GetRootAsIMechStuntWater(ByteBuffer _bb)
	{
		return GetRootAsIMechStuntWater(_bb, default);
	}

	public static IMechStuntWater GetRootAsIMechStuntWater(ByteBuffer _bb, IMechStuntWater obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMechStuntWater __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMechStuntWater> CreateIMechStuntWater(FlatBufferBuilder builder, EMechStuntType Type = EMechStuntType.Dive)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMechStuntWater(builder);
	}

	public static void StartIMechStuntWater(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMechStuntType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMechStuntWater> EndIMechStuntWater(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMechStuntWater>(builder.EndTable());
	}

	public IMechStuntWaterT UnPack()
	{
		IMechStuntWaterT mechStuntWaterT = new IMechStuntWaterT();
		UnPackTo(mechStuntWaterT);
		return mechStuntWaterT;
	}

	public void UnPackTo(IMechStuntWaterT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMechStuntWater> Pack(FlatBufferBuilder builder, IMechStuntWaterT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMechStuntWater(builder, _o.Type);
	}
}
