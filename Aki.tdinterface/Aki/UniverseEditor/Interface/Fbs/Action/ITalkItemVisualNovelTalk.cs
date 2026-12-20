using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkItemVisualNovelTalk : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETalkItemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETalkItemType.Talk;
			}
			return (ETalkItemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Id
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

	public int PlotLineId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string PlotLineKey
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Name
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool _Folded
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

	public EEditFlag _EditFlag
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return EEditFlag.Add;
			}
			return (EEditFlag)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int WhoId
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TextId
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string TidTalk
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float WaitTime
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public ICaptionParam? CaptionParams
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return default(ICaptionParam).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ActionsLength
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int OptionsLength
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ITalkOptionHintText? OptionHintText
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return default(ITalkOptionHintText).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPlayMontage? Montage
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayMontage).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ICameraData? CameraData
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return default(ICameraData).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISetFlowTemplate? FlowTemplate
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return null;
			}
			return default(ISetFlowTemplate).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int FlowTemplateListLength
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ActorMontageArrayLength
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ActorFaceExpressionArrayLength
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ActorLookAtArrayLength
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ActorTurnToArrayLength
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public TPostAkEvent TalkAkEventType
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return TPostAkEvent.NONE;
			}
			return (TPostAkEvent)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TPostAkEvent TalkEndAkEventType
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return TPostAkEvent.NONE;
			}
			return (TPostAkEvent)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IUniversalTone? UniversalTone
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return null;
			}
			return default(IUniversalTone).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TTalkBackground BackgroundConfigType
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return TTalkBackground.NONE;
			}
			return (TTalkBackground)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool PlayVoice
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ITimeLimitOptionGroup? TimeLimitOptionGroup
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return null;
			}
			return default(ITimeLimitOptionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IGamepadShakeInTalk? GamepadShake
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return null;
			}
			return default(IGamepadShakeInTalk).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int IntroActionsLength
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ActorFxEmoteArrayLength
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int TalkEffectArrayTypeLength
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int TalkEffectArrayLength
	{
		get
		{
			int num = __p.__offset(76);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ActorVisibilityArrayLength
	{
		get
		{
			int num = __p.__offset(78);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public EVisualNovelOptionInteractionType OptionInteractionType
	{
		get
		{
			int num = __p.__offset(80);
			if (num == 0)
			{
				return EVisualNovelOptionInteractionType.HideAndAutoSelect;
			}
			return (EVisualNovelOptionInteractionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVisualNovelOptionGroupConfig OptionGroupType
	{
		get
		{
			int num = __p.__offset(82);
			if (num == 0)
			{
				return TVisualNovelOptionGroupConfig.NONE;
			}
			return (TVisualNovelOptionGroupConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float DialogDelay
	{
		get
		{
			int num = __p.__offset(86);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool ClickShowFull
	{
		get
		{
			int num = __p.__offset(88);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string Interjection
	{
		get
		{
			int num = __p.__offset(90);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IVisualNovelPortraitTransform? Transform
	{
		get
		{
			int num = __p.__offset(92);
			if (num == 0)
			{
				return null;
			}
			return default(IVisualNovelPortraitTransform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVisualNovelRoleConfig? RoleConfig
	{
		get
		{
			int num = __p.__offset(94);
			if (num == 0)
			{
				return null;
			}
			return default(IVisualNovelRoleConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TVisualNovelBackground VisualNovelBackgroundConfigType
	{
		get
		{
			int num = __p.__offset(96);
			if (num == 0)
			{
				return TVisualNovelBackground.NONE;
			}
			return (TVisualNovelBackground)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVisualNovelCg CgConfigType
	{
		get
		{
			int num = __p.__offset(100);
			if (num == 0)
			{
				return TVisualNovelCg.NONE;
			}
			return (TVisualNovelCg)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVisualNovelDisplayItem DisplayItemConfigType
	{
		get
		{
			int num = __p.__offset(104);
			if (num == 0)
			{
				return TVisualNovelDisplayItem.NONE;
			}
			return (TVisualNovelDisplayItem)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PlotKeyId
	{
		get
		{
			int num = __p.__offset(108);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int StartPerformancesTypeLength
	{
		get
		{
			int num = __p.__offset(110);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int StartPerformancesLength
	{
		get
		{
			int num = __p.__offset(112);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int EndPerformancesTypeLength
	{
		get
		{
			int num = __p.__offset(114);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int EndPerformancesLength
	{
		get
		{
			int num = __p.__offset(116);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public uint NullMask
	{
		get
		{
			int num = __p.__offset(118);
			if (num == 0)
			{
				return 0u;
			}
			return __p.bb.GetUint(num + __p.bb_pos);
		}
	}

	public static ITalkItemVisualNovelTalk GetRootAsITalkItemVisualNovelTalk(ByteBuffer _bb)
	{
		return GetRootAsITalkItemVisualNovelTalk(_bb, default);
	}

	public static ITalkItemVisualNovelTalk GetRootAsITalkItemVisualNovelTalk(ByteBuffer _bb, ITalkItemVisualNovelTalk obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkItemVisualNovelTalk __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IActionInfo? Actions(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public ITalkOption? Options(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return default(ITalkOption).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public ISetFlowTemplate? FlowTemplateList(int j)
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return null;
		}
		return default(ISetFlowTemplate).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IMontageData? ActorMontageArray(int j)
	{
		int num = __p.__offset(42);
		if (num == 0)
		{
			return null;
		}
		return default(IMontageData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActorFaceExpression? ActorFaceExpressionArray(int j)
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return null;
		}
		return default(IActorFaceExpression).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActorLookAt? ActorLookAtArray(int j)
	{
		int num = __p.__offset(46);
		if (num == 0)
		{
			return null;
		}
		return default(IActorLookAt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActorTurnTo? ActorTurnToArray(int j)
	{
		int num = __p.__offset(48);
		if (num == 0)
		{
			return null;
		}
		return default(IActorTurnTo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? TalkAkEvent<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(52);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPostAkEventGlobal TalkAkEventAsIPostAkEventGlobal()
	{
		return this.TalkAkEvent<IPostAkEventGlobal>().Value;
	}

	public IPostAkEventMap TalkAkEventAsIPostAkEventMap()
	{
		return this.TalkAkEvent<IPostAkEventMap>().Value;
	}

	public IPostAkEventMusicSubtitle TalkAkEventAsIPostAkEventMusicSubtitle()
	{
		return this.TalkAkEvent<IPostAkEventMusicSubtitle>().Value;
	}

	public IPostAkEventTargeted TalkAkEventAsIPostAkEventTargeted()
	{
		return this.TalkAkEvent<IPostAkEventTargeted>().Value;
	}

	public TTable? TalkEndAkEvent<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(56);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPostAkEventGlobal TalkEndAkEventAsIPostAkEventGlobal()
	{
		return this.TalkEndAkEvent<IPostAkEventGlobal>().Value;
	}

	public IPostAkEventMap TalkEndAkEventAsIPostAkEventMap()
	{
		return this.TalkEndAkEvent<IPostAkEventMap>().Value;
	}

	public IPostAkEventMusicSubtitle TalkEndAkEventAsIPostAkEventMusicSubtitle()
	{
		return this.TalkEndAkEvent<IPostAkEventMusicSubtitle>().Value;
	}

	public IPostAkEventTargeted TalkEndAkEventAsIPostAkEventTargeted()
	{
		return this.TalkEndAkEvent<IPostAkEventTargeted>().Value;
	}

	public TTable? BackgroundConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(62);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ITalkBackgroundClean BackgroundConfigAsITalkBackgroundClean()
	{
		return this.BackgroundConfig<ITalkBackgroundClean>().Value;
	}

	public ITalkBackgroundIcon BackgroundConfigAsITalkBackgroundIcon()
	{
		return this.BackgroundConfig<ITalkBackgroundIcon>().Value;
	}

	public ITalkBackgroundImage BackgroundConfigAsITalkBackgroundImage()
	{
		return this.BackgroundConfig<ITalkBackgroundImage>().Value;
	}

	public ITalkBackgroundImageByMcGender BackgroundConfigAsITalkBackgroundImageByMcGender()
	{
		return this.BackgroundConfig<ITalkBackgroundImageByMcGender>().Value;
	}

	public ITalkBackgroundSpineImage BackgroundConfigAsITalkBackgroundSpineImage()
	{
		return this.BackgroundConfig<ITalkBackgroundSpineImage>().Value;
	}

	public IActionInfo? IntroActions(int j)
	{
		int num = __p.__offset(70);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActorFxEmote? ActorFxEmoteArray(int j)
	{
		int num = __p.__offset(72);
		if (num == 0)
		{
			return null;
		}
		return default(IActorFxEmote).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTalkEffectAction TalkEffectArrayType(int j)
	{
		int num = __p.__offset(74);
		if (num == 0)
		{
			return TTalkEffectAction.NONE;
		}
		return (TTalkEffectAction)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? TalkEffectArray<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(76);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public IActorVisibility? ActorVisibilityArray(int j)
	{
		int num = __p.__offset(78);
		if (num == 0)
		{
			return null;
		}
		return default(IActorVisibility).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? OptionGroup<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(84);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IVisualNovelOptionGroupFullScreen OptionGroupAsIVisualNovelOptionGroupFullScreen()
	{
		return this.OptionGroup<IVisualNovelOptionGroupFullScreen>().Value;
	}

	public IVisualNovelOptionGroupNormal OptionGroupAsIVisualNovelOptionGroupNormal()
	{
		return this.OptionGroup<IVisualNovelOptionGroupNormal>().Value;
	}

	public TTable? VisualNovelBackgroundConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(98);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IVisualNovelBackgroundClean VisualNovelBackgroundConfigAsIVisualNovelBackgroundClean()
	{
		return this.VisualNovelBackgroundConfig<IVisualNovelBackgroundClean>().Value;
	}

	public IVisualNovelBackgroundLoad VisualNovelBackgroundConfigAsIVisualNovelBackgroundLoad()
	{
		return this.VisualNovelBackgroundConfig<IVisualNovelBackgroundLoad>().Value;
	}

	public TTable? CgConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(102);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IVisualNovelCgClean CgConfigAsIVisualNovelCgClean()
	{
		return this.CgConfig<IVisualNovelCgClean>().Value;
	}

	public IVisualNovelCgLoadImage CgConfigAsIVisualNovelCgLoadImage()
	{
		return this.CgConfig<IVisualNovelCgLoadImage>().Value;
	}

	public IVisualNovelCgLoadPrefab CgConfigAsIVisualNovelCgLoadPrefab()
	{
		return this.CgConfig<IVisualNovelCgLoadPrefab>().Value;
	}

	public TTable? DisplayItemConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(106);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IVisualNovelDisplayItemClose DisplayItemConfigAsIVisualNovelDisplayItemClose()
	{
		return this.DisplayItemConfig<IVisualNovelDisplayItemClose>().Value;
	}

	public IVisualNovelDisplayItemImage DisplayItemConfigAsIVisualNovelDisplayItemImage()
	{
		return this.DisplayItemConfig<IVisualNovelDisplayItemImage>().Value;
	}

	public IVisualNovelDisplayItemPrefab DisplayItemConfigAsIVisualNovelDisplayItemPrefab()
	{
		return this.DisplayItemConfig<IVisualNovelDisplayItemPrefab>().Value;
	}

	public TVisualNovelPerformance StartPerformancesType(int j)
	{
		int num = __p.__offset(110);
		if (num == 0)
		{
			return TVisualNovelPerformance.NONE;
		}
		return (TVisualNovelPerformance)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? StartPerformances<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(112);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public TVisualNovelPerformance EndPerformancesType(int j)
	{
		int num = __p.__offset(114);
		if (num == 0)
		{
			return TVisualNovelPerformance.NONE;
		}
		return (TVisualNovelPerformance)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? EndPerformances<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(116);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}
}
