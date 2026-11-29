using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelPerformanceBase : IFlatbufferObject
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IVisualNovelPerformanceBase GetRootAsIVisualNovelPerformanceBase(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelPerformanceBase(_bb, default);
	}

	public static IVisualNovelPerformanceBase GetRootAsIVisualNovelPerformanceBase(ByteBuffer _bb, IVisualNovelPerformanceBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelPerformanceBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelPerformanceBase> CreateIVisualNovelPerformanceBase(FlatBufferBuilder builder, EVisualNovelPerformanceType Type = EVisualNovelPerformanceType.Enter, float StartTime = 0f, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddStartTime(builder, StartTime);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIVisualNovelPerformanceBase(builder);
	}

	public static void StartIVisualNovelPerformanceBase(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelPerformanceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStartTime(FlatBufferBuilder builder, float startTime)
	{
		builder.AddFloat(1, startTime, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IVisualNovelPerformanceBase> EndIVisualNovelPerformanceBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelPerformanceBase>(builder.EndTable());
	}

	public IVisualNovelPerformanceBaseT UnPack()
	{
		IVisualNovelPerformanceBaseT visualNovelPerformanceBaseT = new IVisualNovelPerformanceBaseT();
		UnPackTo(visualNovelPerformanceBaseT);
		return visualNovelPerformanceBaseT;
	}

	public void UnPackTo(IVisualNovelPerformanceBaseT _o)
	{
		_o.Type = Type;
		_o.StartTime = StartTime;
		_o.NullMask = NullMask;
	}

	public static Offset<IVisualNovelPerformanceBase> Pack(FlatBufferBuilder builder, IVisualNovelPerformanceBaseT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisualNovelPerformanceBase(builder, _o.Type, _o.StartTime, _o.NullMask);
	}
}
