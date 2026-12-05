using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFadeBackgroundFadeInEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TFadeBackgroundFadeInEffect FadeInEffectType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TFadeBackgroundFadeInEffect.NONE;
			}
			return (TFadeBackgroundFadeInEffect)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFadeBackgroundFadeInEffect GetRootAsIFadeBackgroundFadeInEffect(ByteBuffer _bb)
	{
		return GetRootAsIFadeBackgroundFadeInEffect(_bb, default);
	}

	public static IFadeBackgroundFadeInEffect GetRootAsIFadeBackgroundFadeInEffect(ByteBuffer _bb, IFadeBackgroundFadeInEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFadeBackgroundFadeInEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? FadeInEffect<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFadeBackgroundFadeInEffectBlack FadeInEffectAsIFadeBackgroundFadeInEffectBlack()
	{
		return this.FadeInEffect<IFadeBackgroundFadeInEffectBlack>().Value;
	}

	public IFadeBackgroundFadeInEffectScreenEffect FadeInEffectAsIFadeBackgroundFadeInEffectScreenEffect()
	{
		return this.FadeInEffect<IFadeBackgroundFadeInEffectScreenEffect>().Value;
	}

	public static Offset<IFadeBackgroundFadeInEffect> CreateIFadeBackgroundFadeInEffect(FlatBufferBuilder builder, TFadeBackgroundFadeInEffect FadeInEffect_type = TFadeBackgroundFadeInEffect.NONE, int FadeInEffectOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddFadeInEffect(builder, FadeInEffectOffset);
		AddFadeInEffectType(builder, FadeInEffect_type);
		return EndIFadeBackgroundFadeInEffect(builder);
	}

	public static void StartIFadeBackgroundFadeInEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddFadeInEffectType(FlatBufferBuilder builder, TFadeBackgroundFadeInEffect fadeInEffectType)
	{
		builder.AddByte(0, (byte)fadeInEffectType, (byte)0);
	}

	public static void AddFadeInEffect(FlatBufferBuilder builder, int fadeInEffectOffset)
	{
		builder.AddOffset(1, fadeInEffectOffset, 0);
	}

	public static Offset<IFadeBackgroundFadeInEffect> EndIFadeBackgroundFadeInEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFadeBackgroundFadeInEffect>(builder.EndTable());
	}

	public IFadeBackgroundFadeInEffectT UnPack()
	{
		IFadeBackgroundFadeInEffectT fadeBackgroundFadeInEffectT = new IFadeBackgroundFadeInEffectT();
		UnPackTo(fadeBackgroundFadeInEffectT);
		return fadeBackgroundFadeInEffectT;
	}

	public void UnPackTo(IFadeBackgroundFadeInEffectT _o)
	{
		_o.FadeInEffect = new TFadeBackgroundFadeInEffectUnion();
		_o.FadeInEffect.Type = FadeInEffectType;
		switch (FadeInEffectType)
		{
		case TFadeBackgroundFadeInEffect.IFadeBackgroundFadeInEffectBlack:
			_o.FadeInEffect.Value = (this.FadeInEffect<IFadeBackgroundFadeInEffectBlack>().HasValue ? this.FadeInEffect<IFadeBackgroundFadeInEffectBlack>().Value.UnPack() : null);
			break;
		case TFadeBackgroundFadeInEffect.IFadeBackgroundFadeInEffectScreenEffect:
			_o.FadeInEffect.Value = (this.FadeInEffect<IFadeBackgroundFadeInEffectScreenEffect>().HasValue ? this.FadeInEffect<IFadeBackgroundFadeInEffectScreenEffect>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IFadeBackgroundFadeInEffect> Pack(FlatBufferBuilder builder, IFadeBackgroundFadeInEffectT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TFadeBackgroundFadeInEffect fadeInEffect_type = ((_o.FadeInEffect != null) ? _o.FadeInEffect.Type : TFadeBackgroundFadeInEffect.NONE);
		int fadeInEffectOffset = ((_o.FadeInEffect != null) ? TFadeBackgroundFadeInEffectUnion.Pack(builder, _o.FadeInEffect) : 0);
		return CreateIFadeBackgroundFadeInEffect(builder, fadeInEffect_type, fadeInEffectOffset);
	}
}
