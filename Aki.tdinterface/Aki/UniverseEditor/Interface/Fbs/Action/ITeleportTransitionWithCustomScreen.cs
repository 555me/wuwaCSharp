using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITeleportTransitionWithCustomScreen : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETeleportTransitionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETeleportTransitionType.PlayMp4;
			}
			return (ETeleportTransitionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TCustomScreen ScreenTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TCustomScreen.NONE;
			}
			return (TCustomScreen)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IFadeBackgroundFadeInEffect? FadeInEffect
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IFadeBackgroundFadeOutEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float KeepTime
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public ICustomShowUi? CustomShowUi
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(ICustomShowUi).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string StartAkEvent
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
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

	public static ITeleportTransitionWithCustomScreen GetRootAsITeleportTransitionWithCustomScreen(ByteBuffer _bb)
	{
		return GetRootAsITeleportTransitionWithCustomScreen(_bb, default);
	}

	public static ITeleportTransitionWithCustomScreen GetRootAsITeleportTransitionWithCustomScreen(ByteBuffer _bb, ITeleportTransitionWithCustomScreen obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportTransitionWithCustomScreen __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ScreenType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICustomScreenBackgroundImage ScreenTypeAsICustomScreenBackgroundImage()
	{
		return this.ScreenType<ICustomScreenBackgroundImage>().Value;
	}

	public ICustomScreenLoading ScreenTypeAsICustomScreenLoading()
	{
		return this.ScreenType<ICustomScreenLoading>().Value;
	}

	public ICustomScreenSpine ScreenTypeAsICustomScreenSpine()
	{
		return this.ScreenType<ICustomScreenSpine>().Value;
	}

	public Span<byte> GetStartAkEventBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetStartAkEventArray()
	{
		return __p.__vector_as_array<byte>(18);
	}

	public static Offset<ITeleportTransitionWithCustomScreen> CreateITeleportTransitionWithCustomScreen(FlatBufferBuilder builder, ETeleportTransitionType Type = ETeleportTransitionType.PlayMp4, TCustomScreen ScreenType_type = TCustomScreen.NONE, int ScreenTypeOffset = 0, Offset<IFadeBackgroundFadeInEffect> FadeInEffectOffset = default(Offset<IFadeBackgroundFadeInEffect>), Offset<IFadeBackgroundFadeOutEffect> FadeOutEffectOffset = default(Offset<IFadeBackgroundFadeOutEffect>), float KeepTime = 0f, Offset<ICustomShowUi> CustomShowUiOffset = default(Offset<ICustomShowUi>), StringOffset StartAkEventOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddStartAkEvent(builder, StartAkEventOffset);
		AddCustomShowUi(builder, CustomShowUiOffset);
		AddKeepTime(builder, KeepTime);
		AddFadeOutEffect(builder, FadeOutEffectOffset);
		AddFadeInEffect(builder, FadeInEffectOffset);
		AddScreenType(builder, ScreenTypeOffset);
		AddNullMask(builder, NullMask);
		AddScreenTypeType(builder, ScreenType_type);
		AddType(builder, Type);
		return EndITeleportTransitionWithCustomScreen(builder);
	}

	public static void StartITeleportTransitionWithCustomScreen(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddType(FlatBufferBuilder builder, ETeleportTransitionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddScreenTypeType(FlatBufferBuilder builder, TCustomScreen screenTypeType)
	{
		builder.AddByte(1, (byte)screenTypeType, (byte)0);
	}

	public static void AddScreenType(FlatBufferBuilder builder, int screenTypeOffset)
	{
		builder.AddOffset(2, screenTypeOffset, 0);
	}

	public static void AddFadeInEffect(FlatBufferBuilder builder, Offset<IFadeBackgroundFadeInEffect> fadeInEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, fadeInEffectOffset.Value, 0);
	}

	public static void AddFadeOutEffect(FlatBufferBuilder builder, Offset<IFadeBackgroundFadeOutEffect> fadeOutEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, fadeOutEffectOffset.Value, 0);
	}

	public static void AddKeepTime(FlatBufferBuilder builder, float keepTime)
	{
		builder.AddFloat(5, keepTime, 0.0);
	}

	public static void AddCustomShowUi(FlatBufferBuilder builder, Offset<ICustomShowUi> customShowUiOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, customShowUiOffset.Value, 0);
	}

	public static void AddStartAkEvent(FlatBufferBuilder builder, StringOffset startAkEventOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, startAkEventOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<ITeleportTransitionWithCustomScreen> EndITeleportTransitionWithCustomScreen(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleportTransitionWithCustomScreen>(builder.EndTable());
	}

	public ITeleportTransitionWithCustomScreenT UnPack()
	{
		ITeleportTransitionWithCustomScreenT teleportTransitionWithCustomScreenT = new ITeleportTransitionWithCustomScreenT();
		UnPackTo(teleportTransitionWithCustomScreenT);
		return teleportTransitionWithCustomScreenT;
	}

	public void UnPackTo(ITeleportTransitionWithCustomScreenT _o)
	{
		_o.Type = Type;
		_o.ScreenType = new TCustomScreenUnion();
		_o.ScreenType.Type = ScreenTypeType;
		switch (ScreenTypeType)
		{
		case TCustomScreen.ICustomScreenBackgroundImage:
			_o.ScreenType.Value = (this.ScreenType<ICustomScreenBackgroundImage>().HasValue ? this.ScreenType<ICustomScreenBackgroundImage>().Value.UnPack() : null);
			break;
		case TCustomScreen.ICustomScreenLoading:
			_o.ScreenType.Value = (this.ScreenType<ICustomScreenLoading>().HasValue ? this.ScreenType<ICustomScreenLoading>().Value.UnPack() : null);
			break;
		case TCustomScreen.ICustomScreenSpine:
			_o.ScreenType.Value = (this.ScreenType<ICustomScreenSpine>().HasValue ? this.ScreenType<ICustomScreenSpine>().Value.UnPack() : null);
			break;
		}
		_o.FadeInEffect = (FadeInEffect.HasValue ? FadeInEffect.Value.UnPack() : null);
		_o.FadeOutEffect = (FadeOutEffect.HasValue ? FadeOutEffect.Value.UnPack() : null);
		_o.KeepTime = KeepTime;
		_o.CustomShowUi = (CustomShowUi.HasValue ? CustomShowUi.Value.UnPack() : null);
		_o.StartAkEvent = StartAkEvent;
		_o.NullMask = NullMask;
	}

	public static Offset<ITeleportTransitionWithCustomScreen> Pack(FlatBufferBuilder builder, ITeleportTransitionWithCustomScreenT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TCustomScreen screenType_type = ((_o.ScreenType != null) ? _o.ScreenType.Type : TCustomScreen.NONE);
		int screenTypeOffset = ((_o.ScreenType != null) ? TCustomScreenUnion.Pack(builder, _o.ScreenType) : 0);
		Offset<IFadeBackgroundFadeInEffect> fadeInEffectOffset = ((_o.FadeInEffect == null) ? default(Offset<IFadeBackgroundFadeInEffect>) : IFadeBackgroundFadeInEffect.Pack(builder, _o.FadeInEffect));
		Offset<IFadeBackgroundFadeOutEffect> fadeOutEffectOffset = ((_o.FadeOutEffect == null) ? default(Offset<IFadeBackgroundFadeOutEffect>) : IFadeBackgroundFadeOutEffect.Pack(builder, _o.FadeOutEffect));
		Offset<ICustomShowUi> customShowUiOffset = ((_o.CustomShowUi == null) ? default(Offset<ICustomShowUi>) : ICustomShowUi.Pack(builder, _o.CustomShowUi));
		StringOffset startAkEventOffset = ((_o.StartAkEvent == null) ? default(StringOffset) : builder.CreateString(_o.StartAkEvent));
		return CreateITeleportTransitionWithCustomScreen(builder, _o.Type, screenType_type, screenTypeOffset, fadeInEffectOffset, fadeOutEffectOffset, _o.KeepTime, customShowUiOffset, startAkEventOffset, _o.NullMask);
	}
}
