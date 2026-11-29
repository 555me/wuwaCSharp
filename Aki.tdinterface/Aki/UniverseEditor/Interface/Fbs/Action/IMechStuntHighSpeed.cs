using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMechStuntHighSpeed : IFlatbufferObject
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

	public static IMechStuntHighSpeed GetRootAsIMechStuntHighSpeed(ByteBuffer _bb)
	{
		return GetRootAsIMechStuntHighSpeed(_bb, default);
	}

	public static IMechStuntHighSpeed GetRootAsIMechStuntHighSpeed(ByteBuffer _bb, IMechStuntHighSpeed obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMechStuntHighSpeed __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMechStuntHighSpeed> CreateIMechStuntHighSpeed(FlatBufferBuilder builder, EMechStuntType Type = EMechStuntType.Dive)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMechStuntHighSpeed(builder);
	}

	public static void StartIMechStuntHighSpeed(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMechStuntType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMechStuntHighSpeed> EndIMechStuntHighSpeed(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMechStuntHighSpeed>(builder.EndTable());
	}

	public IMechStuntHighSpeedT UnPack()
	{
		IMechStuntHighSpeedT mechStuntHighSpeedT = new IMechStuntHighSpeedT();
		UnPackTo(mechStuntHighSpeedT);
		return mechStuntHighSpeedT;
	}

	public void UnPackTo(IMechStuntHighSpeedT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMechStuntHighSpeed> Pack(FlatBufferBuilder builder, IMechStuntHighSpeedT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMechStuntHighSpeed(builder, _o.Type);
	}
}
