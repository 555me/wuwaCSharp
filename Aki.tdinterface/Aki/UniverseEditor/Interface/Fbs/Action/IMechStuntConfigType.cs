using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMechStuntConfigType : IFlatbufferObject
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

	public static IMechStuntConfigType GetRootAsIMechStuntConfigType(ByteBuffer _bb)
	{
		return GetRootAsIMechStuntConfigType(_bb, default);
	}

	public static IMechStuntConfigType GetRootAsIMechStuntConfigType(ByteBuffer _bb, IMechStuntConfigType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMechStuntConfigType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMechStuntConfigType> CreateIMechStuntConfigType(FlatBufferBuilder builder, EMechStuntType Type = EMechStuntType.Dive)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMechStuntConfigType(builder);
	}

	public static void StartIMechStuntConfigType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMechStuntType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMechStuntConfigType> EndIMechStuntConfigType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMechStuntConfigType>(builder.EndTable());
	}

	public IMechStuntConfigTypeT UnPack()
	{
		IMechStuntConfigTypeT mechStuntConfigTypeT = new IMechStuntConfigTypeT();
		UnPackTo(mechStuntConfigTypeT);
		return mechStuntConfigTypeT;
	}

	public void UnPackTo(IMechStuntConfigTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMechStuntConfigType> Pack(FlatBufferBuilder builder, IMechStuntConfigTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMechStuntConfigType(builder, _o.Type);
	}
}
