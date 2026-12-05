using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelPerformanceActivityAction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisualNovelPerformanceType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisualNovelPerformanceType.Enter;
			}
			return (EVisualNovelPerformanceType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float StartTime
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public IVisualNovelActivityActionSolarSchool? ActivityActionConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVisualNovelActivityActionSolarSchool).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IVisualNovelPerformanceActivityAction GetRootAsIVisualNovelPerformanceActivityAction(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelPerformanceActivityAction(_bb, default);
	}

	public static IVisualNovelPerformanceActivityAction GetRootAsIVisualNovelPerformanceActivityAction(ByteBuffer _bb, IVisualNovelPerformanceActivityAction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelPerformanceActivityAction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelPerformanceActivityAction> CreateIVisualNovelPerformanceActivityAction(FlatBufferBuilder builder, EVisualNovelPerformanceType Type = EVisualNovelPerformanceType.Enter, float StartTime = 0f, Offset<IVisualNovelActivityActionSolarSchool> ActivityActionConfigOffset = default(Offset<IVisualNovelActivityActionSolarSchool>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddActivityActionConfig(builder, ActivityActionConfigOffset);
		AddStartTime(builder, StartTime);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIVisualNovelPerformanceActivityAction(builder);
	}

	public static void StartIVisualNovelPerformanceActivityAction(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelPerformanceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStartTime(FlatBufferBuilder builder, float startTime)
	{
		builder.AddFloat(1, startTime, 0.0);
	}

	public static void AddActivityActionConfig(FlatBufferBuilder builder, Offset<IVisualNovelActivityActionSolarSchool> activityActionConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, activityActionConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IVisualNovelPerformanceActivityAction> EndIVisualNovelPerformanceActivityAction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelPerformanceActivityAction>(builder.EndTable());
	}

	public IVisualNovelPerformanceActivityActionT UnPack()
	{
		IVisualNovelPerformanceActivityActionT visualNovelPerformanceActivityActionT = new IVisualNovelPerformanceActivityActionT();
		UnPackTo(visualNovelPerformanceActivityActionT);
		return visualNovelPerformanceActivityActionT;
	}

	public void UnPackTo(IVisualNovelPerformanceActivityActionT _o)
	{
		_o.Type = Type;
		_o.StartTime = StartTime;
		_o.ActivityActionConfig = (ActivityActionConfig.HasValue ? ActivityActionConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IVisualNovelPerformanceActivityAction> Pack(FlatBufferBuilder builder, IVisualNovelPerformanceActivityActionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVisualNovelActivityActionSolarSchool> activityActionConfigOffset = ((_o.ActivityActionConfig == null) ? default(Offset<IVisualNovelActivityActionSolarSchool>) : IVisualNovelActivityActionSolarSchool.Pack(builder, _o.ActivityActionConfig));
		return CreateIVisualNovelPerformanceActivityAction(builder, _o.Type, _o.StartTime, activityActionConfigOffset, _o.NullMask);
	}
}
