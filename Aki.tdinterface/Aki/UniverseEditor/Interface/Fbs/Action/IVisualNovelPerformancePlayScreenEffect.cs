using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelPerformancePlayScreenEffect : IFlatbufferObject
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

	public TVisualNovelPlayScreenEffectConfig EffectConfigType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TVisualNovelPlayScreenEffectConfig.NONE;
			}
			return (TVisualNovelPlayScreenEffectConfig)__p.bb.Get(num + __p.bb_pos);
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

	public static IVisualNovelPerformancePlayScreenEffect GetRootAsIVisualNovelPerformancePlayScreenEffect(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelPerformancePlayScreenEffect(_bb, default);
	}

	public static IVisualNovelPerformancePlayScreenEffect GetRootAsIVisualNovelPerformancePlayScreenEffect(ByteBuffer _bb, IVisualNovelPerformancePlayScreenEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelPerformancePlayScreenEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EffectConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IVisualNovelPlayScreenEffectCustom EffectConfigAsIVisualNovelPlayScreenEffectCustom()
	{
		return this.EffectConfig<IVisualNovelPlayScreenEffectCustom>().Value;
	}

	public IVisualNovelPlayScreenEffectOneShot EffectConfigAsIVisualNovelPlayScreenEffectOneShot()
	{
		return this.EffectConfig<IVisualNovelPlayScreenEffectOneShot>().Value;
	}

	public IVisualNovelPlayScreenEffectPersistent EffectConfigAsIVisualNovelPlayScreenEffectPersistent()
	{
		return this.EffectConfig<IVisualNovelPlayScreenEffectPersistent>().Value;
	}

	public static Offset<IVisualNovelPerformancePlayScreenEffect> CreateIVisualNovelPerformancePlayScreenEffect(FlatBufferBuilder builder, EVisualNovelPerformanceType Type = EVisualNovelPerformanceType.Enter, float StartTime = 0f, TVisualNovelPlayScreenEffectConfig EffectConfig_type = TVisualNovelPlayScreenEffectConfig.NONE, int EffectConfigOffset = 0, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddEffectConfig(builder, EffectConfigOffset);
		AddStartTime(builder, StartTime);
		AddNullMask(builder, NullMask);
		AddEffectConfigType(builder, EffectConfig_type);
		AddType(builder, Type);
		return EndIVisualNovelPerformancePlayScreenEffect(builder);
	}

	public static void StartIVisualNovelPerformancePlayScreenEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelPerformanceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStartTime(FlatBufferBuilder builder, float startTime)
	{
		builder.AddFloat(1, startTime, 0.0);
	}

	public static void AddEffectConfigType(FlatBufferBuilder builder, TVisualNovelPlayScreenEffectConfig effectConfigType)
	{
		builder.AddByte(2, (byte)effectConfigType, (byte)0);
	}

	public static void AddEffectConfig(FlatBufferBuilder builder, int effectConfigOffset)
	{
		builder.AddOffset(3, effectConfigOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IVisualNovelPerformancePlayScreenEffect> EndIVisualNovelPerformancePlayScreenEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelPerformancePlayScreenEffect>(builder.EndTable());
	}

	public IVisualNovelPerformancePlayScreenEffectT UnPack()
	{
		IVisualNovelPerformancePlayScreenEffectT visualNovelPerformancePlayScreenEffectT = new IVisualNovelPerformancePlayScreenEffectT();
		UnPackTo(visualNovelPerformancePlayScreenEffectT);
		return visualNovelPerformancePlayScreenEffectT;
	}

	public void UnPackTo(IVisualNovelPerformancePlayScreenEffectT _o)
	{
		_o.Type = Type;
		_o.StartTime = StartTime;
		_o.EffectConfig = new TVisualNovelPlayScreenEffectConfigUnion();
		_o.EffectConfig.Type = EffectConfigType;
		switch (EffectConfigType)
		{
		case TVisualNovelPlayScreenEffectConfig.IVisualNovelPlayScreenEffectCustom:
			_o.EffectConfig.Value = (this.EffectConfig<IVisualNovelPlayScreenEffectCustom>().HasValue ? this.EffectConfig<IVisualNovelPlayScreenEffectCustom>().Value.UnPack() : null);
			break;
		case TVisualNovelPlayScreenEffectConfig.IVisualNovelPlayScreenEffectOneShot:
			_o.EffectConfig.Value = (this.EffectConfig<IVisualNovelPlayScreenEffectOneShot>().HasValue ? this.EffectConfig<IVisualNovelPlayScreenEffectOneShot>().Value.UnPack() : null);
			break;
		case TVisualNovelPlayScreenEffectConfig.IVisualNovelPlayScreenEffectPersistent:
			_o.EffectConfig.Value = (this.EffectConfig<IVisualNovelPlayScreenEffectPersistent>().HasValue ? this.EffectConfig<IVisualNovelPlayScreenEffectPersistent>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IVisualNovelPerformancePlayScreenEffect> Pack(FlatBufferBuilder builder, IVisualNovelPerformancePlayScreenEffectT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVisualNovelPlayScreenEffectConfig effectConfig_type = ((_o.EffectConfig != null) ? _o.EffectConfig.Type : TVisualNovelPlayScreenEffectConfig.NONE);
		int effectConfigOffset = ((_o.EffectConfig != null) ? TVisualNovelPlayScreenEffectConfigUnion.Pack(builder, _o.EffectConfig) : 0);
		return CreateIVisualNovelPerformancePlayScreenEffect(builder, _o.Type, _o.StartTime, effectConfig_type, effectConfigOffset, _o.NullMask);
	}
}
