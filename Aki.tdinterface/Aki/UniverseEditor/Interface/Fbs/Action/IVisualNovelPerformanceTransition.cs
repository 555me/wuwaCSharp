using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelPerformanceTransition : IFlatbufferObject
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

	public IVisualNovelTransitionPerformanceSolarSchool? TransitionPerformanceConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVisualNovelTransitionPerformanceSolarSchool).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IVisualNovelPerformanceTransition GetRootAsIVisualNovelPerformanceTransition(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelPerformanceTransition(_bb, default);
	}

	public static IVisualNovelPerformanceTransition GetRootAsIVisualNovelPerformanceTransition(ByteBuffer _bb, IVisualNovelPerformanceTransition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelPerformanceTransition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelPerformanceTransition> CreateIVisualNovelPerformanceTransition(FlatBufferBuilder builder, EVisualNovelPerformanceType Type = EVisualNovelPerformanceType.Enter, float StartTime = 0f, Offset<IVisualNovelTransitionPerformanceSolarSchool> TransitionPerformanceConfigOffset = default(Offset<IVisualNovelTransitionPerformanceSolarSchool>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTransitionPerformanceConfig(builder, TransitionPerformanceConfigOffset);
		AddStartTime(builder, StartTime);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIVisualNovelPerformanceTransition(builder);
	}

	public static void StartIVisualNovelPerformanceTransition(FlatBufferBuilder builder)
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

	public static void AddTransitionPerformanceConfig(FlatBufferBuilder builder, Offset<IVisualNovelTransitionPerformanceSolarSchool> transitionPerformanceConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, transitionPerformanceConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IVisualNovelPerformanceTransition> EndIVisualNovelPerformanceTransition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelPerformanceTransition>(builder.EndTable());
	}

	public IVisualNovelPerformanceTransitionT UnPack()
	{
		IVisualNovelPerformanceTransitionT visualNovelPerformanceTransitionT = new IVisualNovelPerformanceTransitionT();
		UnPackTo(visualNovelPerformanceTransitionT);
		return visualNovelPerformanceTransitionT;
	}

	public void UnPackTo(IVisualNovelPerformanceTransitionT _o)
	{
		_o.Type = Type;
		_o.StartTime = StartTime;
		_o.TransitionPerformanceConfig = (TransitionPerformanceConfig.HasValue ? TransitionPerformanceConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IVisualNovelPerformanceTransition> Pack(FlatBufferBuilder builder, IVisualNovelPerformanceTransitionT _o)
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
		Offset<IVisualNovelTransitionPerformanceSolarSchool> transitionPerformanceConfigOffset = ((_o.TransitionPerformanceConfig == null) ? default(Offset<IVisualNovelTransitionPerformanceSolarSchool>) : IVisualNovelTransitionPerformanceSolarSchool.Pack(builder, _o.TransitionPerformanceConfig));
		return CreateIVisualNovelPerformanceTransition(builder, _o.Type, _o.StartTime, transitionPerformanceConfigOffset, _o.NullMask);
	}
}
