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

	public IPlotRenderConfig? RenderConfig
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return null;
			}
			return default(IPlotRenderConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ushort NullMask
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetUshort(num + __p.bb_pos);
		}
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
}
