using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMechStuntDive : IFlatbufferObject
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

	public static IMechStuntDive GetRootAsIMechStuntDive(ByteBuffer _bb)
	{
		return GetRootAsIMechStuntDive(_bb, default);
	}

	public static IMechStuntDive GetRootAsIMechStuntDive(ByteBuffer _bb, IMechStuntDive obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMechStuntDive __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMechStuntDive> CreateIMechStuntDive(FlatBufferBuilder builder, EMechStuntType Type = EMechStuntType.Dive)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMechStuntDive(builder);
	}

	public static void StartIMechStuntDive(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMechStuntType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMechStuntDive> EndIMechStuntDive(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMechStuntDive>(builder.EndTable());
	}

	public IMechStuntDiveT UnPack()
	{
		IMechStuntDiveT mechStuntDiveT = new IMechStuntDiveT();
		UnPackTo(mechStuntDiveT);
		return mechStuntDiveT;
	}

	public void UnPackTo(IMechStuntDiveT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMechStuntDive> Pack(FlatBufferBuilder builder, IMechStuntDiveT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMechStuntDive(builder, _o.Type);
	}
}
