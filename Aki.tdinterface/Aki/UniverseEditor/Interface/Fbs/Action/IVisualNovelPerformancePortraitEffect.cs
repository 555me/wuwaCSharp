using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelPerformancePortraitEffect : IFlatbufferObject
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

	public int WhoId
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

	public EVisualNovelPortraitEffectType EffectType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EVisualNovelPortraitEffectType.Jump;
			}
			return (EVisualNovelPortraitEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EVisualNovelAmplitude Amplitude
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EVisualNovelAmplitude.Small;
			}
			return (EVisualNovelAmplitude)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IVisualNovelPerformancePortraitEffect GetRootAsIVisualNovelPerformancePortraitEffect(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelPerformancePortraitEffect(_bb, default);
	}

	public static IVisualNovelPerformancePortraitEffect GetRootAsIVisualNovelPerformancePortraitEffect(ByteBuffer _bb, IVisualNovelPerformancePortraitEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelPerformancePortraitEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelPerformancePortraitEffect> CreateIVisualNovelPerformancePortraitEffect(FlatBufferBuilder builder, EVisualNovelPerformanceType Type = EVisualNovelPerformanceType.Enter, float StartTime = 0f, int WhoId = 0, EVisualNovelPortraitEffectType EffectType = EVisualNovelPortraitEffectType.Jump, EVisualNovelAmplitude Amplitude = EVisualNovelAmplitude.Small, byte NullMask = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddWhoId(builder, WhoId);
		AddStartTime(builder, StartTime);
		AddNullMask(builder, NullMask);
		AddAmplitude(builder, Amplitude);
		AddEffectType(builder, EffectType);
		AddType(builder, Type);
		return EndIVisualNovelPerformancePortraitEffect(builder);
	}

	public static void StartIVisualNovelPerformancePortraitEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelPerformanceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStartTime(FlatBufferBuilder builder, float startTime)
	{
		builder.AddFloat(1, startTime, 0.0);
	}

	public static void AddWhoId(FlatBufferBuilder builder, int whoId)
	{
		builder.AddInt(2, whoId, 0);
	}

	public static void AddEffectType(FlatBufferBuilder builder, EVisualNovelPortraitEffectType effectType)
	{
		builder.AddByte(3, (byte)effectType, (byte)0);
	}

	public static void AddAmplitude(FlatBufferBuilder builder, EVisualNovelAmplitude amplitude)
	{
		builder.AddByte(4, (byte)amplitude, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IVisualNovelPerformancePortraitEffect> EndIVisualNovelPerformancePortraitEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelPerformancePortraitEffect>(builder.EndTable());
	}

	public IVisualNovelPerformancePortraitEffectT UnPack()
	{
		IVisualNovelPerformancePortraitEffectT visualNovelPerformancePortraitEffectT = new IVisualNovelPerformancePortraitEffectT();
		UnPackTo(visualNovelPerformancePortraitEffectT);
		return visualNovelPerformancePortraitEffectT;
	}

	public void UnPackTo(IVisualNovelPerformancePortraitEffectT _o)
	{
		_o.Type = Type;
		_o.StartTime = StartTime;
		_o.WhoId = WhoId;
		_o.EffectType = EffectType;
		_o.Amplitude = Amplitude;
		_o.NullMask = NullMask;
	}

	public static Offset<IVisualNovelPerformancePortraitEffect> Pack(FlatBufferBuilder builder, IVisualNovelPerformancePortraitEffectT _o)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisualNovelPerformancePortraitEffect(builder, _o.Type, _o.StartTime, _o.WhoId, _o.EffectType, _o.Amplitude, _o.NullMask);
	}
}
