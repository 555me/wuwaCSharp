using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFlowTemplateBlurTransitionEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFlowTemplateTransitionEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFlowTemplateTransitionEffectType.Blur;
			}
			return (EFlowTemplateTransitionEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Aperture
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFlowTemplateBlurTransitionEffect GetRootAsIFlowTemplateBlurTransitionEffect(ByteBuffer _bb)
	{
		return GetRootAsIFlowTemplateBlurTransitionEffect(_bb, default);
	}

	public static IFlowTemplateBlurTransitionEffect GetRootAsIFlowTemplateBlurTransitionEffect(ByteBuffer _bb, IFlowTemplateBlurTransitionEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlowTemplateBlurTransitionEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFlowTemplateBlurTransitionEffect> CreateIFlowTemplateBlurTransitionEffect(FlatBufferBuilder builder, EFlowTemplateTransitionEffectType Type = EFlowTemplateTransitionEffectType.Blur, float Aperture = 0f, float FadeInTime = 0f, float FadeOutTime = 0f)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddFadeOutTime(builder, FadeOutTime);
		AddFadeInTime(builder, FadeInTime);
		AddAperture(builder, Aperture);
		AddType(builder, Type);
		return EndIFlowTemplateBlurTransitionEffect(builder);
	}

	public static void StartIFlowTemplateBlurTransitionEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EFlowTemplateTransitionEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAperture(FlatBufferBuilder builder, float aperture)
	{
		builder.AddFloat(1, aperture, 0.0);
	}

	public static void AddFadeInTime(FlatBufferBuilder builder, float fadeInTime)
	{
		builder.AddFloat(2, fadeInTime, 0.0);
	}

	public static void AddFadeOutTime(FlatBufferBuilder builder, float fadeOutTime)
	{
		builder.AddFloat(3, fadeOutTime, 0.0);
	}

	public static Offset<IFlowTemplateBlurTransitionEffect> EndIFlowTemplateBlurTransitionEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFlowTemplateBlurTransitionEffect>(builder.EndTable());
	}

	public IFlowTemplateBlurTransitionEffectT UnPack()
	{
		IFlowTemplateBlurTransitionEffectT flowTemplateBlurTransitionEffectT = new IFlowTemplateBlurTransitionEffectT();
		UnPackTo(flowTemplateBlurTransitionEffectT);
		return flowTemplateBlurTransitionEffectT;
	}

	public void UnPackTo(IFlowTemplateBlurTransitionEffectT _o)
	{
		_o.Type = Type;
		_o.Aperture = Aperture;
		_o.FadeInTime = FadeInTime;
		_o.FadeOutTime = FadeOutTime;
	}

	public static Offset<IFlowTemplateBlurTransitionEffect> Pack(FlatBufferBuilder builder, IFlowTemplateBlurTransitionEffectT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFlowTemplateBlurTransitionEffect(builder, _o.Type, _o.Aperture, _o.FadeInTime, _o.FadeOutTime);
	}
}
