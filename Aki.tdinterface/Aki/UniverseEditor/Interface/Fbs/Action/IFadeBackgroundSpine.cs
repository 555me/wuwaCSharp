using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFadeBackgroundSpine : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFadeBackgroundType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFadeBackgroundType.Spine;
			}
			return (EFadeBackgroundType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SpineId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IFadeBackgroundFadeInEffect? FadeInEffect
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IFadeBackgroundFadeInEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IFadeBackgroundFadeOutEffect? FadeOutEffect
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IFadeBackgroundFadeOutEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFadeBackgroundSpine GetRootAsIFadeBackgroundSpine(ByteBuffer _bb)
	{
		return GetRootAsIFadeBackgroundSpine(_bb, default);
	}

	public static IFadeBackgroundSpine GetRootAsIFadeBackgroundSpine(ByteBuffer _bb, IFadeBackgroundSpine obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFadeBackgroundSpine __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFadeBackgroundSpine> CreateIFadeBackgroundSpine(FlatBufferBuilder builder, EFadeBackgroundType Type = EFadeBackgroundType.Spine, int SpineId = 0, Offset<IFadeBackgroundFadeInEffect> FadeInEffectOffset = default(Offset<IFadeBackgroundFadeInEffect>), Offset<IFadeBackgroundFadeOutEffect> FadeOutEffectOffset = default(Offset<IFadeBackgroundFadeOutEffect>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddFadeOutEffect(builder, FadeOutEffectOffset);
		AddFadeInEffect(builder, FadeInEffectOffset);
		AddSpineId(builder, SpineId);
		AddType(builder, Type);
		return EndIFadeBackgroundSpine(builder);
	}

	public static void StartIFadeBackgroundSpine(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EFadeBackgroundType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSpineId(FlatBufferBuilder builder, int spineId)
	{
		builder.AddInt(1, spineId, 0);
	}

	public static void AddFadeInEffect(FlatBufferBuilder builder, Offset<IFadeBackgroundFadeInEffect> fadeInEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, fadeInEffectOffset.Value, 0);
	}

	public static void AddFadeOutEffect(FlatBufferBuilder builder, Offset<IFadeBackgroundFadeOutEffect> fadeOutEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, fadeOutEffectOffset.Value, 0);
	}

	public static Offset<IFadeBackgroundSpine> EndIFadeBackgroundSpine(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFadeBackgroundSpine>(builder.EndTable());
	}

	public IFadeBackgroundSpineT UnPack()
	{
		IFadeBackgroundSpineT fadeBackgroundSpineT = new IFadeBackgroundSpineT();
		UnPackTo(fadeBackgroundSpineT);
		return fadeBackgroundSpineT;
	}

	public void UnPackTo(IFadeBackgroundSpineT _o)
	{
		_o.Type = Type;
		_o.SpineId = SpineId;
		_o.FadeInEffect = (FadeInEffect.HasValue ? FadeInEffect.Value.UnPack() : null);
		_o.FadeOutEffect = (FadeOutEffect.HasValue ? FadeOutEffect.Value.UnPack() : null);
	}

	public static Offset<IFadeBackgroundSpine> Pack(FlatBufferBuilder builder, IFadeBackgroundSpineT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IFadeBackgroundFadeInEffect> fadeInEffectOffset = ((_o.FadeInEffect == null) ? default(Offset<IFadeBackgroundFadeInEffect>) : IFadeBackgroundFadeInEffect.Pack(builder, _o.FadeInEffect));
		Offset<IFadeBackgroundFadeOutEffect> fadeOutEffectOffset = ((_o.FadeOutEffect == null) ? default(Offset<IFadeBackgroundFadeOutEffect>) : IFadeBackgroundFadeOutEffect.Pack(builder, _o.FadeOutEffect));
		return CreateIFadeBackgroundSpine(builder, _o.Type, _o.SpineId, fadeInEffectOffset, fadeOutEffectOffset);
	}
}
