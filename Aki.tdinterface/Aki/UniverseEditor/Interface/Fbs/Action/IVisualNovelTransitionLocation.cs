using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelTransitionLocation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisualNovelTransitionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisualNovelTransitionType.Location;
			}
			return (EVisualNovelTransitionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LocationId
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

	public int TransitionBackgroundId
	{
		get
		{
			int num = __p.__offset(8);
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
			int num = __p.__offset(10);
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

	public static IVisualNovelTransitionLocation GetRootAsIVisualNovelTransitionLocation(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelTransitionLocation(_bb, default);
	}

	public static IVisualNovelTransitionLocation GetRootAsIVisualNovelTransitionLocation(ByteBuffer _bb, IVisualNovelTransitionLocation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelTransitionLocation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelTransitionLocation> CreateIVisualNovelTransitionLocation(FlatBufferBuilder builder, EVisualNovelTransitionType Type = EVisualNovelTransitionType.Location, int LocationId = 0, int TransitionBackgroundId = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTransitionBackgroundId(builder, TransitionBackgroundId);
		AddLocationId(builder, LocationId);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIVisualNovelTransitionLocation(builder);
	}

	public static void StartIVisualNovelTransitionLocation(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelTransitionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLocationId(FlatBufferBuilder builder, int locationId)
	{
		builder.AddInt(1, locationId, 0);
	}

	public static void AddTransitionBackgroundId(FlatBufferBuilder builder, int transitionBackgroundId)
	{
		builder.AddInt(2, transitionBackgroundId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IVisualNovelTransitionLocation> EndIVisualNovelTransitionLocation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelTransitionLocation>(builder.EndTable());
	}

	public IVisualNovelTransitionLocationT UnPack()
	{
		IVisualNovelTransitionLocationT visualNovelTransitionLocationT = new IVisualNovelTransitionLocationT();
		UnPackTo(visualNovelTransitionLocationT);
		return visualNovelTransitionLocationT;
	}

	public void UnPackTo(IVisualNovelTransitionLocationT _o)
	{
		_o.Type = Type;
		_o.LocationId = LocationId;
		_o.TransitionBackgroundId = TransitionBackgroundId;
		_o.NullMask = NullMask;
	}

	public static Offset<IVisualNovelTransitionLocation> Pack(FlatBufferBuilder builder, IVisualNovelTransitionLocationT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisualNovelTransitionLocation(builder, _o.Type, _o.LocationId, _o.TransitionBackgroundId, _o.NullMask);
	}
}
