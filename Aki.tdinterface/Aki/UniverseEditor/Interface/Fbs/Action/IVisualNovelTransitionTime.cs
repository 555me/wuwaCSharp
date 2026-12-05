using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelTransitionTime : IFlatbufferObject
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

	public IVisualNovelDate? EndDate
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVisualNovelDate).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int EndPeriodId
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

	public bool IsFullScreen
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IVisualNovelTransitionTime GetRootAsIVisualNovelTransitionTime(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelTransitionTime(_bb, default);
	}

	public static IVisualNovelTransitionTime GetRootAsIVisualNovelTransitionTime(ByteBuffer _bb, IVisualNovelTransitionTime obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelTransitionTime __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelTransitionTime> CreateIVisualNovelTransitionTime(FlatBufferBuilder builder, EVisualNovelTransitionType Type = EVisualNovelTransitionType.Location, Offset<IVisualNovelDate> EndDateOffset = default(Offset<IVisualNovelDate>), int EndPeriodId = 0, bool IsFullScreen = false, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddEndPeriodId(builder, EndPeriodId);
		AddEndDate(builder, EndDateOffset);
		AddNullMask(builder, NullMask);
		AddIsFullScreen(builder, IsFullScreen);
		AddType(builder, Type);
		return EndIVisualNovelTransitionTime(builder);
	}

	public static void StartIVisualNovelTransitionTime(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelTransitionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEndDate(FlatBufferBuilder builder, Offset<IVisualNovelDate> endDateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, endDateOffset.Value, 0);
	}

	public static void AddEndPeriodId(FlatBufferBuilder builder, int endPeriodId)
	{
		builder.AddInt(2, endPeriodId, 0);
	}

	public static void AddIsFullScreen(FlatBufferBuilder builder, bool isFullScreen)
	{
		builder.AddBool(3, isFullScreen, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IVisualNovelTransitionTime> EndIVisualNovelTransitionTime(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelTransitionTime>(builder.EndTable());
	}

	public IVisualNovelTransitionTimeT UnPack()
	{
		IVisualNovelTransitionTimeT visualNovelTransitionTimeT = new IVisualNovelTransitionTimeT();
		UnPackTo(visualNovelTransitionTimeT);
		return visualNovelTransitionTimeT;
	}

	public void UnPackTo(IVisualNovelTransitionTimeT _o)
	{
		_o.Type = Type;
		_o.EndDate = (EndDate.HasValue ? EndDate.Value.UnPack() : null);
		_o.EndPeriodId = EndPeriodId;
		_o.IsFullScreen = IsFullScreen;
		_o.NullMask = NullMask;
	}

	public static Offset<IVisualNovelTransitionTime> Pack(FlatBufferBuilder builder, IVisualNovelTransitionTimeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVisualNovelDate> endDateOffset = ((_o.EndDate == null) ? default(Offset<IVisualNovelDate>) : IVisualNovelDate.Pack(builder, _o.EndDate));
		return CreateIVisualNovelTransitionTime(builder, _o.Type, endDateOffset, _o.EndPeriodId, _o.IsFullScreen, _o.NullMask);
	}
}
