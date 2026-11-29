using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFadeBackgroundFadeOutEffectBlack : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFadeBackgroundFadeOutEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFadeBackgroundFadeOutEffectType.Black;
			}
			return (EFadeBackgroundFadeOutEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EFadeInScreenShowType FadeColor
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EFadeInScreenShowType.White;
			}
			return (EFadeInScreenShowType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float FadeInTime
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float FadeOutTime
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IFadeBackgroundFadeOutEffectBlack GetRootAsIFadeBackgroundFadeOutEffectBlack(ByteBuffer _bb)
	{
		return GetRootAsIFadeBackgroundFadeOutEffectBlack(_bb, default);
	}

	public static IFadeBackgroundFadeOutEffectBlack GetRootAsIFadeBackgroundFadeOutEffectBlack(ByteBuffer _bb, IFadeBackgroundFadeOutEffectBlack obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFadeBackgroundFadeOutEffectBlack __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFadeBackgroundFadeOutEffectBlack> CreateIFadeBackgroundFadeOutEffectBlack(FlatBufferBuilder builder, EFadeBackgroundFadeOutEffectType Type = EFadeBackgroundFadeOutEffectType.Black, EFadeInScreenShowType FadeColor = EFadeInScreenShowType.White, float FadeInTime = 0f, float FadeOutTime = 0f, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddFadeOutTime(builder, FadeOutTime);
		AddFadeInTime(builder, FadeInTime);
		AddNullMask(builder, NullMask);
		AddFadeColor(builder, FadeColor);
		AddType(builder, Type);
		return EndIFadeBackgroundFadeOutEffectBlack(builder);
	}

	public static void StartIFadeBackgroundFadeOutEffectBlack(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EFadeBackgroundFadeOutEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddFadeColor(FlatBufferBuilder builder, EFadeInScreenShowType fadeColor)
	{
		builder.AddByte(1, (byte)fadeColor, (byte)0);
	}

	public static void AddFadeInTime(FlatBufferBuilder builder, float fadeInTime)
	{
		builder.AddFloat(2, fadeInTime, 0.0);
	}

	public static void AddFadeOutTime(FlatBufferBuilder builder, float fadeOutTime)
	{
		builder.AddFloat(3, fadeOutTime, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IFadeBackgroundFadeOutEffectBlack> EndIFadeBackgroundFadeOutEffectBlack(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFadeBackgroundFadeOutEffectBlack>(builder.EndTable());
	}

	public IFadeBackgroundFadeOutEffectBlackT UnPack()
	{
		IFadeBackgroundFadeOutEffectBlackT fadeBackgroundFadeOutEffectBlackT = new IFadeBackgroundFadeOutEffectBlackT();
		UnPackTo(fadeBackgroundFadeOutEffectBlackT);
		return fadeBackgroundFadeOutEffectBlackT;
	}

	public void UnPackTo(IFadeBackgroundFadeOutEffectBlackT _o)
	{
		_o.Type = Type;
		_o.FadeColor = FadeColor;
		_o.FadeInTime = FadeInTime;
		_o.FadeOutTime = FadeOutTime;
		_o.NullMask = NullMask;
	}

	public static Offset<IFadeBackgroundFadeOutEffectBlack> Pack(FlatBufferBuilder builder, IFadeBackgroundFadeOutEffectBlackT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFadeBackgroundFadeOutEffectBlack(builder, _o.Type, _o.FadeColor, _o.FadeInTime, _o.FadeOutTime, _o.NullMask);
	}
}
