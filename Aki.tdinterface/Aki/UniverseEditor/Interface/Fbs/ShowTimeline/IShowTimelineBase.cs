using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public struct IShowTimelineBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EShowTimelineType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EShowTimelineType.Checkpoint;
			}
			return (EShowTimelineType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IShowTimelineBase GetRootAsIShowTimelineBase(ByteBuffer _bb)
	{
		return GetRootAsIShowTimelineBase(_bb, default);
	}

	public static IShowTimelineBase GetRootAsIShowTimelineBase(ByteBuffer _bb, IShowTimelineBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowTimelineBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IShowTimelineBase> CreateIShowTimelineBase(FlatBufferBuilder builder, EShowTimelineType Type = EShowTimelineType.Checkpoint)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIShowTimelineBase(builder);
	}

	public static void StartIShowTimelineBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EShowTimelineType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IShowTimelineBase> EndIShowTimelineBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowTimelineBase>(builder.EndTable());
	}

	public IShowTimelineBaseT UnPack()
	{
		IShowTimelineBaseT showTimelineBaseT = new IShowTimelineBaseT();
		UnPackTo(showTimelineBaseT);
		return showTimelineBaseT;
	}

	public void UnPackTo(IShowTimelineBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IShowTimelineBase> Pack(FlatBufferBuilder builder, IShowTimelineBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIShowTimelineBase(builder, _o.Type);
	}
}
