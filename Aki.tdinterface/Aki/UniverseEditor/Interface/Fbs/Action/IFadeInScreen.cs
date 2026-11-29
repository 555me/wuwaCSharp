using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFadeInScreen : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFadeUiOverride TypeOverride
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFadeUiOverride.ShowTalkDialog;
			}
			return (EFadeUiOverride)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IEaseData? Ease
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IEaseData).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EFadeInScreenShowType ScreenType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EFadeInScreenShowType.White;
			}
			return (EFadeInScreenShowType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool KeepFadeAfterTreeEnd
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool KeepFadeAfterTreeRollBack
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TFadeBackground FadeBackgroundType
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return TFadeBackground.NONE;
			}
			return (TFadeBackground)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool OnlyLowMemoryDeviceExecute
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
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

	public static IFadeInScreen GetRootAsIFadeInScreen(ByteBuffer _bb)
	{
		return GetRootAsIFadeInScreen(_bb, default);
	}

	public static IFadeInScreen GetRootAsIFadeInScreen(ByteBuffer _bb, IFadeInScreen obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFadeInScreen __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? FadeBackground<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFadeBackgroundImage FadeBackgroundAsIFadeBackgroundImage()
	{
		return this.FadeBackground<IFadeBackgroundImage>().Value;
	}

	public IFadeBackgroundSpine FadeBackgroundAsIFadeBackgroundSpine()
	{
		return this.FadeBackground<IFadeBackgroundSpine>().Value;
	}

	public IFadeBackgroundUiPrefab FadeBackgroundAsIFadeBackgroundUiPrefab()
	{
		return this.FadeBackground<IFadeBackgroundUiPrefab>().Value;
	}

	public static Offset<IFadeInScreen> CreateIFadeInScreen(FlatBufferBuilder builder, EFadeUiOverride TypeOverride = EFadeUiOverride.ShowTalkDialog, Offset<IEaseData> EaseOffset = default(Offset<IEaseData>), EFadeInScreenShowType ScreenType = EFadeInScreenShowType.White, bool KeepFadeAfterTreeEnd = false, bool KeepFadeAfterTreeRollBack = false, TFadeBackground FadeBackground_type = TFadeBackground.NONE, int FadeBackgroundOffset = 0, bool OnlyLowMemoryDeviceExecute = false, byte NullMask = 0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddFadeBackground(builder, FadeBackgroundOffset);
		AddEase(builder, EaseOffset);
		AddNullMask(builder, NullMask);
		AddOnlyLowMemoryDeviceExecute(builder, OnlyLowMemoryDeviceExecute);
		AddFadeBackgroundType(builder, FadeBackground_type);
		AddKeepFadeAfterTreeRollBack(builder, KeepFadeAfterTreeRollBack);
		AddKeepFadeAfterTreeEnd(builder, KeepFadeAfterTreeEnd);
		AddScreenType(builder, ScreenType);
		AddTypeOverride(builder, TypeOverride);
		return EndIFadeInScreen(builder);
	}

	public static void StartIFadeInScreen(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddTypeOverride(FlatBufferBuilder builder, EFadeUiOverride typeOverride)
	{
		builder.AddByte(0, (byte)typeOverride, (byte)0);
	}

	public static void AddEase(FlatBufferBuilder builder, Offset<IEaseData> easeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, easeOffset.Value, 0);
	}

	public static void AddScreenType(FlatBufferBuilder builder, EFadeInScreenShowType screenType)
	{
		builder.AddByte(2, (byte)screenType, (byte)0);
	}

	public static void AddKeepFadeAfterTreeEnd(FlatBufferBuilder builder, bool keepFadeAfterTreeEnd)
	{
		builder.AddBool(3, keepFadeAfterTreeEnd, false);
	}

	public static void AddKeepFadeAfterTreeRollBack(FlatBufferBuilder builder, bool keepFadeAfterTreeRollBack)
	{
		builder.AddBool(4, keepFadeAfterTreeRollBack, false);
	}

	public static void AddFadeBackgroundType(FlatBufferBuilder builder, TFadeBackground fadeBackgroundType)
	{
		builder.AddByte(5, (byte)fadeBackgroundType, (byte)0);
	}

	public static void AddFadeBackground(FlatBufferBuilder builder, int fadeBackgroundOffset)
	{
		builder.AddOffset(6, fadeBackgroundOffset, 0);
	}

	public static void AddOnlyLowMemoryDeviceExecute(FlatBufferBuilder builder, bool onlyLowMemoryDeviceExecute)
	{
		builder.AddBool(7, onlyLowMemoryDeviceExecute, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<IFadeInScreen> EndIFadeInScreen(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFadeInScreen>(builder.EndTable());
	}

	public IFadeInScreenT UnPack()
	{
		IFadeInScreenT fadeInScreenT = new IFadeInScreenT();
		UnPackTo(fadeInScreenT);
		return fadeInScreenT;
	}

	public void UnPackTo(IFadeInScreenT _o)
	{
		_o.TypeOverride = TypeOverride;
		_o.Ease = (Ease.HasValue ? Ease.Value.UnPack() : null);
		_o.ScreenType = ScreenType;
		_o.KeepFadeAfterTreeEnd = KeepFadeAfterTreeEnd;
		_o.KeepFadeAfterTreeRollBack = KeepFadeAfterTreeRollBack;
		_o.FadeBackground = new TFadeBackgroundUnion();
		_o.FadeBackground.Type = FadeBackgroundType;
		switch (FadeBackgroundType)
		{
		case TFadeBackground.IFadeBackgroundImage:
			_o.FadeBackground.Value = (this.FadeBackground<IFadeBackgroundImage>().HasValue ? this.FadeBackground<IFadeBackgroundImage>().Value.UnPack() : null);
			break;
		case TFadeBackground.IFadeBackgroundSpine:
			_o.FadeBackground.Value = (this.FadeBackground<IFadeBackgroundSpine>().HasValue ? this.FadeBackground<IFadeBackgroundSpine>().Value.UnPack() : null);
			break;
		case TFadeBackground.IFadeBackgroundUiPrefab:
			_o.FadeBackground.Value = (this.FadeBackground<IFadeBackgroundUiPrefab>().HasValue ? this.FadeBackground<IFadeBackgroundUiPrefab>().Value.UnPack() : null);
			break;
		}
		_o.OnlyLowMemoryDeviceExecute = OnlyLowMemoryDeviceExecute;
		_o.NullMask = NullMask;
	}

	public static Offset<IFadeInScreen> Pack(FlatBufferBuilder builder, IFadeInScreenT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IEaseData> easeOffset = ((_o.Ease == null) ? default(Offset<IEaseData>) : IEaseData.Pack(builder, _o.Ease));
		TFadeBackground fadeBackground_type = ((_o.FadeBackground != null) ? _o.FadeBackground.Type : TFadeBackground.NONE);
		int fadeBackgroundOffset = ((_o.FadeBackground != null) ? TFadeBackgroundUnion.Pack(builder, _o.FadeBackground) : 0);
		return CreateIFadeInScreen(builder, _o.TypeOverride, easeOffset, _o.ScreenType, _o.KeepFadeAfterTreeEnd, _o.KeepFadeAfterTreeRollBack, fadeBackground_type, fadeBackgroundOffset, _o.OnlyLowMemoryDeviceExecute, _o.NullMask);
	}
}
