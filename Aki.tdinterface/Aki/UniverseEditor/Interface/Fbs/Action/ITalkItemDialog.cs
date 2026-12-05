using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkItemDialog : IFlatbufferObject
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

	public IPlayMontage? Montage
	{
		get
		{
			int num = __p.__offset(32);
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
			int num = __p.__offset(34);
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
			int num = __p.__offset(36);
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
			int num = __p.__offset(38);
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
			int num = __p.__offset(40);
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
			int num = __p.__offset(42);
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
			int num = __p.__offset(44);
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
			int num = __p.__offset(46);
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
			int num = __p.__offset(48);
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
			int num = __p.__offset(52);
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
			int num = __p.__offset(56);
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
			int num = __p.__offset(58);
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
			int num = __p.__offset(62);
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
			int num = __p.__offset(64);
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
			int num = __p.__offset(66);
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
			int num = __p.__offset(68);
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
			int num = __p.__offset(70);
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
			int num = __p.__offset(72);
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
			int num = __p.__offset(74);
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
			int num = __p.__offset(76);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public TTalkItemStyle StyleType
	{
		get
		{
			int num = __p.__offset(78);
			if (num == 0)
			{
				return TTalkItemStyle.NONE;
			}
			return (TTalkItemStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TShowTalkCameraMotion CameraMotionType
	{
		get
		{
			int num = __p.__offset(82);
			if (num == 0)
			{
				return TShowTalkCameraMotion.NONE;
			}
			return (TShowTalkCameraMotion)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ITalkItemAutoPlayConfig? AutoPlayConfig
	{
		get
		{
			int num = __p.__offset(86);
			if (num == 0)
			{
				return null;
			}
			return default(ITalkItemAutoPlayConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool NoMouthAnim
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

	public float OtherIsTypingDuration
	{
		get
		{
			int num = __p.__offset(90);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public uint NullMask
	{
		get
		{
			int num = __p.__offset(92);
			if (num == 0)
			{
				return 0u;
			}
			return __p.bb.GetUint(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITalkItemDialog GetRootAsITalkItemDialog(ByteBuffer _bb)
	{
		return GetRootAsITalkItemDialog(_bb, default);
	}

	public static ITalkItemDialog GetRootAsITalkItemDialog(ByteBuffer _bb, ITalkItemDialog obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkItemDialog __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPlotLineKeyBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetPlotLineKeyArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public Span<byte> GetTidTalkBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetTidTalkArray()
	{
		return __p.__vector_as_array<byte>(22);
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
		int num = __p.__offset(38);
		if (num == 0)
		{
			return null;
		}
		return default(ISetFlowTemplate).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IMontageData? ActorMontageArray(int j)
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return null;
		}
		return default(IMontageData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActorFaceExpression? ActorFaceExpressionArray(int j)
	{
		int num = __p.__offset(42);
		if (num == 0)
		{
			return null;
		}
		return default(IActorFaceExpression).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActorLookAt? ActorLookAtArray(int j)
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return null;
		}
		return default(IActorLookAt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActorTurnTo? ActorTurnToArray(int j)
	{
		int num = __p.__offset(46);
		if (num == 0)
		{
			return null;
		}
		return default(IActorTurnTo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? TalkAkEvent<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(50);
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
		int num = __p.__offset(54);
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
		int num = __p.__offset(60);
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
		int num = __p.__offset(68);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActorFxEmote? ActorFxEmoteArray(int j)
	{
		int num = __p.__offset(70);
		if (num == 0)
		{
			return null;
		}
		return default(IActorFxEmote).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTalkEffectAction TalkEffectArrayType(int j)
	{
		int num = __p.__offset(72);
		if (num == 0)
		{
			return TTalkEffectAction.NONE;
		}
		return (TTalkEffectAction)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TTalkEffectAction> GetTalkEffectArrayTypeBytes()
	{
		return __p.__vector_as_span<TTalkEffectAction>(72, 1);
	}

	public TTalkEffectAction[] GetTalkEffectArrayTypeArray()
	{
		int num = __p.__offset(72);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TTalkEffectAction[] array = new TTalkEffectAction[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TTalkEffectAction)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? TalkEffectArray<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(74);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public IActorVisibility? ActorVisibilityArray(int j)
	{
		int num = __p.__offset(76);
		if (num == 0)
		{
			return null;
		}
		return default(IActorVisibility).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? Style<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(80);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ITalkItemStyleInnerVoice StyleAsITalkItemStyleInnerVoice()
	{
		return this.Style<ITalkItemStyleInnerVoice>().Value;
	}

	public ITalkItemStylePhoneSendError StyleAsITalkItemStylePhoneSendError()
	{
		return this.Style<ITalkItemStylePhoneSendError>().Value;
	}

	public ITalkItemStyleSceneUiSubtitle StyleAsITalkItemStyleSceneUiSubtitle()
	{
		return this.Style<ITalkItemStyleSceneUiSubtitle>().Value;
	}

	public TTable? CameraMotion<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(84);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IShowTalkCameraMotionPreset CameraMotionAsIShowTalkCameraMotionPreset()
	{
		return this.CameraMotion<IShowTalkCameraMotionPreset>().Value;
	}

	public IShowTalkCameraMotionTween CameraMotionAsIShowTalkCameraMotionTween()
	{
		return this.CameraMotion<IShowTalkCameraMotionTween>().Value;
	}

	public static Offset<ITalkItemDialog> CreateITalkItemDialog(FlatBufferBuilder builder, ETalkItemType Type = ETalkItemType.Talk, int Id = 0, int PlotLineId = 0, StringOffset PlotLineKeyOffset = default(StringOffset), StringOffset NameOffset = default(StringOffset), bool _folded = false, EEditFlag _editFlag = EEditFlag.Add, int WhoId = 0, int TextId = 0, StringOffset TidTalkOffset = default(StringOffset), float WaitTime = 0f, Offset<ICaptionParam> CaptionParamsOffset = default(Offset<ICaptionParam>), VectorOffset ActionsOffset = default(VectorOffset), VectorOffset OptionsOffset = default(VectorOffset), Offset<IPlayMontage> MontageOffset = default(Offset<IPlayMontage>), Offset<ICameraData> CameraDataOffset = default(Offset<ICameraData>), Offset<ISetFlowTemplate> FlowTemplateOffset = default(Offset<ISetFlowTemplate>), VectorOffset FlowTemplateListOffset = default(VectorOffset), VectorOffset ActorMontageArrayOffset = default(VectorOffset), VectorOffset ActorFaceExpressionArrayOffset = default(VectorOffset), VectorOffset ActorLookAtArrayOffset = default(VectorOffset), VectorOffset ActorTurnToArrayOffset = default(VectorOffset), TPostAkEvent TalkAkEvent_type = TPostAkEvent.NONE, int TalkAkEventOffset = 0, TPostAkEvent TalkEndAkEvent_type = TPostAkEvent.NONE, int TalkEndAkEventOffset = 0, Offset<IUniversalTone> UniversalToneOffset = default(Offset<IUniversalTone>), TTalkBackground BackgroundConfig_type = TTalkBackground.NONE, int BackgroundConfigOffset = 0, bool PlayVoice = false, Offset<ITimeLimitOptionGroup> TimeLimitOptionGroupOffset = default(Offset<ITimeLimitOptionGroup>), Offset<IGamepadShakeInTalk> GamepadShakeOffset = default(Offset<IGamepadShakeInTalk>), VectorOffset IntroActionsOffset = default(VectorOffset), VectorOffset ActorFxEmoteArrayOffset = default(VectorOffset), VectorOffset TalkEffectArray_typeOffset = default(VectorOffset), VectorOffset TalkEffectArrayOffset = default(VectorOffset), VectorOffset ActorVisibilityArrayOffset = default(VectorOffset), TTalkItemStyle Style_type = TTalkItemStyle.NONE, int StyleOffset = 0, TShowTalkCameraMotion CameraMotion_type = TShowTalkCameraMotion.NONE, int CameraMotionOffset = 0, Offset<ITalkItemAutoPlayConfig> AutoPlayConfigOffset = default(Offset<ITalkItemAutoPlayConfig>), bool NoMouthAnim = false, float OtherIsTypingDuration = 0f, uint NullMask = 0u)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(45);
		AddNullMask(builder, NullMask);
		AddOtherIsTypingDuration(builder, OtherIsTypingDuration);
		AddAutoPlayConfig(builder, AutoPlayConfigOffset);
		AddCameraMotion(builder, CameraMotionOffset);
		AddStyle(builder, StyleOffset);
		AddActorVisibilityArray(builder, ActorVisibilityArrayOffset);
		AddTalkEffectArray(builder, TalkEffectArrayOffset);
		AddTalkEffectArrayType(builder, TalkEffectArray_typeOffset);
		AddActorFxEmoteArray(builder, ActorFxEmoteArrayOffset);
		AddIntroActions(builder, IntroActionsOffset);
		AddGamepadShake(builder, GamepadShakeOffset);
		AddTimeLimitOptionGroup(builder, TimeLimitOptionGroupOffset);
		AddBackgroundConfig(builder, BackgroundConfigOffset);
		AddUniversalTone(builder, UniversalToneOffset);
		AddTalkEndAkEvent(builder, TalkEndAkEventOffset);
		AddTalkAkEvent(builder, TalkAkEventOffset);
		AddActorTurnToArray(builder, ActorTurnToArrayOffset);
		AddActorLookAtArray(builder, ActorLookAtArrayOffset);
		AddActorFaceExpressionArray(builder, ActorFaceExpressionArrayOffset);
		AddActorMontageArray(builder, ActorMontageArrayOffset);
		AddFlowTemplateList(builder, FlowTemplateListOffset);
		AddFlowTemplate(builder, FlowTemplateOffset);
		AddCameraData(builder, CameraDataOffset);
		AddMontage(builder, MontageOffset);
		AddOptions(builder, OptionsOffset);
		AddActions(builder, ActionsOffset);
		AddCaptionParams(builder, CaptionParamsOffset);
		AddWaitTime(builder, WaitTime);
		AddTidTalk(builder, TidTalkOffset);
		AddTextId(builder, TextId);
		AddWhoId(builder, WhoId);
		AddName(builder, NameOffset);
		AddPlotLineKey(builder, PlotLineKeyOffset);
		AddPlotLineId(builder, PlotLineId);
		AddId(builder, Id);
		AddNoMouthAnim(builder, NoMouthAnim);
		AddCameraMotionType(builder, CameraMotion_type);
		AddStyleType(builder, Style_type);
		AddPlayVoice(builder, PlayVoice);
		AddBackgroundConfigType(builder, BackgroundConfig_type);
		AddTalkEndAkEventType(builder, TalkEndAkEvent_type);
		AddTalkAkEventType(builder, TalkAkEvent_type);
		Add_EditFlag(builder, _editFlag);
		Add_Folded(builder, _folded);
		AddType(builder, Type);
		return EndITalkItemDialog(builder);
	}

	public static void StartITalkItemDialog(FlatBufferBuilder builder)
	{
		builder.StartTable(45);
	}

	public static void AddType(FlatBufferBuilder builder, ETalkItemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(1, id, 0);
	}

	public static void AddPlotLineId(FlatBufferBuilder builder, int plotLineId)
	{
		builder.AddInt(2, plotLineId, 0);
	}

	public static void AddPlotLineKey(FlatBufferBuilder builder, StringOffset plotLineKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, plotLineKeyOffset.Value, 0);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, nameOffset.Value, 0);
	}

	public static void Add_Folded(FlatBufferBuilder builder, bool _Folded)
	{
		builder.AddBool(5, _Folded, false);
	}

	public static void Add_EditFlag(FlatBufferBuilder builder, EEditFlag _EditFlag)
	{
		builder.AddByte(6, (byte)_EditFlag, (byte)0);
	}

	public static void AddWhoId(FlatBufferBuilder builder, int whoId)
	{
		builder.AddInt(7, whoId, 0);
	}

	public static void AddTextId(FlatBufferBuilder builder, int textId)
	{
		builder.AddInt(8, textId, 0);
	}

	public static void AddTidTalk(FlatBufferBuilder builder, StringOffset tidTalkOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, tidTalkOffset.Value, 0);
	}

	public static void AddWaitTime(FlatBufferBuilder builder, float waitTime)
	{
		builder.AddFloat(10, waitTime, 0.0);
	}

	public static void AddCaptionParams(FlatBufferBuilder builder, Offset<ICaptionParam> captionParamsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(11, captionParamsOffset.Value, 0);
	}

	public static void AddActions(FlatBufferBuilder builder, VectorOffset actionsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(12, actionsOffset.Value, 0);
	}

	public static VectorOffset CreateActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddOptions(FlatBufferBuilder builder, VectorOffset optionsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(13, optionsOffset.Value, 0);
	}

	public static VectorOffset CreateOptionsVector(FlatBufferBuilder builder, Offset<ITalkOption>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionsVectorBlock(FlatBufferBuilder builder, Offset<ITalkOption>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ITalkOption>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ITalkOption>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ITalkOption>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ITalkOption>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOptionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddMontage(FlatBufferBuilder builder, Offset<IPlayMontage> montageOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(14, montageOffset.Value, 0);
	}

	public static void AddCameraData(FlatBufferBuilder builder, Offset<ICameraData> cameraDataOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(15, cameraDataOffset.Value, 0);
	}

	public static void AddFlowTemplate(FlatBufferBuilder builder, Offset<ISetFlowTemplate> flowTemplateOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(16, flowTemplateOffset.Value, 0);
	}

	public static void AddFlowTemplateList(FlatBufferBuilder builder, VectorOffset flowTemplateListOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(17, flowTemplateListOffset.Value, 0);
	}

	public static VectorOffset CreateFlowTemplateListVector(FlatBufferBuilder builder, Offset<ISetFlowTemplate>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFlowTemplateListVectorBlock(FlatBufferBuilder builder, Offset<ISetFlowTemplate>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ISetFlowTemplate>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFlowTemplateListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ISetFlowTemplate>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ISetFlowTemplate>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFlowTemplateListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ISetFlowTemplate>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFlowTemplateListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddActorMontageArray(FlatBufferBuilder builder, VectorOffset actorMontageArrayOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(18, actorMontageArrayOffset.Value, 0);
	}

	public static VectorOffset CreateActorMontageArrayVector(FlatBufferBuilder builder, Offset<IMontageData>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActorMontageArrayVectorBlock(FlatBufferBuilder builder, Offset<IMontageData>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IMontageData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorMontageArrayVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IMontageData>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IMontageData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorMontageArrayVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IMontageData>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActorMontageArrayVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddActorFaceExpressionArray(FlatBufferBuilder builder, VectorOffset actorFaceExpressionArrayOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(19, actorFaceExpressionArrayOffset.Value, 0);
	}

	public static VectorOffset CreateActorFaceExpressionArrayVector(FlatBufferBuilder builder, Offset<IActorFaceExpression>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActorFaceExpressionArrayVectorBlock(FlatBufferBuilder builder, Offset<IActorFaceExpression>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActorFaceExpression>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorFaceExpressionArrayVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActorFaceExpression>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActorFaceExpression>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorFaceExpressionArrayVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActorFaceExpression>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActorFaceExpressionArrayVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddActorLookAtArray(FlatBufferBuilder builder, VectorOffset actorLookAtArrayOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(20, actorLookAtArrayOffset.Value, 0);
	}

	public static VectorOffset CreateActorLookAtArrayVector(FlatBufferBuilder builder, Offset<IActorLookAt>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActorLookAtArrayVectorBlock(FlatBufferBuilder builder, Offset<IActorLookAt>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActorLookAt>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorLookAtArrayVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActorLookAt>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActorLookAt>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorLookAtArrayVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActorLookAt>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActorLookAtArrayVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddActorTurnToArray(FlatBufferBuilder builder, VectorOffset actorTurnToArrayOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(21, actorTurnToArrayOffset.Value, 0);
	}

	public static VectorOffset CreateActorTurnToArrayVector(FlatBufferBuilder builder, Offset<IActorTurnTo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActorTurnToArrayVectorBlock(FlatBufferBuilder builder, Offset<IActorTurnTo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActorTurnTo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorTurnToArrayVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActorTurnTo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActorTurnTo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorTurnToArrayVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActorTurnTo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActorTurnToArrayVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTalkAkEventType(FlatBufferBuilder builder, TPostAkEvent talkAkEventType)
	{
		builder.AddByte(22, (byte)talkAkEventType, (byte)0);
	}

	public static void AddTalkAkEvent(FlatBufferBuilder builder, int talkAkEventOffset)
	{
		builder.AddOffset(23, talkAkEventOffset, 0);
	}

	public static void AddTalkEndAkEventType(FlatBufferBuilder builder, TPostAkEvent talkEndAkEventType)
	{
		builder.AddByte(24, (byte)talkEndAkEventType, (byte)0);
	}

	public static void AddTalkEndAkEvent(FlatBufferBuilder builder, int talkEndAkEventOffset)
	{
		builder.AddOffset(25, talkEndAkEventOffset, 0);
	}

	public static void AddUniversalTone(FlatBufferBuilder builder, Offset<IUniversalTone> universalToneOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(26, universalToneOffset.Value, 0);
	}

	public static void AddBackgroundConfigType(FlatBufferBuilder builder, TTalkBackground backgroundConfigType)
	{
		builder.AddByte(27, (byte)backgroundConfigType, (byte)0);
	}

	public static void AddBackgroundConfig(FlatBufferBuilder builder, int backgroundConfigOffset)
	{
		builder.AddOffset(28, backgroundConfigOffset, 0);
	}

	public static void AddPlayVoice(FlatBufferBuilder builder, bool playVoice)
	{
		builder.AddBool(29, playVoice, false);
	}

	public static void AddTimeLimitOptionGroup(FlatBufferBuilder builder, Offset<ITimeLimitOptionGroup> timeLimitOptionGroupOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(30, timeLimitOptionGroupOffset.Value, 0);
	}

	public static void AddGamepadShake(FlatBufferBuilder builder, Offset<IGamepadShakeInTalk> gamepadShakeOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(31, gamepadShakeOffset.Value, 0);
	}

	public static void AddIntroActions(FlatBufferBuilder builder, VectorOffset introActionsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(32, introActionsOffset.Value, 0);
	}

	public static VectorOffset CreateIntroActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateIntroActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateIntroActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateIntroActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartIntroActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddActorFxEmoteArray(FlatBufferBuilder builder, VectorOffset actorFxEmoteArrayOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(33, actorFxEmoteArrayOffset.Value, 0);
	}

	public static VectorOffset CreateActorFxEmoteArrayVector(FlatBufferBuilder builder, Offset<IActorFxEmote>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActorFxEmoteArrayVectorBlock(FlatBufferBuilder builder, Offset<IActorFxEmote>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActorFxEmote>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorFxEmoteArrayVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActorFxEmote>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActorFxEmote>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorFxEmoteArrayVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActorFxEmote>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActorFxEmoteArrayVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTalkEffectArrayType(FlatBufferBuilder builder, VectorOffset talkEffectArrayTypeOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(34, talkEffectArrayTypeOffset.Value, 0);
	}

	public static VectorOffset CreateTalkEffectArrayTypeVector(FlatBufferBuilder builder, TTalkEffectAction[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTalkEffectArrayTypeVectorBlock(FlatBufferBuilder builder, TTalkEffectAction[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TTalkEffectAction>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTalkEffectArrayTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TTalkEffectAction> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TTalkEffectAction>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTalkEffectArrayTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TTalkEffectAction>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTalkEffectArrayTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddTalkEffectArray(FlatBufferBuilder builder, VectorOffset talkEffectArrayOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(35, talkEffectArrayOffset.Value, 0);
	}

	public static VectorOffset CreateTalkEffectArrayVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTalkEffectArrayVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTalkEffectArrayVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTalkEffectArrayVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTalkEffectArrayVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddActorVisibilityArray(FlatBufferBuilder builder, VectorOffset actorVisibilityArrayOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(36, actorVisibilityArrayOffset.Value, 0);
	}

	public static VectorOffset CreateActorVisibilityArrayVector(FlatBufferBuilder builder, Offset<IActorVisibility>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActorVisibilityArrayVectorBlock(FlatBufferBuilder builder, Offset<IActorVisibility>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActorVisibility>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorVisibilityArrayVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActorVisibility>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActorVisibility>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorVisibilityArrayVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActorVisibility>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActorVisibilityArrayVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddStyleType(FlatBufferBuilder builder, TTalkItemStyle styleType)
	{
		builder.AddByte(37, (byte)styleType, (byte)0);
	}

	public static void AddStyle(FlatBufferBuilder builder, int styleOffset)
	{
		builder.AddOffset(38, styleOffset, 0);
	}

	public static void AddCameraMotionType(FlatBufferBuilder builder, TShowTalkCameraMotion cameraMotionType)
	{
		builder.AddByte(39, (byte)cameraMotionType, (byte)0);
	}

	public static void AddCameraMotion(FlatBufferBuilder builder, int cameraMotionOffset)
	{
		builder.AddOffset(40, cameraMotionOffset, 0);
	}

	public static void AddAutoPlayConfig(FlatBufferBuilder builder, Offset<ITalkItemAutoPlayConfig> autoPlayConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(41, autoPlayConfigOffset.Value, 0);
	}

	public static void AddNoMouthAnim(FlatBufferBuilder builder, bool noMouthAnim)
	{
		builder.AddBool(42, noMouthAnim, false);
	}

	public static void AddOtherIsTypingDuration(FlatBufferBuilder builder, float otherIsTypingDuration)
	{
		builder.AddFloat(43, otherIsTypingDuration, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, uint nullMask)
	{
		builder.AddUint(44, nullMask, 0u);
	}

	public static Offset<ITalkItemDialog> EndITalkItemDialog(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkItemDialog>(builder.EndTable());
	}

	public ITalkItemDialogT UnPack()
	{
		ITalkItemDialogT talkItemDialogT = new ITalkItemDialogT();
		UnPackTo(talkItemDialogT);
		return talkItemDialogT;
	}

	public void UnPackTo(ITalkItemDialogT _o)
	{
		_o.Type = Type;
		_o.Id = Id;
		_o.PlotLineId = PlotLineId;
		_o.PlotLineKey = PlotLineKey;
		_o.Name = Name;
		_o._Folded = _Folded;
		_o._EditFlag = _EditFlag;
		_o.WhoId = WhoId;
		_o.TextId = TextId;
		_o.TidTalk = TidTalk;
		_o.WaitTime = WaitTime;
		_o.CaptionParams = (CaptionParams.HasValue ? CaptionParams.Value.UnPack() : null);
		_o.Actions = new List<IActionInfoT>();
		for (int i = 0; i < ActionsLength; i++)
		{
			_o.Actions.Add(Actions(i).HasValue ? Actions(i).Value.UnPack() : null);
		}
		_o.Options = new List<ITalkOptionT>();
		for (int j = 0; j < OptionsLength; j++)
		{
			_o.Options.Add(Options(j).HasValue ? Options(j).Value.UnPack() : null);
		}
		_o.Montage = (Montage.HasValue ? Montage.Value.UnPack() : null);
		_o.CameraData = (CameraData.HasValue ? CameraData.Value.UnPack() : null);
		_o.FlowTemplate = (FlowTemplate.HasValue ? FlowTemplate.Value.UnPack() : null);
		_o.FlowTemplateList = new List<ISetFlowTemplateT>();
		for (int k = 0; k < FlowTemplateListLength; k++)
		{
			_o.FlowTemplateList.Add(FlowTemplateList(k).HasValue ? FlowTemplateList(k).Value.UnPack() : null);
		}
		_o.ActorMontageArray = new List<IMontageDataT>();
		for (int l = 0; l < ActorMontageArrayLength; l++)
		{
			_o.ActorMontageArray.Add(ActorMontageArray(l).HasValue ? ActorMontageArray(l).Value.UnPack() : null);
		}
		_o.ActorFaceExpressionArray = new List<IActorFaceExpressionT>();
		for (int m = 0; m < ActorFaceExpressionArrayLength; m++)
		{
			_o.ActorFaceExpressionArray.Add(ActorFaceExpressionArray(m).HasValue ? ActorFaceExpressionArray(m).Value.UnPack() : null);
		}
		_o.ActorLookAtArray = new List<IActorLookAtT>();
		for (int n = 0; n < ActorLookAtArrayLength; n++)
		{
			_o.ActorLookAtArray.Add(ActorLookAtArray(n).HasValue ? ActorLookAtArray(n).Value.UnPack() : null);
		}
		_o.ActorTurnToArray = new List<IActorTurnToT>();
		for (int num = 0; num < ActorTurnToArrayLength; num++)
		{
			_o.ActorTurnToArray.Add(ActorTurnToArray(num).HasValue ? ActorTurnToArray(num).Value.UnPack() : null);
		}
		_o.TalkAkEvent = new TPostAkEventUnion();
		_o.TalkAkEvent.Type = TalkAkEventType;
		switch (TalkAkEventType)
		{
		case TPostAkEvent.IPostAkEventGlobal:
			_o.TalkAkEvent.Value = (this.TalkAkEvent<IPostAkEventGlobal>().HasValue ? this.TalkAkEvent<IPostAkEventGlobal>().Value.UnPack() : null);
			break;
		case TPostAkEvent.IPostAkEventMap:
			_o.TalkAkEvent.Value = (this.TalkAkEvent<IPostAkEventMap>().HasValue ? this.TalkAkEvent<IPostAkEventMap>().Value.UnPack() : null);
			break;
		case TPostAkEvent.IPostAkEventMusicSubtitle:
			_o.TalkAkEvent.Value = (this.TalkAkEvent<IPostAkEventMusicSubtitle>().HasValue ? this.TalkAkEvent<IPostAkEventMusicSubtitle>().Value.UnPack() : null);
			break;
		case TPostAkEvent.IPostAkEventTargeted:
			_o.TalkAkEvent.Value = (this.TalkAkEvent<IPostAkEventTargeted>().HasValue ? this.TalkAkEvent<IPostAkEventTargeted>().Value.UnPack() : null);
			break;
		}
		_o.TalkEndAkEvent = new TPostAkEventUnion();
		_o.TalkEndAkEvent.Type = TalkEndAkEventType;
		switch (TalkEndAkEventType)
		{
		case TPostAkEvent.IPostAkEventGlobal:
			_o.TalkEndAkEvent.Value = (this.TalkEndAkEvent<IPostAkEventGlobal>().HasValue ? this.TalkEndAkEvent<IPostAkEventGlobal>().Value.UnPack() : null);
			break;
		case TPostAkEvent.IPostAkEventMap:
			_o.TalkEndAkEvent.Value = (this.TalkEndAkEvent<IPostAkEventMap>().HasValue ? this.TalkEndAkEvent<IPostAkEventMap>().Value.UnPack() : null);
			break;
		case TPostAkEvent.IPostAkEventMusicSubtitle:
			_o.TalkEndAkEvent.Value = (this.TalkEndAkEvent<IPostAkEventMusicSubtitle>().HasValue ? this.TalkEndAkEvent<IPostAkEventMusicSubtitle>().Value.UnPack() : null);
			break;
		case TPostAkEvent.IPostAkEventTargeted:
			_o.TalkEndAkEvent.Value = (this.TalkEndAkEvent<IPostAkEventTargeted>().HasValue ? this.TalkEndAkEvent<IPostAkEventTargeted>().Value.UnPack() : null);
			break;
		}
		_o.UniversalTone = (UniversalTone.HasValue ? UniversalTone.Value.UnPack() : null);
		_o.BackgroundConfig = new TTalkBackgroundUnion();
		_o.BackgroundConfig.Type = BackgroundConfigType;
		switch (BackgroundConfigType)
		{
		case TTalkBackground.ITalkBackgroundClean:
			_o.BackgroundConfig.Value = (this.BackgroundConfig<ITalkBackgroundClean>().HasValue ? this.BackgroundConfig<ITalkBackgroundClean>().Value.UnPack() : null);
			break;
		case TTalkBackground.ITalkBackgroundIcon:
			_o.BackgroundConfig.Value = (this.BackgroundConfig<ITalkBackgroundIcon>().HasValue ? this.BackgroundConfig<ITalkBackgroundIcon>().Value.UnPack() : null);
			break;
		case TTalkBackground.ITalkBackgroundImage:
			_o.BackgroundConfig.Value = (this.BackgroundConfig<ITalkBackgroundImage>().HasValue ? this.BackgroundConfig<ITalkBackgroundImage>().Value.UnPack() : null);
			break;
		case TTalkBackground.ITalkBackgroundImageByMcGender:
			_o.BackgroundConfig.Value = (this.BackgroundConfig<ITalkBackgroundImageByMcGender>().HasValue ? this.BackgroundConfig<ITalkBackgroundImageByMcGender>().Value.UnPack() : null);
			break;
		case TTalkBackground.ITalkBackgroundSpineImage:
			_o.BackgroundConfig.Value = (this.BackgroundConfig<ITalkBackgroundSpineImage>().HasValue ? this.BackgroundConfig<ITalkBackgroundSpineImage>().Value.UnPack() : null);
			break;
		}
		_o.PlayVoice = PlayVoice;
		_o.TimeLimitOptionGroup = (TimeLimitOptionGroup.HasValue ? TimeLimitOptionGroup.Value.UnPack() : null);
		_o.GamepadShake = (GamepadShake.HasValue ? GamepadShake.Value.UnPack() : null);
		_o.IntroActions = new List<IActionInfoT>();
		for (int num2 = 0; num2 < IntroActionsLength; num2++)
		{
			_o.IntroActions.Add(IntroActions(num2).HasValue ? IntroActions(num2).Value.UnPack() : null);
		}
		_o.ActorFxEmoteArray = new List<IActorFxEmoteT>();
		for (int num3 = 0; num3 < ActorFxEmoteArrayLength; num3++)
		{
			_o.ActorFxEmoteArray.Add(ActorFxEmoteArray(num3).HasValue ? ActorFxEmoteArray(num3).Value.UnPack() : null);
		}
		_o.TalkEffectArray = new List<TTalkEffectActionUnion>();
		for (int num4 = 0; num4 < TalkEffectArrayLength; num4++)
		{
			TTalkEffectActionUnion tTalkEffectActionUnion = new TTalkEffectActionUnion();
			tTalkEffectActionUnion.Type = TalkEffectArrayType(num4);
			switch (TalkEffectArrayType(num4))
			{
			case TTalkEffectAction.ITalkEffectPlay:
				tTalkEffectActionUnion.Value = (this.TalkEffectArray<ITalkEffectPlay>(num4).HasValue ? this.TalkEffectArray<ITalkEffectPlay>(num4).Value.UnPack() : null);
				break;
			case TTalkEffectAction.ITalkEffectStop:
				tTalkEffectActionUnion.Value = (this.TalkEffectArray<ITalkEffectStop>(num4).HasValue ? this.TalkEffectArray<ITalkEffectStop>(num4).Value.UnPack() : null);
				break;
			}
			_o.TalkEffectArray.Add(tTalkEffectActionUnion);
		}
		_o.ActorVisibilityArray = new List<IActorVisibilityT>();
		for (int num5 = 0; num5 < ActorVisibilityArrayLength; num5++)
		{
			_o.ActorVisibilityArray.Add(ActorVisibilityArray(num5).HasValue ? ActorVisibilityArray(num5).Value.UnPack() : null);
		}
		_o.Style = new TTalkItemStyleUnion();
		_o.Style.Type = StyleType;
		switch (StyleType)
		{
		case TTalkItemStyle.ITalkItemStyleInnerVoice:
			_o.Style.Value = (this.Style<ITalkItemStyleInnerVoice>().HasValue ? this.Style<ITalkItemStyleInnerVoice>().Value.UnPack() : null);
			break;
		case TTalkItemStyle.ITalkItemStylePhoneSendError:
			_o.Style.Value = (this.Style<ITalkItemStylePhoneSendError>().HasValue ? this.Style<ITalkItemStylePhoneSendError>().Value.UnPack() : null);
			break;
		case TTalkItemStyle.ITalkItemStyleSceneUiSubtitle:
			_o.Style.Value = (this.Style<ITalkItemStyleSceneUiSubtitle>().HasValue ? this.Style<ITalkItemStyleSceneUiSubtitle>().Value.UnPack() : null);
			break;
		}
		_o.CameraMotion = new TShowTalkCameraMotionUnion();
		_o.CameraMotion.Type = CameraMotionType;
		switch (CameraMotionType)
		{
		case TShowTalkCameraMotion.IShowTalkCameraMotionPreset:
			_o.CameraMotion.Value = (this.CameraMotion<IShowTalkCameraMotionPreset>().HasValue ? this.CameraMotion<IShowTalkCameraMotionPreset>().Value.UnPack() : null);
			break;
		case TShowTalkCameraMotion.IShowTalkCameraMotionTween:
			_o.CameraMotion.Value = (this.CameraMotion<IShowTalkCameraMotionTween>().HasValue ? this.CameraMotion<IShowTalkCameraMotionTween>().Value.UnPack() : null);
			break;
		}
		_o.AutoPlayConfig = (AutoPlayConfig.HasValue ? AutoPlayConfig.Value.UnPack() : null);
		_o.NoMouthAnim = NoMouthAnim;
		_o.OtherIsTypingDuration = OtherIsTypingDuration;
		_o.NullMask = NullMask;
	}

	public static Offset<ITalkItemDialog> Pack(FlatBufferBuilder builder, ITalkItemDialogT _o)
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
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_0578: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_060a: Unknown result type (might be due to invalid IL or missing references)
		//IL_060f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0625: Unknown result type (might be due to invalid IL or missing references)
		//IL_062a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0701: Unknown result type (might be due to invalid IL or missing references)
		//IL_070d: Unknown result type (might be due to invalid IL or missing references)
		//IL_070f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0711: Unknown result type (might be due to invalid IL or missing references)
		//IL_0713: Unknown result type (might be due to invalid IL or missing references)
		//IL_0715: Unknown result type (might be due to invalid IL or missing references)
		//IL_0717: Unknown result type (might be due to invalid IL or missing references)
		//IL_0719: Unknown result type (might be due to invalid IL or missing references)
		//IL_0723: Unknown result type (might be due to invalid IL or missing references)
		//IL_0737: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset plotLineKeyOffset = ((_o.PlotLineKey == null) ? default(StringOffset) : builder.CreateString(_o.PlotLineKey));
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		StringOffset tidTalkOffset = ((_o.TidTalk == null) ? default(StringOffset) : builder.CreateString(_o.TidTalk));
		Offset<ICaptionParam> captionParamsOffset = ((_o.CaptionParams == null) ? default(Offset<ICaptionParam>) : ICaptionParam.Pack(builder, _o.CaptionParams));
		VectorOffset actionsOffset = default;
		if (_o.Actions != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.Actions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.Actions[i]);
			}
			actionsOffset = CreateActionsVector(builder, array);
		}
		VectorOffset optionsOffset = default;
		if (_o.Options != null)
		{
			Offset<ITalkOption>[] array2 = new Offset<ITalkOption>[_o.Options.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = ITalkOption.Pack(builder, _o.Options[j]);
			}
			optionsOffset = CreateOptionsVector(builder, array2);
		}
		Offset<IPlayMontage> montageOffset = ((_o.Montage == null) ? default(Offset<IPlayMontage>) : IPlayMontage.Pack(builder, _o.Montage));
		Offset<ICameraData> cameraDataOffset = ((_o.CameraData == null) ? default(Offset<ICameraData>) : ICameraData.Pack(builder, _o.CameraData));
		Offset<ISetFlowTemplate> flowTemplateOffset = ((_o.FlowTemplate == null) ? default(Offset<ISetFlowTemplate>) : ISetFlowTemplate.Pack(builder, _o.FlowTemplate));
		VectorOffset flowTemplateListOffset = default;
		if (_o.FlowTemplateList != null)
		{
			Offset<ISetFlowTemplate>[] array3 = new Offset<ISetFlowTemplate>[_o.FlowTemplateList.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = ISetFlowTemplate.Pack(builder, _o.FlowTemplateList[k]);
			}
			flowTemplateListOffset = CreateFlowTemplateListVector(builder, array3);
		}
		VectorOffset actorMontageArrayOffset = default;
		if (_o.ActorMontageArray != null)
		{
			Offset<IMontageData>[] array4 = new Offset<IMontageData>[_o.ActorMontageArray.Count];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = IMontageData.Pack(builder, _o.ActorMontageArray[l]);
			}
			actorMontageArrayOffset = CreateActorMontageArrayVector(builder, array4);
		}
		VectorOffset actorFaceExpressionArrayOffset = default;
		if (_o.ActorFaceExpressionArray != null)
		{
			Offset<IActorFaceExpression>[] array5 = new Offset<IActorFaceExpression>[_o.ActorFaceExpressionArray.Count];
			for (int m = 0; m < array5.Length; m++)
			{
				array5[m] = IActorFaceExpression.Pack(builder, _o.ActorFaceExpressionArray[m]);
			}
			actorFaceExpressionArrayOffset = CreateActorFaceExpressionArrayVector(builder, array5);
		}
		VectorOffset actorLookAtArrayOffset = default;
		if (_o.ActorLookAtArray != null)
		{
			Offset<IActorLookAt>[] array6 = new Offset<IActorLookAt>[_o.ActorLookAtArray.Count];
			for (int n = 0; n < array6.Length; n++)
			{
				array6[n] = IActorLookAt.Pack(builder, _o.ActorLookAtArray[n]);
			}
			actorLookAtArrayOffset = CreateActorLookAtArrayVector(builder, array6);
		}
		VectorOffset actorTurnToArrayOffset = default;
		if (_o.ActorTurnToArray != null)
		{
			Offset<IActorTurnTo>[] array7 = new Offset<IActorTurnTo>[_o.ActorTurnToArray.Count];
			for (int num = 0; num < array7.Length; num++)
			{
				array7[num] = IActorTurnTo.Pack(builder, _o.ActorTurnToArray[num]);
			}
			actorTurnToArrayOffset = CreateActorTurnToArrayVector(builder, array7);
		}
		TPostAkEvent talkAkEvent_type = ((_o.TalkAkEvent != null) ? _o.TalkAkEvent.Type : TPostAkEvent.NONE);
		int talkAkEventOffset = ((_o.TalkAkEvent != null) ? TPostAkEventUnion.Pack(builder, _o.TalkAkEvent) : 0);
		TPostAkEvent talkEndAkEvent_type = ((_o.TalkEndAkEvent != null) ? _o.TalkEndAkEvent.Type : TPostAkEvent.NONE);
		int talkEndAkEventOffset = ((_o.TalkEndAkEvent != null) ? TPostAkEventUnion.Pack(builder, _o.TalkEndAkEvent) : 0);
		Offset<IUniversalTone> universalToneOffset = ((_o.UniversalTone == null) ? default(Offset<IUniversalTone>) : IUniversalTone.Pack(builder, _o.UniversalTone));
		TTalkBackground backgroundConfig_type = ((_o.BackgroundConfig != null) ? _o.BackgroundConfig.Type : TTalkBackground.NONE);
		int backgroundConfigOffset = ((_o.BackgroundConfig != null) ? TTalkBackgroundUnion.Pack(builder, _o.BackgroundConfig) : 0);
		Offset<ITimeLimitOptionGroup> timeLimitOptionGroupOffset = ((_o.TimeLimitOptionGroup == null) ? default(Offset<ITimeLimitOptionGroup>) : ITimeLimitOptionGroup.Pack(builder, _o.TimeLimitOptionGroup));
		Offset<IGamepadShakeInTalk> gamepadShakeOffset = ((_o.GamepadShake == null) ? default(Offset<IGamepadShakeInTalk>) : IGamepadShakeInTalk.Pack(builder, _o.GamepadShake));
		VectorOffset introActionsOffset = default;
		if (_o.IntroActions != null)
		{
			Offset<IActionInfo>[] array8 = new Offset<IActionInfo>[_o.IntroActions.Count];
			for (int num2 = 0; num2 < array8.Length; num2++)
			{
				array8[num2] = IActionInfo.Pack(builder, _o.IntroActions[num2]);
			}
			introActionsOffset = CreateIntroActionsVector(builder, array8);
		}
		VectorOffset actorFxEmoteArrayOffset = default;
		if (_o.ActorFxEmoteArray != null)
		{
			Offset<IActorFxEmote>[] array9 = new Offset<IActorFxEmote>[_o.ActorFxEmoteArray.Count];
			for (int num3 = 0; num3 < array9.Length; num3++)
			{
				array9[num3] = IActorFxEmote.Pack(builder, _o.ActorFxEmoteArray[num3]);
			}
			actorFxEmoteArrayOffset = CreateActorFxEmoteArrayVector(builder, array9);
		}
		VectorOffset talkEffectArray_typeOffset = default;
		if (_o.TalkEffectArray != null)
		{
			TTalkEffectAction[] array10 = new TTalkEffectAction[_o.TalkEffectArray.Count];
			for (int num4 = 0; num4 < array10.Length; num4++)
			{
				array10[num4] = _o.TalkEffectArray[num4].Type;
			}
			talkEffectArray_typeOffset = CreateTalkEffectArrayTypeVector(builder, array10);
		}
		VectorOffset talkEffectArrayOffset = default;
		if (_o.TalkEffectArray != null)
		{
			int[] array11 = new int[_o.TalkEffectArray.Count];
			for (int num5 = 0; num5 < array11.Length; num5++)
			{
				array11[num5] = TTalkEffectActionUnion.Pack(builder, _o.TalkEffectArray[num5]);
			}
			talkEffectArrayOffset = CreateTalkEffectArrayVector(builder, array11);
		}
		VectorOffset actorVisibilityArrayOffset = default;
		if (_o.ActorVisibilityArray != null)
		{
			Offset<IActorVisibility>[] array12 = new Offset<IActorVisibility>[_o.ActorVisibilityArray.Count];
			for (int num6 = 0; num6 < array12.Length; num6++)
			{
				array12[num6] = IActorVisibility.Pack(builder, _o.ActorVisibilityArray[num6]);
			}
			actorVisibilityArrayOffset = CreateActorVisibilityArrayVector(builder, array12);
		}
		TTalkItemStyle style_type = ((_o.Style != null) ? _o.Style.Type : TTalkItemStyle.NONE);
		int styleOffset = ((_o.Style != null) ? TTalkItemStyleUnion.Pack(builder, _o.Style) : 0);
		TShowTalkCameraMotion cameraMotion_type = ((_o.CameraMotion != null) ? _o.CameraMotion.Type : TShowTalkCameraMotion.NONE);
		int cameraMotionOffset = ((_o.CameraMotion != null) ? TShowTalkCameraMotionUnion.Pack(builder, _o.CameraMotion) : 0);
		Offset<ITalkItemAutoPlayConfig> autoPlayConfigOffset = ((_o.AutoPlayConfig == null) ? default(Offset<ITalkItemAutoPlayConfig>) : ITalkItemAutoPlayConfig.Pack(builder, _o.AutoPlayConfig));
		return CreateITalkItemDialog(builder, _o.Type, _o.Id, _o.PlotLineId, plotLineKeyOffset, nameOffset, _o._Folded, _o._EditFlag, _o.WhoId, _o.TextId, tidTalkOffset, _o.WaitTime, captionParamsOffset, actionsOffset, optionsOffset, montageOffset, cameraDataOffset, flowTemplateOffset, flowTemplateListOffset, actorMontageArrayOffset, actorFaceExpressionArrayOffset, actorLookAtArrayOffset, actorTurnToArrayOffset, talkAkEvent_type, talkAkEventOffset, talkEndAkEvent_type, talkEndAkEventOffset, universalToneOffset, backgroundConfig_type, backgroundConfigOffset, _o.PlayVoice, timeLimitOptionGroupOffset, gamepadShakeOffset, introActionsOffset, actorFxEmoteArrayOffset, talkEffectArray_typeOffset, talkEffectArrayOffset, actorVisibilityArrayOffset, style_type, styleOffset, cameraMotion_type, cameraMotionOffset, autoPlayConfigOffset, _o.NoMouthAnim, _o.OtherIsTypingDuration, _o.NullMask);
	}
}
