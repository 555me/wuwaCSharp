using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMechascoutDragTypeBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMechascoutDragType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMechascoutDragType.Instant;
			}
			return (EMechascoutDragType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMechascoutDragTypeBase GetRootAsIMechascoutDragTypeBase(ByteBuffer _bb)
	{
		return GetRootAsIMechascoutDragTypeBase(_bb, default);
	}

	public static IMechascoutDragTypeBase GetRootAsIMechascoutDragTypeBase(ByteBuffer _bb, IMechascoutDragTypeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMechascoutDragTypeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMechascoutDragTypeBase> CreateIMechascoutDragTypeBase(FlatBufferBuilder builder, EMechascoutDragType Type = EMechascoutDragType.Instant)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMechascoutDragTypeBase(builder);
	}

	public static void StartIMechascoutDragTypeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMechascoutDragType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMechascoutDragTypeBase> EndIMechascoutDragTypeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMechascoutDragTypeBase>(builder.EndTable());
	}

	public IMechascoutDragTypeBaseT UnPack()
	{
		IMechascoutDragTypeBaseT mechascoutDragTypeBaseT = new IMechascoutDragTypeBaseT();
		UnPackTo(mechascoutDragTypeBaseT);
		return mechascoutDragTypeBaseT;
	}

	public void UnPackTo(IMechascoutDragTypeBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMechascoutDragTypeBase> Pack(FlatBufferBuilder builder, IMechascoutDragTypeBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMechascoutDragTypeBase(builder, _o.Type);
	}
}
