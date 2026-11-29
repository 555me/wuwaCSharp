using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFadeBackgroundFadeOutEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TFadeBackgroundFadeOutEffect FadeOutEffectType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TFadeBackgroundFadeOutEffect.NONE;
			}
			return (TFadeBackgroundFadeOutEffect)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFadeBackgroundFadeOutEffect GetRootAsIFadeBackgroundFadeOutEffect(ByteBuffer _bb)
	{
		return GetRootAsIFadeBackgroundFadeOutEffect(_bb, default);
	}

	public static IFadeBackgroundFadeOutEffect GetRootAsIFadeBackgroundFadeOutEffect(ByteBuffer _bb, IFadeBackgroundFadeOutEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFadeBackgroundFadeOutEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? FadeOutEffect<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFadeBackgroundFadeOutEffectBlack FadeOutEffectAsIFadeBackgroundFadeOutEffectBlack()
	{
		return this.FadeOutEffect<IFadeBackgroundFadeOutEffectBlack>().Value;
	}

	public IFadeBackgroundFadeOutEffectScreenEffect FadeOutEffectAsIFadeBackgroundFadeOutEffectScreenEffect()
	{
		return this.FadeOutEffect<IFadeBackgroundFadeOutEffectScreenEffect>().Value;
	}

	public static Offset<IFadeBackgroundFadeOutEffect> CreateIFadeBackgroundFadeOutEffect(FlatBufferBuilder builder, TFadeBackgroundFadeOutEffect FadeOutEffect_type = TFadeBackgroundFadeOutEffect.NONE, int FadeOutEffectOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddFadeOutEffect(builder, FadeOutEffectOffset);
		AddFadeOutEffectType(builder, FadeOutEffect_type);
		return EndIFadeBackgroundFadeOutEffect(builder);
	}

	public static void StartIFadeBackgroundFadeOutEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddFadeOutEffectType(FlatBufferBuilder builder, TFadeBackgroundFadeOutEffect fadeOutEffectType)
	{
		builder.AddByte(0, (byte)fadeOutEffectType, (byte)0);
	}

	public static void AddFadeOutEffect(FlatBufferBuilder builder, int fadeOutEffectOffset)
	{
		builder.AddOffset(1, fadeOutEffectOffset, 0);
	}

	public static Offset<IFadeBackgroundFadeOutEffect> EndIFadeBackgroundFadeOutEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFadeBackgroundFadeOutEffect>(builder.EndTable());
	}

	public IFadeBackgroundFadeOutEffectT UnPack()
	{
		IFadeBackgroundFadeOutEffectT fadeBackgroundFadeOutEffectT = new IFadeBackgroundFadeOutEffectT();
		UnPackTo(fadeBackgroundFadeOutEffectT);
		return fadeBackgroundFadeOutEffectT;
	}

	public void UnPackTo(IFadeBackgroundFadeOutEffectT _o)
	{
		_o.FadeOutEffect = new TFadeBackgroundFadeOutEffectUnion();
		_o.FadeOutEffect.Type = FadeOutEffectType;
		switch (FadeOutEffectType)
		{
		case TFadeBackgroundFadeOutEffect.IFadeBackgroundFadeOutEffectBlack:
			_o.FadeOutEffect.Value = (this.FadeOutEffect<IFadeBackgroundFadeOutEffectBlack>().HasValue ? this.FadeOutEffect<IFadeBackgroundFadeOutEffectBlack>().Value.UnPack() : null);
			break;
		case TFadeBackgroundFadeOutEffect.IFadeBackgroundFadeOutEffectScreenEffect:
			_o.FadeOutEffect.Value = (this.FadeOutEffect<IFadeBackgroundFadeOutEffectScreenEffect>().HasValue ? this.FadeOutEffect<IFadeBackgroundFadeOutEffectScreenEffect>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IFadeBackgroundFadeOutEffect> Pack(FlatBufferBuilder builder, IFadeBackgroundFadeOutEffectT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TFadeBackgroundFadeOutEffect fadeOutEffect_type = ((_o.FadeOutEffect != null) ? _o.FadeOutEffect.Type : TFadeBackgroundFadeOutEffect.NONE);
		int fadeOutEffectOffset = ((_o.FadeOutEffect != null) ? TFadeBackgroundFadeOutEffectUnion.Pack(builder, _o.FadeOutEffect) : 0);
		return CreateIFadeBackgroundFadeOutEffect(builder, fadeOutEffect_type, fadeOutEffectOffset);
	}
}
