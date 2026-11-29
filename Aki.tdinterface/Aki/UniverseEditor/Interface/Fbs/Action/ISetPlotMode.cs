using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetPlotMode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Mode
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsSwitchMainRole
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool UseFlowCamera
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool Interruptible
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

	public bool NoSkip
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

	public bool DisableAutoFadeOut
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool WaitForPlayerMotionEnd
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool NoUiEnterAnimation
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

	public IFadeInScreen? FastFadeIn
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(IFadeInScreen).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool KeepMainRolePose
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TPromptStyle PromptStyleType
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return TPromptStyle.NONE;
			}
			return (TPromptStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TSubtitleStyle SubtitleStyleType
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return TSubtitleStyle.NONE;
			}
			return (TSubtitleStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPhoneMessageConfig? PhoneMessageConfig
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return default(IPhoneMessageConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int SystemGameDialogConfigId
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public EMainCharacterSkin MainCharacterSkin
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return EMainCharacterSkin.Uniform;
			}
			return (EMainCharacterSkin)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPlotFilmModeConfig? FilmModeConfig
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return null;
			}
			return default(IPlotFilmModeConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EOverrideAudioLevel OverrideAudioLevel
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return EOverrideAudioLevel.LevelA;
			}
			return (EOverrideAudioLevel)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool Mp4Mode
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IEntityControlConfig? EntityControlConfig
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityControlConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVisualNovelConfig? VisualNovelConfig
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return null;
			}
			return default(IVisualNovelConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPlotModeUiStyleLevelD? UiStyle
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return null;
			}
			return default(IPlotModeUiStyleLevelD).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPlotAudioConfig? AudioConfig
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return null;
			}
			return default(IPlotAudioConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ushort NullMask
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetPlotMode GetRootAsISetPlotMode(ByteBuffer _bb)
	{
		return GetRootAsISetPlotMode(_bb, default);
	}

	public static ISetPlotMode GetRootAsISetPlotMode(ByteBuffer _bb, ISetPlotMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetPlotMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetModeBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetModeArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public TTable? PromptStyle<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPromptStyleBattle PromptStyleAsIPromptStyleBattle()
	{
		return this.PromptStyle<IPromptStyleBattle>().Value;
	}

	public IPromptStyleBattle2 PromptStyleAsIPromptStyleBattle2()
	{
		return this.PromptStyle<IPromptStyleBattle2>().Value;
	}

	public IPromptStyleDefault PromptStyleAsIPromptStyleDefault()
	{
		return this.PromptStyle<IPromptStyleDefault>().Value;
	}

	public IPromptStylePhoto PromptStyleAsIPromptStylePhoto()
	{
		return this.PromptStyle<IPromptStylePhoto>().Value;
	}

	public TTable? SubtitleStyle<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISubtitleStyleLevelA SubtitleStyleAsISubtitleStyleLevelA()
	{
		return this.SubtitleStyle<ISubtitleStyleLevelA>().Value;
	}

	public ISubtitleStyleNewLevelB SubtitleStyleAsISubtitleStyleNewLevelB()
	{
		return this.SubtitleStyle<ISubtitleStyleNewLevelB>().Value;
	}

	public static Offset<ISetPlotMode> CreateISetPlotMode(FlatBufferBuilder builder, StringOffset ModeOffset = default(StringOffset), bool IsSwitchMainRole = false, bool UseFlowCamera = false, bool Interruptible = false, bool NoSkip = false, bool DisableAutoFadeOut = false, bool WaitForPlayerMotionEnd = false, bool NoUiEnterAnimation = false, Offset<IFadeInScreen> FastFadeInOffset = default(Offset<IFadeInScreen>), bool KeepMainRolePose = false, TPromptStyle PromptStyle_type = TPromptStyle.NONE, int PromptStyleOffset = 0, TSubtitleStyle SubtitleStyle_type = TSubtitleStyle.NONE, int SubtitleStyleOffset = 0, Offset<IPhoneMessageConfig> PhoneMessageConfigOffset = default(Offset<IPhoneMessageConfig>), int SystemGameDialogConfigId = 0, EMainCharacterSkin MainCharacterSkin = EMainCharacterSkin.Uniform, Offset<IPlotFilmModeConfig> FilmModeConfigOffset = default(Offset<IPlotFilmModeConfig>), EOverrideAudioLevel OverrideAudioLevel = EOverrideAudioLevel.LevelA, bool Mp4Mode = false, Offset<IEntityControlConfig> EntityControlConfigOffset = default(Offset<IEntityControlConfig>), Offset<IVisualNovelConfig> VisualNovelConfigOffset = default(Offset<IVisualNovelConfig>), Offset<IPlotModeUiStyleLevelD> UiStyleOffset = default(Offset<IPlotModeUiStyleLevelD>), Offset<IPlotAudioConfig> AudioConfigOffset = default(Offset<IPlotAudioConfig>), ushort NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(25);
		AddAudioConfig(builder, AudioConfigOffset);
		AddUiStyle(builder, UiStyleOffset);
		AddVisualNovelConfig(builder, VisualNovelConfigOffset);
		AddEntityControlConfig(builder, EntityControlConfigOffset);
		AddFilmModeConfig(builder, FilmModeConfigOffset);
		AddSystemGameDialogConfigId(builder, SystemGameDialogConfigId);
		AddPhoneMessageConfig(builder, PhoneMessageConfigOffset);
		AddSubtitleStyle(builder, SubtitleStyleOffset);
		AddPromptStyle(builder, PromptStyleOffset);
		AddFastFadeIn(builder, FastFadeInOffset);
		AddMode(builder, ModeOffset);
		AddNullMask(builder, NullMask);
		AddMp4Mode(builder, Mp4Mode);
		AddOverrideAudioLevel(builder, OverrideAudioLevel);
		AddMainCharacterSkin(builder, MainCharacterSkin);
		AddSubtitleStyleType(builder, SubtitleStyle_type);
		AddPromptStyleType(builder, PromptStyle_type);
		AddKeepMainRolePose(builder, KeepMainRolePose);
		AddNoUiEnterAnimation(builder, NoUiEnterAnimation);
		AddWaitForPlayerMotionEnd(builder, WaitForPlayerMotionEnd);
		AddDisableAutoFadeOut(builder, DisableAutoFadeOut);
		AddNoSkip(builder, NoSkip);
		AddInterruptible(builder, Interruptible);
		AddUseFlowCamera(builder, UseFlowCamera);
		AddIsSwitchMainRole(builder, IsSwitchMainRole);
		return EndISetPlotMode(builder);
	}

	public static void StartISetPlotMode(FlatBufferBuilder builder)
	{
		builder.StartTable(25);
	}

	public static void AddMode(FlatBufferBuilder builder, StringOffset modeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, modeOffset.Value, 0);
	}

	public static void AddIsSwitchMainRole(FlatBufferBuilder builder, bool isSwitchMainRole)
	{
		builder.AddBool(1, isSwitchMainRole, false);
	}

	public static void AddUseFlowCamera(FlatBufferBuilder builder, bool useFlowCamera)
	{
		builder.AddBool(2, useFlowCamera, false);
	}

	public static void AddInterruptible(FlatBufferBuilder builder, bool interruptible)
	{
		builder.AddBool(3, interruptible, false);
	}

	public static void AddNoSkip(FlatBufferBuilder builder, bool noSkip)
	{
		builder.AddBool(4, noSkip, false);
	}

	public static void AddDisableAutoFadeOut(FlatBufferBuilder builder, bool disableAutoFadeOut)
	{
		builder.AddBool(5, disableAutoFadeOut, false);
	}

	public static void AddWaitForPlayerMotionEnd(FlatBufferBuilder builder, bool waitForPlayerMotionEnd)
	{
		builder.AddBool(6, waitForPlayerMotionEnd, false);
	}

	public static void AddNoUiEnterAnimation(FlatBufferBuilder builder, bool noUiEnterAnimation)
	{
		builder.AddBool(7, noUiEnterAnimation, false);
	}

	public static void AddFastFadeIn(FlatBufferBuilder builder, Offset<IFadeInScreen> fastFadeInOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, fastFadeInOffset.Value, 0);
	}

	public static void AddKeepMainRolePose(FlatBufferBuilder builder, bool keepMainRolePose)
	{
		builder.AddBool(9, keepMainRolePose, false);
	}

	public static void AddPromptStyleType(FlatBufferBuilder builder, TPromptStyle promptStyleType)
	{
		builder.AddByte(10, (byte)promptStyleType, (byte)0);
	}

	public static void AddPromptStyle(FlatBufferBuilder builder, int promptStyleOffset)
	{
		builder.AddOffset(11, promptStyleOffset, 0);
	}

	public static void AddSubtitleStyleType(FlatBufferBuilder builder, TSubtitleStyle subtitleStyleType)
	{
		builder.AddByte(12, (byte)subtitleStyleType, (byte)0);
	}

	public static void AddSubtitleStyle(FlatBufferBuilder builder, int subtitleStyleOffset)
	{
		builder.AddOffset(13, subtitleStyleOffset, 0);
	}

	public static void AddPhoneMessageConfig(FlatBufferBuilder builder, Offset<IPhoneMessageConfig> phoneMessageConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(14, phoneMessageConfigOffset.Value, 0);
	}

	public static void AddSystemGameDialogConfigId(FlatBufferBuilder builder, int systemGameDialogConfigId)
	{
		builder.AddInt(15, systemGameDialogConfigId, 0);
	}

	public static void AddMainCharacterSkin(FlatBufferBuilder builder, EMainCharacterSkin mainCharacterSkin)
	{
		builder.AddByte(16, (byte)mainCharacterSkin, (byte)0);
	}

	public static void AddFilmModeConfig(FlatBufferBuilder builder, Offset<IPlotFilmModeConfig> filmModeConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(17, filmModeConfigOffset.Value, 0);
	}

	public static void AddOverrideAudioLevel(FlatBufferBuilder builder, EOverrideAudioLevel overrideAudioLevel)
	{
		builder.AddByte(18, (byte)overrideAudioLevel, (byte)0);
	}

	public static void AddMp4Mode(FlatBufferBuilder builder, bool mp4Mode)
	{
		builder.AddBool(19, mp4Mode, false);
	}

	public static void AddEntityControlConfig(FlatBufferBuilder builder, Offset<IEntityControlConfig> entityControlConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(20, entityControlConfigOffset.Value, 0);
	}

	public static void AddVisualNovelConfig(FlatBufferBuilder builder, Offset<IVisualNovelConfig> visualNovelConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(21, visualNovelConfigOffset.Value, 0);
	}

	public static void AddUiStyle(FlatBufferBuilder builder, Offset<IPlotModeUiStyleLevelD> uiStyleOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(22, uiStyleOffset.Value, 0);
	}

	public static void AddAudioConfig(FlatBufferBuilder builder, Offset<IPlotAudioConfig> audioConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(23, audioConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, ushort nullMask)
	{
		builder.AddUshort(24, nullMask, (ushort)0);
	}

	public static Offset<ISetPlotMode> EndISetPlotMode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetPlotMode>(builder.EndTable());
	}

	public ISetPlotModeT UnPack()
	{
		ISetPlotModeT setPlotModeT = new ISetPlotModeT();
		UnPackTo(setPlotModeT);
		return setPlotModeT;
	}

	public void UnPackTo(ISetPlotModeT _o)
	{
		_o.Mode = Mode;
		_o.IsSwitchMainRole = IsSwitchMainRole;
		_o.UseFlowCamera = UseFlowCamera;
		_o.Interruptible = Interruptible;
		_o.NoSkip = NoSkip;
		_o.DisableAutoFadeOut = DisableAutoFadeOut;
		_o.WaitForPlayerMotionEnd = WaitForPlayerMotionEnd;
		_o.NoUiEnterAnimation = NoUiEnterAnimation;
		_o.FastFadeIn = (FastFadeIn.HasValue ? FastFadeIn.Value.UnPack() : null);
		_o.KeepMainRolePose = KeepMainRolePose;
		_o.PromptStyle = new TPromptStyleUnion();
		_o.PromptStyle.Type = PromptStyleType;
		switch (PromptStyleType)
		{
		case TPromptStyle.IPromptStyleBattle:
			_o.PromptStyle.Value = (this.PromptStyle<IPromptStyleBattle>().HasValue ? this.PromptStyle<IPromptStyleBattle>().Value.UnPack() : null);
			break;
		case TPromptStyle.IPromptStyleBattle2:
			_o.PromptStyle.Value = (this.PromptStyle<IPromptStyleBattle2>().HasValue ? this.PromptStyle<IPromptStyleBattle2>().Value.UnPack() : null);
			break;
		case TPromptStyle.IPromptStyleDefault:
			_o.PromptStyle.Value = (this.PromptStyle<IPromptStyleDefault>().HasValue ? this.PromptStyle<IPromptStyleDefault>().Value.UnPack() : null);
			break;
		case TPromptStyle.IPromptStylePhoto:
			_o.PromptStyle.Value = (this.PromptStyle<IPromptStylePhoto>().HasValue ? this.PromptStyle<IPromptStylePhoto>().Value.UnPack() : null);
			break;
		}
		_o.SubtitleStyle = new TSubtitleStyleUnion();
		_o.SubtitleStyle.Type = SubtitleStyleType;
		switch (SubtitleStyleType)
		{
		case TSubtitleStyle.ISubtitleStyleLevelA:
			_o.SubtitleStyle.Value = (this.SubtitleStyle<ISubtitleStyleLevelA>().HasValue ? this.SubtitleStyle<ISubtitleStyleLevelA>().Value.UnPack() : null);
			break;
		case TSubtitleStyle.ISubtitleStyleNewLevelB:
			_o.SubtitleStyle.Value = (this.SubtitleStyle<ISubtitleStyleNewLevelB>().HasValue ? this.SubtitleStyle<ISubtitleStyleNewLevelB>().Value.UnPack() : null);
			break;
		}
		_o.PhoneMessageConfig = (PhoneMessageConfig.HasValue ? PhoneMessageConfig.Value.UnPack() : null);
		_o.SystemGameDialogConfigId = SystemGameDialogConfigId;
		_o.MainCharacterSkin = MainCharacterSkin;
		_o.FilmModeConfig = (FilmModeConfig.HasValue ? FilmModeConfig.Value.UnPack() : null);
		_o.OverrideAudioLevel = OverrideAudioLevel;
		_o.Mp4Mode = Mp4Mode;
		_o.EntityControlConfig = (EntityControlConfig.HasValue ? EntityControlConfig.Value.UnPack() : null);
		_o.VisualNovelConfig = (VisualNovelConfig.HasValue ? VisualNovelConfig.Value.UnPack() : null);
		_o.UiStyle = (UiStyle.HasValue ? UiStyle.Value.UnPack() : null);
		_o.AudioConfig = (AudioConfig.HasValue ? AudioConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ISetPlotMode> Pack(FlatBufferBuilder builder, ISetPlotModeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset modeOffset = ((_o.Mode == null) ? default(StringOffset) : builder.CreateString(_o.Mode));
		Offset<IFadeInScreen> fastFadeInOffset = ((_o.FastFadeIn == null) ? default(Offset<IFadeInScreen>) : IFadeInScreen.Pack(builder, _o.FastFadeIn));
		TPromptStyle promptStyle_type = ((_o.PromptStyle != null) ? _o.PromptStyle.Type : TPromptStyle.NONE);
		int promptStyleOffset = ((_o.PromptStyle != null) ? TPromptStyleUnion.Pack(builder, _o.PromptStyle) : 0);
		TSubtitleStyle subtitleStyle_type = ((_o.SubtitleStyle != null) ? _o.SubtitleStyle.Type : TSubtitleStyle.NONE);
		int subtitleStyleOffset = ((_o.SubtitleStyle != null) ? TSubtitleStyleUnion.Pack(builder, _o.SubtitleStyle) : 0);
		Offset<IPhoneMessageConfig> phoneMessageConfigOffset = ((_o.PhoneMessageConfig == null) ? default(Offset<IPhoneMessageConfig>) : IPhoneMessageConfig.Pack(builder, _o.PhoneMessageConfig));
		Offset<IPlotFilmModeConfig> filmModeConfigOffset = ((_o.FilmModeConfig == null) ? default(Offset<IPlotFilmModeConfig>) : IPlotFilmModeConfig.Pack(builder, _o.FilmModeConfig));
		Offset<IEntityControlConfig> entityControlConfigOffset = ((_o.EntityControlConfig == null) ? default(Offset<IEntityControlConfig>) : IEntityControlConfig.Pack(builder, _o.EntityControlConfig));
		Offset<IVisualNovelConfig> visualNovelConfigOffset = ((_o.VisualNovelConfig == null) ? default(Offset<IVisualNovelConfig>) : IVisualNovelConfig.Pack(builder, _o.VisualNovelConfig));
		Offset<IPlotModeUiStyleLevelD> uiStyleOffset = ((_o.UiStyle == null) ? default(Offset<IPlotModeUiStyleLevelD>) : IPlotModeUiStyleLevelD.Pack(builder, _o.UiStyle));
		Offset<IPlotAudioConfig> audioConfigOffset = ((_o.AudioConfig == null) ? default(Offset<IPlotAudioConfig>) : IPlotAudioConfig.Pack(builder, _o.AudioConfig));
		return CreateISetPlotMode(builder, modeOffset, _o.IsSwitchMainRole, _o.UseFlowCamera, _o.Interruptible, _o.NoSkip, _o.DisableAutoFadeOut, _o.WaitForPlayerMotionEnd, _o.NoUiEnterAnimation, fastFadeInOffset, _o.KeepMainRolePose, promptStyle_type, promptStyleOffset, subtitleStyle_type, subtitleStyleOffset, phoneMessageConfigOffset, _o.SystemGameDialogConfigId, _o.MainCharacterSkin, filmModeConfigOffset, _o.OverrideAudioLevel, _o.Mp4Mode, entityControlConfigOffset, visualNovelConfigOffset, uiStyleOffset, audioConfigOffset, _o.NullMask);
	}
}
