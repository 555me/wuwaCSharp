using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.HudUnit.HudUnit.Mecha;

public class MechaMainHudUnit : MechaHudUnitBase
{
	private enum EChildType
	{
		ArtTextPosX,
		ArtTextPosY,
		ArtTextPosZ,
		ArtTextTime,
		PnlDir,
		TexAltimeterScale,
		TexEnduranceBar,
		TexBarLeft,
		TexBarRight,
		TxtBarTitle,
		KeyNode1,
		KeyNode2,
		TopItem,
		BottomItem,
		PnlPilot,
		TexNum,
		TexRole,
		PnlStateSwitch,
		TexStateBg,
		TexStateIcon,
		TexStateText,
		AnchorA,
		AnchorB,
		AnchorC,
		PnlCommunicateContainer,
		PnlAltimeter,
		PnlFuel,
		PnlProgress,
		PnlCrosshair,
		AniExploreIn,
		AniExploreOut,
		AniAnnihilateIn,
		AniAnnihilateOut,
		AniExplore2Annihilate,
		AniAnnihilate2Explore,
		AniBorderIn,
		AniBorderOut,
		AniEngage,
		AniDisEngage,
		AniAvoidIn,
		AniAvoidOut,
		AniPilotIn,
		AniPilotOut,
		AniFlightIn,
		AniFlightOut,
		AniSprintIn,
		AniSprintOut,
		AniWarningIn,
		AniWarningOut,
		AniStatusIn,
		AniStatusOut,
		AniStatusSwitch,
		AniAltimeterIn,
		AniAltimeterOut,
		AniAltimeterSet,
		AniAltimeterUp,
		AniAltimeterDown,
		AniEnduranceIn,
		AniEnduranceOut,
		AniExhaustIn,
		AniExhaustOut,
		AniProgressIn,
		AniProgressOut,
		AniProgressDone,
		AniBoresightIn,
		AniBoresightOut,
		ScaleLeft,
		ScaleRight,
		AniStatusTrick,
		AniMuteOn,
		AniMuteOff,
		AniInfiniteIn,
		AniInfiniteOut,
		NiaLowHp,
		ExpInSub1,
		ExpInSub2,
		ExpInSub3,
		ExpOutSub1,
		ExpOutSub2,
		AnnInSub1,
		AnnInSub2,
		AnnInSub3,
		AnnOutSub1,
		AnnOutSub2,
		Exp2AnnSub1,
		Exp2AnnSub2,
		Exp2AnnSub3,
		Ann2ExpSub1,
		Ann2ExpSub2,
		Ann2ExpSub3,
		EngageSub1,
		EngageSub2,
		DisEngageSub1,
		DisEngageSub2,
		AvoidInSub1,
		ExpReset1,
		ExpReset2,
		AnnReset1,
		AnnReset2,
		PilotReset,
		StateReset
	}

	private enum EAnimSwitchGroupType
	{
		StartExplore,
		StartAnnihilate,
		SwitchMode,
		BorderInOut,
		EngageInOut,
		StatusBarInOut,
		FlightInOut,
		SprintInOut,
		WarningInOut,
		AltimeterInOut,
		AltimeterUpDown,
		ProgressInOut,
		EnduranceInOut,
		ExhaustInOut,
		BoresightInOut,
		AvoidInOut,
		PilotInOut,
		MuteInOut,
		InfiniteInOut
	}

	private enum EMechaMode
	{
		Explore,
		Annihilate
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitKeyItem_003Ed__126 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIItem parentItem;

		public MechaMainHudUnit _003C_003E4__this;

		public string actionName;

		private InputMultiKeyItem _003CkeyItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaMainHudUnit mechaMainHudUnit = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CkeyItem_003E5__2 = new InputMultiKeyItem();
					UniTask val = _003CkeyItem_003E5__2.CreateThenShowByResourceIdAsync("UiItem_HotKeyCombine", parentItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitKeyItem_003Ed__126>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				if (mechaMainHudUnit.IsDestroyOrDestroying)
				{
					_003CkeyItem_003E5__2.Destroy();
				}
				else
				{
					mechaMainHudUnit.KeyItemList.Add(_003CkeyItem_003E5__2);
					_003CkeyItem_003E5__2.RefreshByActionOrAxis(new InputActionOrAxisKeyItem
					{
						ActionOrAxisName = actionName
					});
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CkeyItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CkeyItem_003E5__2 = null;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__122 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaMainHudUnit _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected Obj, but got Unknown
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Expected Obj, but got Unknown
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaMainHudUnit mechaMainHudUnit = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a9;
				}
				if (!mechaMainHudUnit.WaitToDestroy)
				{
					mechaMainHudUnit.Promise = new CustomPromise();
					mechaMainHudUnit.CloseTimer = TimerSystem.Instance.Delay((TTimerAction)mechaMainHudUnit.OnCloseAnimTimerEnd, 500f, (Stat)null, (string)null, true, 1f);
					UniTask promise = mechaMainHudUnit.Promise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__122>(ref val, ref this);
						return;
					}
					goto IL_00a9;
				}
				goto end_IL_000e;
				IL_00a9:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__118 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaMainHudUnit _003C_003E4__this;

		private UUIItem _003CkeyNode2_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaMainHudUnit mechaMainHudUnit = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c4;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0131;
				}
				UUIItem item = mechaMainHudUnit.GetItem(10);
				_003CkeyNode2_003E5__2 = mechaMainHudUnit.GetItem(11);
				UniTask val2;
				if (item != null && _003CkeyNode2_003E5__2 != null)
				{
					if (!Info.Instance.IsInTouch() && !mechaMainHudUnit.IsInitKey)
					{
						mechaMainHudUnit.IsInitKey = true;
						val2 = mechaMainHudUnit.InitKeyItem(item, "机甲跳跃");
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__118>(ref val, ref this);
							return;
						}
						goto IL_00c4;
					}
					goto IL_0138;
				}
				goto end_IL_000e;
				IL_0138:
				float value = FormationAttributeController.Instance.GetValue(EFormationAttributeId.MechaFlyStrength);
				float max = FormationAttributeController.Instance.GetMax(EFormationAttributeId.MechaFlyStrength);
				mechaMainHudUnit.EnduranceMachine.Init(value / max, 150f);
				goto end_IL_000e;
				IL_00c4:
				val.GetResult();
				val2 = mechaMainHudUnit.InitKeyItem(_003CkeyNode2_003E5__2, "机甲下降");
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__118>(ref val, ref this);
					return;
				}
				goto IL_0131;
				IL_0131:
				val.GetResult();
				goto IL_0138;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CkeyNode2_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CkeyNode2_003E5__2 = null;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const float FOCUS_VELOCITY_MIN_SPEED_SQUARED = 1f;

	private const int CLOSE_ANIM_TIME = 500;

	private const int ENDURANCE_FULL_HIDE_DELAY = 1000;

	private const int ENDURANCE_FIGHT_SHOW_DURATION = 2000;

	private const int ENDURANCE_BACKGROUND_SHOW_DURATION = 2000;

	private const float LONG_PRESS_PROGRESS_ALPHA_NORMAL = 1f;

	private const float LONG_PRESS_PROGRESS_ALPHA_SUBTITLE = 0.3f;

	private const float LONG_PRESS_PROGRESS_ALPHA_TRANSITION_TIME = 0.2f;

	private const string LONG_PRESS_PROGRESS_SHOW_DELAY_CONFIG_KEY = "MechaLongPressProgressShowDelay";

	private const double ALTIMETER_UPDOWN_ENTER_THRESHOLD = 100.0;

	private const double ALTIMETER_UPDOWN_EXIT_THRESHOLD = 1.0;

	private Dictionary<EAnimSwitchGroupType, (List<EChildType> OnAnim, List<EChildType> OffAnim)> AnimSwitchMap;

	private HashSet<EChildType> NeedForceCompleteAnim;

	[StaticVariableRuleIgnore]
	public static IReadOnlyDictionary<EMechaMoveState, (string BgKey, string IconKey, string TextKey)> MoveStateResMap = new Dictionary<EMechaMoveState, (string, string, string)>
	{
		{
			EMechaMoveState.Moving,
			("T_StateBgGround", "T_StateIconGround", "T_StateTxtGround")
		},
		{
			EMechaMoveState.JetFly,
			("T_StateBgFlight", "T_StateIconFlight", "T_StateTxtFlight")
		},
		{
			EMechaMoveState.FocusFly,
			("T_StateBgFocusFlight", "T_StateIconFocusFlight", "T_StateTxtFocusFlight")
		},
		{
			EMechaMoveState.EngineOff,
			("T_StateBgGlide", "T_StateIconGlide", "T_StateTxtGlide")
		},
		{
			EMechaMoveState.Trick,
			("T_StateBgStunt", "T_StateIconStunt", "T_StateTxtStunt")
		},
		{
			EMechaMoveState.Diving,
			("T_StateBgUnderWater", "T_StateIconUnderWater", "T_StateTxtUnderWater")
		}
	};

	[StaticVariableRuleIgnore]
	public static IReadOnlyDictionary<int, string> IndexNumberResMap = new Dictionary<int, string>
	{
		{ 0, "T_MechaPilotNum00" },
		{ 1, "T_MechaPilotNum01" },
		{ 2, "T_MechaPilotNum02" },
		{ 3, "T_MechaPilotNum03" },
		{ 4, "T_MechaPilotNum04" }
	};

	[StaticVariableRuleIgnore]
	public static readonly string DefaultIndexResKey = "T_MechaPilotNum00";

	private Dictionary<EAnimSwitchGroupType, bool> AnimSwitchStateMap;

	private EMechaMode CurMode;

	private EMechaMoveState MoveState;

	private bool? MoveStateInfoVisible;

	private bool? DriverInfoVisible;

	private bool? CommunicateInfoVisible;

	private bool IsInFly;

	private bool SprintVisible;

	private bool CrosshairVisible;

	private bool AirNodeVisible;

	private bool IsMute;

	private bool HideEndurance;

	private bool IsInfiniteEndurance;

	private bool OutNodeVisible;

	private bool LeftRightVisible;

	private bool IsInFight;

	private bool SelfVisible;

	private int DriverRoleId;

	private int RoleId;

	private int AppliedHudConfigRoleId;

	private SpecialEnergyBarPercentMachinePro EnduranceMachine;

	private bool EnduranceVisible;

	private bool TargetEnduranceVisible;

	private bool IsBackgroundEnduranceShowing;

	private bool IsBackgroundEnduranceMute;

	private bool IsMechaHudShowEventEmitted;

	private int PlayerLocationX;

	private int PlayerLocationY;

	private int PlayerLocationZ;

	private double AltimeterZ;

	private bool IsInitAltimeterZ;

	private int UpDownState;

	private double AltimeterUpDownBaseZ;

	private bool IsLowHp;

	private float HpPercent;

	private bool IsInitKey;

	private bool LongPressProgressActive;

	private bool LongPressProgressVisible;

	private bool IsWaitingProgressDoneOut;

	private float LongPressProgressCurrentAlpha;

	private float LongPressProgressTargetAlpha;

	private float PitchUpMin;

	private float PitchUpMax;

	private float PitchDownMin;

	private float PitchDownMax;

	private float HorizonScaleSpeed;

	private float AltimeterScaleSpeed;

	private float MaxPitch;

	private float MaxRoll;

	private bool RotateAnimInFight;

	private float LongPressProgressShowDelay;

	private float LowEnduranceLimit;

	private float LowHpLimit;

	private float FocusVelocityMaxDegreeYaw;

	private float FocusVelocityMaxDegreePitch;

	private float FocusVelocityMaxOffsetX;

	private float FocusVelocityMaxOffsetY;

	private float FocusVelocityOffsetDeadZone;

	private float FocusVelocityOffsetInterpSpeed;

	private UUIItem? TopItem;

	private UUIItem? BottomItem;

	private UUIItem? PnlDirItem;

	private UUITexture? TexAltimeterScale;

	private UUITexture? TexHorizonScaleL;

	private UUITexture? TexHorizonScaleR;

	private UUISprite? EnduranceBarTexture;

	private readonly List<UUIItem> AnchorItemList;

	private readonly List<InputMultiKeyItem> KeyItemList;

	private TimerHandle? CloseTimer;

	private CustomPromise? Promise;

	private TimerHandle? DelayHideEnduranceTimer;

	private bool IsFightEnduranceShowing;

	private double FightEnduranceHideTime;

	private double BackgroundEnduranceHideTime;

	private readonly Rotator AnchorRotation;

	private bool AnchorRotationDirty;

	private float ValueSliderX;

	private float ValueSliderY;

	private readonly FName NameSliderX;

	private readonly FName NameSliderY;

	private readonly AiMiSiHudUnitRotateMachine RotateMachine;

	private FVector TempFVector;

	private Vector2D tempVector2D;

	private float PnlDirOriginOffsetX;

	private float PnlDirOriginOffsetY;

	private float FocusOffsetStableTargetX;

	private float FocusOffsetStableTargetY;

	private float FocusOffsetCurrentX;

	private float FocusOffsetCurrentY;

	private float FocusOffsetAppliedX;

	private float FocusOffsetAppliedY;

	private ULGUIPlayTween? ProgressDonePlayTween;

	private FLGUIPlayTweenCompleteDynamicDelegate? ProgressDoneEndDelegate;

	private FLGUIDelegateHandleWrapper? ProgressDoneEndDelegateWrapper;

	private TimerHandle? LongPressProgressShowDelayTimer;

	private float PendingLongPressProgressPercent;

	private string PendingLongPressProgressTitle;

	private MechaMainHudData? CustomData;

	private const float FOCUS_OFFSET_APPLY_EPSILON = 0.2f;

	protected override void OnRegisterComponent()
	{
		int num = 102;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIArtText));
		num2++;
		span[num2] = (1, typeof(UUIArtText));
		num2++;
		span[num2] = (2, typeof(UUIArtText));
		num2++;
		span[num2] = (3, typeof(UUIArtText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUITexture));
		num2++;
		span[num2] = (16, typeof(UUITexture));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUITexture));
		num2++;
		span[num2] = (19, typeof(UUITexture));
		num2++;
		span[num2] = (20, typeof(UUITexture));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		num2++;
		span[num2] = (30, typeof(UUIItem));
		num2++;
		span[num2] = (31, typeof(UUIItem));
		num2++;
		span[num2] = (32, typeof(UUIItem));
		num2++;
		span[num2] = (33, typeof(UUIItem));
		num2++;
		span[num2] = (34, typeof(UUIItem));
		num2++;
		span[num2] = (35, typeof(UUIItem));
		num2++;
		span[num2] = (36, typeof(UUIItem));
		num2++;
		span[num2] = (37, typeof(UUIItem));
		num2++;
		span[num2] = (38, typeof(UUIItem));
		num2++;
		span[num2] = (39, typeof(UUIItem));
		num2++;
		span[num2] = (40, typeof(UUIItem));
		num2++;
		span[num2] = (41, typeof(UUIItem));
		num2++;
		span[num2] = (42, typeof(UUIItem));
		num2++;
		span[num2] = (43, typeof(UUIItem));
		num2++;
		span[num2] = (44, typeof(UUIItem));
		num2++;
		span[num2] = (45, typeof(UUIItem));
		num2++;
		span[num2] = (46, typeof(UUIItem));
		num2++;
		span[num2] = (47, typeof(UUIItem));
		num2++;
		span[num2] = (48, typeof(UUIItem));
		num2++;
		span[num2] = (49, typeof(UUIItem));
		num2++;
		span[num2] = (50, typeof(UUIItem));
		num2++;
		span[num2] = (51, typeof(UUIItem));
		num2++;
		span[num2] = (52, typeof(UUIItem));
		num2++;
		span[num2] = (53, typeof(UUIItem));
		num2++;
		span[num2] = (54, typeof(UUIItem));
		num2++;
		span[num2] = (55, typeof(UUIItem));
		num2++;
		span[num2] = (56, typeof(UUIItem));
		num2++;
		span[num2] = (57, typeof(UUIItem));
		num2++;
		span[num2] = (58, typeof(UUIItem));
		num2++;
		span[num2] = (59, typeof(UUIItem));
		num2++;
		span[num2] = (60, typeof(UUIItem));
		num2++;
		span[num2] = (61, typeof(UUIItem));
		num2++;
		span[num2] = (62, typeof(UUIItem));
		num2++;
		span[num2] = (63, typeof(UUIItem));
		num2++;
		span[num2] = (64, typeof(UUIItem));
		num2++;
		span[num2] = (65, typeof(UUIItem));
		num2++;
		span[num2] = (66, typeof(UUITexture));
		num2++;
		span[num2] = (67, typeof(UUITexture));
		num2++;
		span[num2] = (68, typeof(UUIItem));
		num2++;
		span[num2] = (69, typeof(UUIItem));
		num2++;
		span[num2] = (70, typeof(UUIItem));
		num2++;
		span[num2] = (71, typeof(UUIItem));
		num2++;
		span[num2] = (72, typeof(UUIItem));
		num2++;
		span[num2] = (72, typeof(UUIItem));
		num2++;
		span[num2] = (73, typeof(UUINiagara));
		num2++;
		span[num2] = (74, typeof(UUIItem));
		num2++;
		span[num2] = (75, typeof(UUIItem));
		num2++;
		span[num2] = (76, typeof(UUIItem));
		num2++;
		span[num2] = (77, typeof(UUIItem));
		num2++;
		span[num2] = (78, typeof(UUIItem));
		num2++;
		span[num2] = (79, typeof(UUIItem));
		num2++;
		span[num2] = (80, typeof(UUIItem));
		num2++;
		span[num2] = (81, typeof(UUIItem));
		num2++;
		span[num2] = (82, typeof(UUIItem));
		num2++;
		span[num2] = (83, typeof(UUIItem));
		num2++;
		span[num2] = (84, typeof(UUIItem));
		num2++;
		span[num2] = (85, typeof(UUIItem));
		num2++;
		span[num2] = (86, typeof(UUIItem));
		num2++;
		span[num2] = (87, typeof(UUIItem));
		num2++;
		span[num2] = (88, typeof(UUIItem));
		num2++;
		span[num2] = (89, typeof(UUIItem));
		num2++;
		span[num2] = (90, typeof(UUIItem));
		num2++;
		span[num2] = (91, typeof(UUIItem));
		num2++;
		span[num2] = (92, typeof(UUIItem));
		num2++;
		span[num2] = (93, typeof(UUIItem));
		num2++;
		span[num2] = (94, typeof(UUIItem));
		num2++;
		span[num2] = (95, typeof(UUIItem));
		num2++;
		span[num2] = (96, typeof(UUIItem));
		num2++;
		span[num2] = (97, typeof(UUIItem));
		num2++;
		span[num2] = (98, typeof(UUIItem));
		num2++;
		span[num2] = (99, typeof(UUIItem));
		num2++;
		span[num2] = (100, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__118))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__118 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__118>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitTweenAnims();
		InitNormalConfig();
		EnduranceBarTexture = GetSprite(6);
		PnlDirItem = GetItem(4);
		UUIItem? pnlDirItem = PnlDirItem;
		PnlDirOriginOffsetX = ((pnlDirItem != null) ? pnlDirItem.GetAnchorOffsetX() : 0f);
		UUIItem? pnlDirItem2 = PnlDirItem;
		PnlDirOriginOffsetY = ((pnlDirItem2 != null) ? pnlDirItem2.GetAnchorOffsetY() : 0f);
		TopItem = GetItem(12);
		BottomItem = GetItem(13);
		TexAltimeterScale = GetTexture(5);
		TexHorizonScaleL = GetTexture(66);
		TexHorizonScaleR = GetTexture(67);
		AnchorItemList.Add(GetItem(21));
		AnchorItemList.Add(GetItem(22));
		AnchorItemList.Add(GetItem(23));
		foreach (UUIItem anchorItem in AnchorItemList)
		{
			anchorItem.SetUIActive(true);
		}
		UUIItem? item = GetItem(27);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		SetEnduranceVisible(bVisible: true, immediately: true, isInit: true);
		UUINiagara? uiNiagara = GetUiNiagara(73);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(false);
		}
		RefreshEnduranceVisible();
		ResetFocusVelocityOffset();
		RefreshKeyNode();
		StopProgressInternal();
		RefreshEnduranceProgress();
	}

	protected void InitNormalConfig()
	{
		IReadOnlyList<float> floatArrayConfig = ConfigCommonParamById.GetFloatArrayConfig("FocusVelocityMaxDegree");
		IReadOnlyList<float> floatArrayConfig2 = ConfigCommonParamById.GetFloatArrayConfig("FocusVelocityMaxOffset");
		FocusVelocityMaxDegreeYaw = ListExtensions.GetValueOrDefault<float>(floatArrayConfig, 0, FocusVelocityMaxDegreeYaw);
		FocusVelocityMaxDegreePitch = ListExtensions.GetValueOrDefault<float>(floatArrayConfig, 1, FocusVelocityMaxDegreePitch);
		FocusVelocityMaxOffsetX = ListExtensions.GetValueOrDefault<float>(floatArrayConfig2, 0, FocusVelocityMaxOffsetX);
		FocusVelocityMaxOffsetY = ListExtensions.GetValueOrDefault<float>(floatArrayConfig2, 1, FocusVelocityMaxOffsetY);
		IReadOnlyList<float> readOnlyList = ConfigCommonParamById.GetFloatArrayConfig("FocusVelocityOffsetSmooth") ?? Array.Empty<float>();
		FocusVelocityOffsetDeadZone = ListExtensions.GetValueOrDefault<float>(readOnlyList, 0, FocusVelocityOffsetDeadZone);
		FocusVelocityOffsetInterpSpeed = ListExtensions.GetValueOrDefault<float>(readOnlyList, 1, FocusVelocityOffsetInterpSpeed);
		LongPressProgressShowDelay = Math.Max(0f, ConfigCommonParamById.GetFloatConfig("MechaLongPressProgressShowDelay") ?? LongPressProgressShowDelay);
	}

	protected void InitTweenAnims()
	{
		InitTweenAnim(29);
		InitTweenAnim(30);
		InitTweenAnim(31);
		InitTweenAnim(32);
		InitTweenAnim(33);
		InitTweenAnim(34);
		InitTweenAnim(35);
		InitTweenAnim(36);
		InitTweenAnim(37);
		InitTweenAnim(38);
		InitTweenAnim(39);
		InitTweenAnim(40);
		InitTweenAnim(41);
		InitTweenAnim(42);
		InitTweenAnim(43);
		InitTweenAnim(44);
		InitTweenAnim(45);
		InitTweenAnim(46);
		InitTweenAnim(47);
		InitTweenAnim(48);
		InitTweenAnim(49);
		InitTweenAnim(50);
		InitTweenAnim(51);
		InitTweenAnim(52);
		InitTweenAnim(53);
		InitTweenAnim(54);
		InitTweenAnim(55);
		InitTweenAnim(56);
		InitTweenAnim(57);
		InitTweenAnim(58);
		InitTweenAnim(59);
		InitTweenAnim(60);
		InitTweenAnim(61);
		InitTweenAnim(62);
		InitTweenAnim(63);
		RegisterProgressDoneCompleteCallback();
		InitTweenAnim(64);
		InitTweenAnim(65);
		InitTweenAnim(68);
		InitTweenAnim(69);
		InitTweenAnim(70);
		InitTweenAnim(71);
		InitTweenAnim(72);
		InitTweenAnim(74);
		InitTweenAnim(75);
		InitTweenAnim(76);
		InitTweenAnim(77);
		InitTweenAnim(78);
		InitTweenAnim(79);
		InitTweenAnim(80);
		InitTweenAnim(81);
		InitTweenAnim(82);
		InitTweenAnim(83);
		InitTweenAnim(84);
		InitTweenAnim(85);
		InitTweenAnim(86);
		InitTweenAnim(87);
		InitTweenAnim(88);
		InitTweenAnim(89);
		InitTweenAnim(90);
		InitTweenAnim(91);
		InitTweenAnim(92);
		InitTweenAnim(93);
		InitTweenAnim(94);
		InitTweenAnim(95);
		InitTweenAnim(96);
		InitTweenAnim(97);
		InitTweenAnim(98);
		InitTweenAnim(99);
		InitTweenAnim(100);
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__122))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__122 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__122>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnCloseAnimTimerEnd(float delta)
	{
		CloseTimer = null;
		Promise.SetResult();
		Promise = null;
	}

	protected override void OnBeforeDestroy()
	{
		BreakLongPressProgress();
		ResetLongPressProgressAlpha(immediately: true);
		StopTweenAnim(55);
		StopTweenAnim(56);
		UnregisterProgressDoneCompleteCallback();
		base.OnBeforeDestroy();
		if (CloseTimer != null)
		{
			TimerSystem.Instance.Remove(CloseTimer);
			CloseTimer = null;
			Promise.SetResult();
			Promise = null;
		}
		StopDelayHideEnduranceTimer();
		StopFightEnduranceShow();
		foreach (InputMultiKeyItem keyItem in KeyItemList)
		{
			keyItem.Destroy();
		}
		KeyItemList.Clear();
		AnchorItemList.Clear();
		ResetFocusVelocityOffset(applyToUi: false);
		PnlDirItem = null;
	}

	public void RefreshKeyNode()
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(10);
		UUIItem item2 = GetItem(11);
		if (item == null || item2 == null)
		{
			return;
		}
		if (Info.Instance.IsInTouch())
		{
			item.SetUIActive(false);
			item2.SetUIActive(false);
			return;
		}
		item.SetUIActive(!IsInFight && !IsInFly && AirNodeVisible);
		item2.SetUIActive(!IsInFight && !IsInFly && AirNodeVisible);
		if (!IsInitKey)
		{
			IsInitKey = true;
			InitKeyItem(item, "跳跃");
			InitKeyItem(item2, "下降");
		}
	}

	[AsyncStateMachine(typeof(_003CInitKeyItem_003Ed__126))]
	private UniTask InitKeyItem(UUIItem parentItem, string actionName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitKeyItem_003Ed__126 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj.actionName = actionName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitKeyItem_003Ed__126>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void SetActive(bool visibility)
	{
		if (!visibility || TargetVisible)
		{
			base.SetActive(visibility);
		}
	}

	public void SetEnduranceProgress(float progress, bool immediately = false)
	{
		float targetPercent = EnduranceMachine.GetTargetPercent();
		bool flag = progress != targetPercent;
		EnduranceMachine.SetTargetPercent(progress, immediately);
		if (flag && IsInFight && SelfVisible)
		{
			StartFightEnduranceShow();
		}
		if (flag && !SelfVisible)
		{
			if (IsBackgroundEnduranceShowing)
			{
				RefreshBackgroundEnduranceHideTime();
			}
			else if (progress > targetPercent)
			{
				StartBackgroundEnduranceShow();
			}
		}
		RefreshEnduranceProgress();
		RefreshEnduranceVisible();
	}

	public void RefreshEnduranceProgress()
	{
		float num = (IsInfiniteEndurance ? 1f : EnduranceMachine.GetCurPercent());
		UUISprite? enduranceBarTexture = EnduranceBarTexture;
		if (enduranceBarTexture != null)
		{
			enduranceBarTexture.SetFillAmount(num);
		}
		SwitchAnimation(EAnimSwitchGroupType.ExhaustInOut, num <= LowEnduranceLimit);
	}

	private void RefreshEnduranceVisible()
	{
		if (HideEndurance)
		{
			SetEnduranceVisible(bVisible: false, immediately: true);
			return;
		}
		if (!SelfVisible)
		{
			SetEnduranceVisible(IsBackgroundEnduranceShowing, immediately: true);
			return;
		}
		if (IsInfiniteEndurance)
		{
			SetEnduranceVisible(bVisible: true);
			return;
		}
		float targetPercent = EnduranceMachine.GetTargetPercent();
		if (targetPercent <= 0f)
		{
			SetEnduranceVisible(bVisible: true);
		}
		else if (IsInFight)
		{
			if (IsFightEnduranceShowing)
			{
				SetEnduranceVisible(bVisible: true);
			}
			else
			{
				SetEnduranceVisible(bVisible: false, immediately: true);
			}
		}
		else if (targetPercent < 1f)
		{
			SetEnduranceVisible(bVisible: true);
		}
		else
		{
			SetEnduranceVisible(bVisible: false);
		}
	}

	private void StartFightEnduranceShow()
	{
		IsFightEnduranceShowing = true;
		FightEnduranceHideTime = TimerSystem.Instance.Now + 2000.0;
	}

	private void StopFightEnduranceShow()
	{
		IsFightEnduranceShowing = false;
	}

	private void TickFightEnduranceShow()
	{
		if (IsFightEnduranceShowing && TimerSystem.Instance.Now >= FightEnduranceHideTime)
		{
			IsFightEnduranceShowing = false;
			RefreshEnduranceVisible();
		}
	}

	private void StartBackgroundEnduranceShow()
	{
		if (Data != null && !HideEndurance)
		{
			RefreshBackgroundEnduranceHideTime();
			if (!IsBackgroundEnduranceShowing)
			{
				IsBackgroundEnduranceShowing = true;
				IsBackgroundEnduranceMute = true;
				EmitMechaHudHideEvent();
				RefreshMute();
				RefreshInAir();
				RefreshCrossVisible();
				RefreshSelfVisible();
				RefreshVisible();
			}
		}
	}

	private void EndBackgroundEnduranceShow()
	{
		if (IsBackgroundEnduranceShowing)
		{
			IsBackgroundEnduranceShowing = false;
			RefreshSelfVisible();
			RefreshVisible();
		}
	}

	private void ClearBackgroundEnduranceShow()
	{
		IsBackgroundEnduranceShowing = false;
		if (IsBackgroundEnduranceMute)
		{
			IsBackgroundEnduranceMute = false;
			RefreshMute();
			RefreshInAir();
			RefreshCrossVisible();
		}
		if (IsShowOrShowing)
		{
			EmitMechaHudShowEvent();
		}
	}

	private void RefreshBackgroundEnduranceHideTime()
	{
		BackgroundEnduranceHideTime = TimerSystem.Instance.Now + 2000.0;
	}

	private void TickBackgroundEnduranceShow()
	{
		if (IsBackgroundEnduranceShowing && TimerSystem.Instance.Now >= BackgroundEnduranceHideTime)
		{
			EndBackgroundEnduranceShow();
		}
	}

	private void RefreshInfiniteEnduranceVisible()
	{
		SwitchAnimation(EAnimSwitchGroupType.InfiniteInOut, IsInfiniteEndurance);
	}

	private void SetEnduranceVisible(bool bVisible, bool immediately = false, bool isInit = false)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		if (EnduranceVisible == bVisible && TargetEnduranceVisible == bVisible && !isInit)
		{
			return;
		}
		TargetEnduranceVisible = bVisible;
		if (bVisible)
		{
			StopDelayHideEnduranceTimer();
			if (!EnduranceVisible)
			{
				EnduranceVisible = true;
				SwitchAnimation(EAnimSwitchGroupType.EnduranceInOut, active: true);
				UUISprite? enduranceBarTexture = EnduranceBarTexture;
				if (enduranceBarTexture != null)
				{
					((UUIItem)enduranceBarTexture).SetUIActive(true);
				}
			}
		}
		else if (immediately)
		{
			StopDelayHideEnduranceTimer();
			if (EnduranceVisible)
			{
				EnduranceVisible = false;
				SwitchAnimation(EAnimSwitchGroupType.EnduranceInOut, active: false);
			}
		}
		else
		{
			if (DelayHideEnduranceTimer != null)
			{
				return;
			}
			DelayHideEnduranceTimer = TimerSystem.Instance.Delay((TTimerAction)((float delta) =>
			{
				DelayHideEnduranceTimer = null;
				if (!TargetEnduranceVisible)
				{
					EnduranceVisible = false;
					SwitchAnimation(EAnimSwitchGroupType.EnduranceInOut, active: false);
				}
			}), 1000f, (Stat)null, (string)null, true, 1f);
		}
	}

	private void StopDelayHideEnduranceTimer()
	{
		if (DelayHideEnduranceTimer != null)
		{
			if (TimerSystem.Instance.Has(DelayHideEnduranceTimer))
			{
				TimerSystem.Instance.Remove(DelayHideEnduranceTimer);
			}
			DelayHideEnduranceTimer = null;
		}
	}

	protected override void OnInitData(MechaHudUnitDataBase? customData)
	{
		base.OnInitData(customData);
		if (customData is MechaMainHudData customData2)
		{
			CustomData = customData2;
		}
	}

	public override void Tick(float delta)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		base.Tick(delta);
		TickLongPressProgressAlpha(delta);
		TickBackgroundEnduranceShow();
		TickFightEnduranceShow();
		if ((!IsShowOrShowing && !IsHideOrHiding) || Data == null || !GetActive())
		{
			return;
		}
		RefreshCamera();
		if (OutNodeVisible)
		{
			RefreshLocation();
			RefreshLocalTime();
		}
		RefreshAltimeterUpDownAnim();
		RefreshRotateAnim(delta);
		TickFocusVelocityOffset(delta);
		RefreshAltimeterAnim();
		RefreshHorizonAnim();
		if (AnchorRotationDirty)
		{
			AnchorRotationDirty = false;
			FRotator val = AnchorRotation.ToUeRotator();
			foreach (UUIItem anchorItem in AnchorItemList)
			{
				anchorItem.SetUIRelativeRotation(ref val);
			}
		}
		if (EnduranceMachine.Update(delta))
		{
			RefreshEnduranceProgress();
		}
	}

	protected override void OnRefreshAll(bool force = false)
	{
		if (WaitToDestroy)
		{
			return;
		}
		RefreshLongPressProgressAlphaTarget();
		bool isUnlimitedEndurance = CustomData.IsUnlimitedEndurance;
		NormalMechaHudUnitData? data = Data;
		EMechaMode eMechaMode = ((data != null && data.IsAnnihilate) ? EMechaMode.Annihilate : EMechaMode.Explore);
		EMechaMoveState moveState = Data.MoveState;
		bool inFight = Data.InFight;
		bool flag = (Data.IsTPSLock || Data.IsLongPressLock) && Data.IsForeground;
		bool isSimpleMode = CustomData.IsSimpleMode;
		bool isForeground = Data.IsForeground;
		bool flag2 = moveState == EMechaMoveState.JetFly || moveState == EMechaMoveState.FocusFly;
		bool isSprint = Data.IsSprint;
		bool flag3 = isForeground && moveState == EMechaMoveState.FocusFly && !flag;
		bool valueOrDefault = CustomData.IsInCommunicate == true;
		bool flag4 = isForeground && !inFight && eMechaMode == EMechaMode.Explore && !flag && !CustomData.HideState;
		bool flag5 = isForeground && !inFight && !valueOrDefault && eMechaMode == EMechaMode.Explore && !flag && !CustomData.HideDriverInfo;
		bool flag6 = !inFight;
		bool flag7 = !flag;
		bool flag8 = (Data.InAir | flag2) && Data.IsForeground && !CustomData.HideAirNode;
		int driverRoleId = Data.DriverRoleId;
		int roleId = Data.RoleId;
		int hudConfigRoleId = Data.HudConfigRoleId;
		MechaMainHudData? customData = CustomData;
		bool flag9 = (customData != null && customData.HideSprintBar) || (CustomData?.HideSprintBarByFrontTag ?? false);
		if (force)
		{
			CurMode = eMechaMode;
			MoveState = moveState;
			IsInFly = flag2;
			SelfVisible = isForeground;
			SprintVisible = isSprint;
			IsInFight = inFight;
			OutNodeVisible = flag6;
			AirNodeVisible = flag8;
			RoleId = roleId;
			AppliedHudConfigRoleId = hudConfigRoleId;
			DriverRoleId = driverRoleId;
			MoveState = moveState;
			CrosshairVisible = flag3;
			MoveStateInfoVisible = flag4;
			CommunicateInfoVisible = valueOrDefault;
			DriverInfoVisible = flag5;
			LeftRightVisible = flag7;
			IsMute = isSimpleMode;
			HideEndurance = flag9;
			IsInfiniteEndurance = isUnlimitedEndurance;
			ForceRefreshAllInfo();
			return;
		}
		bool flag10 = false;
		if (CurMode != eMechaMode)
		{
			CurMode = eMechaMode;
			RefreshCurMode();
		}
		if (isForeground != SelfVisible)
		{
			SelfVisible = isForeground;
			if (SelfVisible)
			{
				ClearBackgroundEnduranceShow();
			}
			RefreshSelfVisible();
		}
		if (RoleId != roleId || AppliedHudConfigRoleId != hudConfigRoleId)
		{
			RoleId = roleId;
			AppliedHudConfigRoleId = hudConfigRoleId;
			RefreshRole();
		}
		if (IsInFight != inFight)
		{
			IsInFight = inFight;
			flag10 = true;
			RefreshFightState();
			StopFightEnduranceShow();
			RefreshEnduranceVisible();
		}
		if (CommunicateInfoVisible != valueOrDefault)
		{
			CommunicateInfoVisible = valueOrDefault;
			RefreshCommunicateNodeVisible();
		}
		if (DriverRoleId != driverRoleId)
		{
			DriverRoleId = driverRoleId;
			RefreshDriverInfo();
		}
		if (flag5 != DriverInfoVisible)
		{
			DriverInfoVisible = flag5;
			RefreshDriverInfoVisible();
		}
		if (flag4 != MoveStateInfoVisible)
		{
			MoveStateInfoVisible = flag4;
			RefreshMoveStateInfoVisible();
		}
		if (MoveState != moveState)
		{
			MoveState = moveState;
			RefreshMoveState();
		}
		if (flag2 != IsInFly)
		{
			flag10 = true;
			IsInFly = flag2;
			RefreshFly();
		}
		if (SprintVisible != isSprint)
		{
			SprintVisible = isSprint;
			RefreshSprint();
		}
		if (OutNodeVisible != flag6)
		{
			OutNodeVisible = flag6;
			RefreshOutNode();
		}
		if (LeftRightVisible != flag7)
		{
			LeftRightVisible = flag7;
			RefreshLeftRightNode();
		}
		if (AirNodeVisible != flag8)
		{
			flag10 = true;
			AirNodeVisible = flag8;
			RefreshInAir();
		}
		if (flag3 != CrosshairVisible)
		{
			CrosshairVisible = flag3;
			RefreshCrossVisible();
		}
		if (isSimpleMode != IsMute)
		{
			IsMute = isSimpleMode;
			RefreshMute();
		}
		if (HideEndurance != flag9)
		{
			HideEndurance = flag9;
			RefreshEnduranceVisible();
		}
		if (isUnlimitedEndurance != IsInfiniteEndurance)
		{
			IsInfiniteEndurance = isUnlimitedEndurance;
			RefreshInfiniteEnduranceVisible();
			RefreshEnduranceVisible();
			RefreshEnduranceProgress();
		}
		if (flag10)
		{
			RefreshKeyNode();
		}
	}

	private void ForceRefreshAllInfo()
	{
		RefreshCurMode(isInit: true);
		RefreshSelfVisible();
		RefreshRole();
		RefreshDriverInfo();
		RefreshDriverInfoVisible();
		RefreshCommunicateNodeVisible();
		RefreshMoveState();
		RefreshMoveStateInfoVisible();
		RefreshFly();
		RefreshSprint(isInit: true);
		RefreshFightState();
		RefreshOutNode();
		RefreshLeftRightNode();
		RefreshInAir();
		RefreshEnduranceProgress();
		RefreshEnduranceVisible();
		RefreshCrossVisible();
		RefreshInfiniteEnduranceVisible();
	}

	private void RefreshRole()
	{
		RefreshConfig();
	}

	private void RefreshConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = GetConfig();
		if (config.HasValue)
		{
			MechaHudConfig value = config.Value;
			PitchUpMin = (Data.IsExplore ? value.ExploreHudPitchUpMin : value.AnnihilateHudPitchUpMin);
			PitchUpMax = (Data.IsExplore ? value.ExploreHudPitchUpMax : value.AnnihilateHudPitchUpMax);
			PitchDownMin = (Data.IsExplore ? value.ExploreHudPitchDownMin : value.AnnihilateHudPitchDownMin);
			PitchDownMax = (Data.IsExplore ? value.ExploreHudPitchDownMax : value.AnnihilateHudPitchDownMax);
			HorizonScaleSpeed = (Data.IsExplore ? value.ExploreHudHorizonScaleSpeed : value.AnnihilateHudHorizonScaleSpeed);
			AltimeterScaleSpeed = (Data.IsExplore ? value.ExploreHudAltimeterScaleSpeed : value.AnnihilateHudAltimeterScaleSpeed);
			MaxPitch = (Data.IsExplore ? value.ExploreHudMaxPitch : value.AnnihilateHudMaxPitch);
			MaxRoll = (Data.IsExplore ? value.ExploreHudMaxRoll : value.AnnihilateHudMaxRoll);
			RotateMachine.Speed = (Data.IsExplore ? value.ExploreHudRollAnimSpeed : value.AnnihilateHudRollAnimSpeed);
			RotateMachine.Countdown = (Data.IsExplore ? value.ExploreHudRollAnimTime : value.AnnihilateHudRollAnimTime);
			RotateAnimInFight = (Data.IsExplore ? value.ExploreHudAnimInFight : value.AnnihilateHudAnimInFight);
			if (LowEnduranceLimit != value.LowEndurancePercent)
			{
				LowEnduranceLimit = value.LowEndurancePercent;
				RefreshEnduranceProgress();
			}
			if (LowHpLimit != value.LowHealthPercent)
			{
				LowHpLimit = value.LowHealthPercent;
				SetHpPercent(HpPercent);
			}
			RefreshRotateMachineSpeed();
		}
	}

	public void RefreshRotateMachineSpeed()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = GetConfig();
		if (!config.HasValue)
		{
			return;
		}
		MechaHudConfig value;
		if (Info.Instance.IsInTouch())
		{
			AiMiSiHudUnitRotateMachine rotateMachine = RotateMachine;
			float num;
			if (!Data.IsExplore)
			{
				value = config.Value;
				num = value.AnnihilateHudCameraRotateMinSpeedMobile;
			}
			else
			{
				value = config.Value;
				num = value.ExploreHudCameraRotateMinSpeedMobile;
			}
			rotateMachine.YawSpeedMin = num;
		}
		else
		{
			AiMiSiHudUnitRotateMachine rotateMachine2 = RotateMachine;
			float num2;
			if (!Data.IsExplore)
			{
				value = config.Value;
				num2 = value.AnnihilateHudCameraRotateMinSpeed;
			}
			else
			{
				value = config.Value;
				num2 = value.ExploreHudCameraRotateMinSpeed;
			}
			rotateMachine2.YawSpeedMin = num2;
		}
	}

	private void RefreshFightState()
	{
		SwitchAnimation(EAnimSwitchGroupType.EngageInOut, IsInFight);
	}

	private void RefreshSelfVisible()
	{
		if (!SelfVisible && !IsBackgroundEnduranceShowing)
		{
			SwitchAnimation(EAnimSwitchGroupType.StartAnnihilate, active: false);
			SwitchAnimation(EAnimSwitchGroupType.StartExplore, active: false);
			RefreshLowHP();
			RefreshEnduranceVisible();
			return;
		}
		if (CurMode == EMechaMode.Annihilate)
		{
			SwitchAnimation(EAnimSwitchGroupType.StartAnnihilate, active: true);
		}
		else
		{
			SwitchAnimation(EAnimSwitchGroupType.StartExplore, active: true);
		}
		RefreshEnduranceVisible();
		RefreshLowHP();
	}

	private void RefreshCurMode(bool isInit = false)
	{
		if (!isInit)
		{
			SwitchAnimation(EAnimSwitchGroupType.SwitchMode, CurMode == EMechaMode.Annihilate);
		}
	}

	private void RefreshMute()
	{
		SwitchAnimation(EAnimSwitchGroupType.MuteInOut, IsMute || IsBackgroundEnduranceMute);
	}

	private void RefreshDriverInfoVisible()
	{
		SwitchAnimation(EAnimSwitchGroupType.PilotInOut, DriverInfoVisible == true);
	}

	private string GetIndexTexturePath(int index)
	{
		string resourceId = DefaultIndexResKey;
		if (IndexNumberResMap.ContainsKey(index))
		{
			resourceId = IndexNumberResMap[index];
		}
		return UiResourceConfig.Instance.GetResourcePath(resourceId);
	}

	private void RefreshDriverInfo()
	{
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(DriverRoleId);
		int playerId = CreatureModel.Instance.GetPlayerId();
		int index = BattleUiModel.Instance.FormationPanelData?.GetRolePosition(playerId, DriverRoleId) ?? 0;
		SetTextureByPath(GetIndexTexturePath(index), GetTexture(15));
		if (roleDataById == null)
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(DriverRoleId);
			if (roleConfig.HasValue)
			{
				RoleInfo value = roleConfig.Value;
				SetTextureByPath(value.FormationRoleCard, GetTexture(16));
				UUITexture? texture = GetTexture(16);
				value = roleConfig.Value;
				((UUIItem)texture).SetAnchorOffsetX(value.CardOffsetOnMechaHud(0));
				UUITexture? texture2 = GetTexture(16);
				value = roleConfig.Value;
				((UUIItem)texture2).SetAnchorOffsetY(value.CardOffsetOnMechaHud(1));
				ref FVector tempFVector = ref TempFVector;
				value = roleConfig.Value;
				float num = value.CardScaleOnMechaHud(0);
				value = roleConfig.Value;
				float num2 = value.CardScaleOnMechaHud(1);
				value = roleConfig.Value;
				tempFVector.Set(num, num2, value.CardScaleOnMechaHud(2));
				((UUIItem)GetTexture(16)).SetUIItemScale(TempFVector);
			}
			return;
		}
		Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(roleDataById.GetRoleSkinId());
		RoleInfo roleConfig2 = roleDataById.GetRoleConfig();
		object obj;
		RoleSkin valueOrDefault;
		if (!roleSkinConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = roleSkinConfig.GetValueOrDefault();
			obj = valueOrDefault.FormationRoleCard;
		}
		if (obj == null)
		{
			obj = roleConfig2.FormationRoleCard;
		}
		SetTextureByPath((string)obj, GetTexture(16));
		UUITexture? texture3 = GetTexture(16);
		float anchorOffsetX;
		if (!roleSkinConfig.HasValue)
		{
			anchorOffsetX = roleConfig2.CardOffsetOnMechaHud(0);
		}
		else
		{
			valueOrDefault = roleSkinConfig.GetValueOrDefault();
			anchorOffsetX = valueOrDefault.CardOffsetOnMechaHud(0);
		}
		((UUIItem)texture3).SetAnchorOffsetX(anchorOffsetX);
		UUITexture? texture4 = GetTexture(16);
		float anchorOffsetY;
		if (!roleSkinConfig.HasValue)
		{
			anchorOffsetY = roleConfig2.CardOffsetOnMechaHud(1);
		}
		else
		{
			valueOrDefault = roleSkinConfig.GetValueOrDefault();
			anchorOffsetY = valueOrDefault.CardOffsetOnMechaHud(1);
		}
		((UUIItem)texture4).SetAnchorOffsetY(anchorOffsetY);
		ref FVector tempFVector2 = ref TempFVector;
		float num3;
		if (!roleSkinConfig.HasValue)
		{
			num3 = roleConfig2.CardScaleOnMechaHud(0);
		}
		else
		{
			valueOrDefault = roleSkinConfig.GetValueOrDefault();
			num3 = valueOrDefault.CardScaleOnMechaHud(0);
		}
		float num4;
		if (!roleSkinConfig.HasValue)
		{
			num4 = roleConfig2.CardScaleOnMechaHud(1);
		}
		else
		{
			valueOrDefault = roleSkinConfig.GetValueOrDefault();
			num4 = valueOrDefault.CardScaleOnMechaHud(1);
		}
		float num5;
		if (!roleSkinConfig.HasValue)
		{
			num5 = roleConfig2.CardScaleOnMechaHud(2);
		}
		else
		{
			valueOrDefault = roleSkinConfig.GetValueOrDefault();
			num5 = valueOrDefault.CardScaleOnMechaHud(2);
		}
		tempFVector2.Set(num3, num4, num5);
		((UUIItem)GetTexture(16)).SetUIItemScale(TempFVector);
	}

	private void RefreshMoveStateInfoVisible()
	{
		if (MoveStateInfoVisible != true)
		{
			StopTweenAnim(68);
			StopTweenAnim(51);
		}
		SwitchAnimation(EAnimSwitchGroupType.StatusBarInOut, MoveStateInfoVisible == true);
	}

	private (string, string, string) GetMoveStateIconPath(EMechaMoveState state)
	{
		(string, string, string) tuple = MoveStateResMap[state];
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(tuple.Item1);
		string resourcePath2 = UiResourceConfig.Instance.GetResourcePath(tuple.Item2);
		string resourcePath3 = UiResourceConfig.Instance.GetResourcePath(tuple.Item3);
		return (resourcePath, resourcePath2, resourcePath3);
	}

	private void RefreshMoveState()
	{
		(string, string, string) moveStateIconPath = GetMoveStateIconPath(MoveState);
		SetTextureByPath(moveStateIconPath.Item1, GetTexture(18));
		SetTextureByPath(moveStateIconPath.Item2, GetTexture(19));
		SetTextureByPath(moveStateIconPath.Item3, GetTexture(20));
		if (MoveStateInfoVisible == true)
		{
			if (MoveState == EMechaMoveState.Trick)
			{
				PlayTweenAnim(68);
			}
			else
			{
				PlayTweenAnim(51);
			}
		}
		RefreshCamera();
	}

	private void RefreshFly(bool isInit = false)
	{
		if (IsInFly)
		{
			SwitchAnimation(EAnimSwitchGroupType.FlightInOut, active: true);
		}
		else if (!isInit)
		{
			SwitchAnimation(EAnimSwitchGroupType.FlightInOut, active: false);
		}
	}

	private void RefreshSprint(bool isInit = false)
	{
		if (SprintVisible)
		{
			SwitchAnimation(EAnimSwitchGroupType.SprintInOut, active: true);
		}
		else if (!isInit)
		{
			SwitchAnimation(EAnimSwitchGroupType.SprintInOut, active: false);
		}
	}

	private void RefreshOutNode()
	{
		if (OutNodeVisible)
		{
			SwitchAnimation(EAnimSwitchGroupType.BorderInOut, active: true);
		}
		else
		{
			SwitchAnimation(EAnimSwitchGroupType.BorderInOut, active: false);
		}
	}

	private void RefreshLeftRightNode()
	{
		if (LeftRightVisible)
		{
			SwitchAnimation(EAnimSwitchGroupType.AvoidInOut, active: true);
		}
		else
		{
			SwitchAnimation(EAnimSwitchGroupType.AvoidInOut, active: false);
		}
	}

	private void RefreshCamera()
	{
		if (Data.InFight && !RotateAnimInFight)
		{
			SetAnchorRoll(0f);
			return;
		}
		if (Data.MoveState == EMechaMoveState.JetFly || Data.MoveState == EMechaMoveState.FocusFly || Data.MoveState == EMechaMoveState.Trick)
		{
			SetAnchorRoll(0f);
			return;
		}
		if (Data.IsLongPressLock || Data.IsTPSLock)
		{
			SetAnchorRoll(0f);
			return;
		}
		float pitch = CameraController.Instance.MainModel.CameraRotator.Pitch;
		if (pitch > PitchUpMin)
		{
			float anchorRoll = MathUtils.Instance.RangeClamp(pitch, PitchUpMin, PitchUpMax, 0f, 0f - MaxRoll);
			SetAnchorRoll(anchorRoll);
		}
		else if (pitch < PitchDownMax)
		{
			float anchorRoll2 = MathUtils.Instance.RangeClamp(pitch, PitchDownMin, PitchDownMax, MaxRoll, 0f);
			SetAnchorRoll(anchorRoll2);
		}
		else
		{
			SetAnchorRoll(0f);
		}
	}

	private void SetAnchorRoll(float roll)
	{
		if (roll == 0f && AnchorRotation.Roll != 0f)
		{
			AnchorRotation.Roll = 0f;
			AnchorRotationDirty = true;
		}
		else if ((double)Math.Abs(AnchorRotation.Roll - roll) > 0.01)
		{
			AnchorRotation.Roll = roll;
			AnchorRotationDirty = true;
		}
	}

	private void RefreshRotateAnim(float delta)
	{
		Rotator cameraRotator = CameraController.Instance.MainModel.CameraRotator;
		NormalMechaHudUnitData? data = Data;
		float num = ((data != null && data.IsForeground) ? cameraRotator.Yaw : 0f);
		if (RotateMachine.Update(delta, num))
		{
			float num2 = (float)(RotateMachine.CurValue * (double)MaxPitch);
			if (AnchorRotation.Pitch != num2)
			{
				AnchorRotation.Pitch = num2;
				AnchorRotationDirty = true;
			}
		}
	}

	private void RefreshLocation()
	{
		Vector val = Global.BaseCharacter?.CharacterActorComponent?.ActorLocationProxy;
		if (val != null)
		{
			int num = (int)Math.Round(val.X);
			if (num != PlayerLocationX)
			{
				PlayerLocationX = num;
				GetArtText(0).SetText(num.ToString("F0"));
			}
			int num2 = (int)Math.Round(val.Y);
			if (num2 != PlayerLocationY)
			{
				PlayerLocationY = num2;
				GetArtText(1).SetText(num2.ToString("F0"));
			}
			int num3 = (int)Math.Round(val.Z);
			if (num3 != PlayerLocationZ)
			{
				PlayerLocationZ = num3;
				GetArtText(2).SetText(num3.ToString("F0"));
			}
		}
	}

	private void RefreshLocalTime()
	{
		DateTime now = DateTime.Now;
		string text = $"{now.Hour:D2}{now.Minute:D2}.{now.Second:D2}";
		GetArtText(3).SetText(text);
	}

	private void RefreshAltimeterUpDownAnim()
	{
		Vector val = Global.BaseCharacter?.CharacterActorComponent?.ActorLocationProxy;
		if (val == null)
		{
			return;
		}
		if (!IsInitAltimeterZ)
		{
			AltimeterZ = val.Z;
			AltimeterUpDownBaseZ = val.Z;
			IsInitAltimeterZ = true;
			return;
		}
		AltimeterZ = val.Z;
		double num = val.Z - AltimeterUpDownBaseZ;
		double num2 = ((UpDownState == 0) ? 100.0 : 1.0);
		int num3 = 0;
		if (num > num2)
		{
			num3 = 1;
		}
		else if (num < 0.0 - num2)
		{
			num3 = -1;
		}
		if (UpDownState != 0 || num3 != 0)
		{
			AltimeterUpDownBaseZ = val.Z;
		}
		if (UpDownState != num3)
		{
			UpDownState = num3;
			switch (num3)
			{
			case 1:
				SwitchAnimation(EAnimSwitchGroupType.AltimeterUpDown, active: true);
				break;
			case -1:
				SwitchAnimation(EAnimSwitchGroupType.AltimeterUpDown, active: false);
				break;
			default:
				StopSwitchAnimation(EAnimSwitchGroupType.AltimeterUpDown);
				PlayTweenAnim(54);
				break;
			}
		}
	}

	public void RefreshInAir()
	{
		SwitchAnimation(EAnimSwitchGroupType.AltimeterInOut, AirNodeVisible && !IsBackgroundEnduranceMute);
	}

	private void RefreshAltimeterAnim()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		float num = (float)Math.Round(AltimeterZ) % AltimeterScaleSpeed / AltimeterScaleSpeed;
		if (!((double)Math.Abs(ValueSliderY - num) < 0.001))
		{
			ValueSliderY = num;
			((UUIBatchGeometryRenderable)TexAltimeterScale).SetCustomMaterialScalarParameter(NameSliderY, num);
		}
	}

	private void RefreshHorizonAnim()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		float num = CameraController.Instance.MainModel.CameraRotator.Yaw % HorizonScaleSpeed / HorizonScaleSpeed;
		if (!((double)Math.Abs(ValueSliderX - num) < 0.001))
		{
			ValueSliderX = num;
			((UUIBatchGeometryRenderable)TexHorizonScaleL).SetCustomMaterialScalarParameter(NameSliderX, num);
			((UUIBatchGeometryRenderable)TexHorizonScaleR).SetCustomMaterialScalarParameter(NameSliderX, num);
		}
	}

	private void RefreshLowHP()
	{
		UUINiagara? uiNiagara = GetUiNiagara(73);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(IsLowHp && Data.RoleId != 0 && Data.ShouldHudVisible && Data.IsForeground);
		}
	}

	public void SetHpPercent(float percent)
	{
		HpPercent = percent;
		bool flag = percent <= LowHpLimit;
		if (IsLowHp != flag)
		{
			IsLowHp = flag;
			RefreshLowHP();
		}
	}

	public override void OnRefreshVisible()
	{
		TargetVisible = (Data.RoleId != 0 && Data.ShouldHudVisible) || (IsBackgroundEnduranceShowing && !HideEndurance);
	}

	public void RefreshCrossVisible()
	{
		UUIItem? item = GetItem(28);
		if (item != null)
		{
			item.SetUIActive(CrosshairVisible && !IsBackgroundEnduranceMute);
		}
		SwitchAnimation(EAnimSwitchGroupType.BoresightInOut, CrosshairVisible && !IsBackgroundEnduranceMute);
	}

	private static double NormalizeFocusDegree(double angle)
	{
		double num = angle % 360.0;
		if (num > 180.0)
		{
			num -= 360.0;
		}
		else if (num <= -180.0)
		{
			num += 360.0;
		}
		return num;
	}

	private float FilterFocusOffsetDeadZone(float target, float stableValue)
	{
		float focusVelocityOffsetDeadZone = FocusVelocityOffsetDeadZone;
		if (focusVelocityOffsetDeadZone <= 0f)
		{
			return target;
		}
		float num = target - stableValue;
		if (num > focusVelocityOffsetDeadZone)
		{
			return target - focusVelocityOffsetDeadZone;
		}
		if (num < 0f - focusVelocityOffsetDeadZone)
		{
			return target + focusVelocityOffsetDeadZone;
		}
		return stableValue;
	}

	public void TickFocusVelocityOffset(float delta)
	{
		float target = 0f;
		float target2 = 0f;
		bool flag = false;
		if (MoveState == EMechaMoveState.FocusFly)
		{
			CharacterActorComponent characterActorComponent = CustomData?.ActorComponent;
			Vector val = characterActorComponent?.SafeActorVelocityProxy;
			if (characterActorComponent != null && val != null && val.SizeSquared() > 1.0)
			{
				flag = true;
				Rotator cameraRotator = CameraController.Instance.MainModel.CameraRotator;
				double x = characterActorComponent.ActorForwardProxy.X;
				double y = characterActorComponent.ActorForwardProxy.Y;
				double z = characterActorComponent.ActorForwardProxy.Z;
				double num = Math.Sqrt(x * x + y * y);
				if (num > 1E-08)
				{
					target = (float)(Math.Clamp(NormalizeFocusDegree(Math.Atan2(y, x) * 57.295780181884766 - (double)cameraRotator.Yaw) / (double)FocusVelocityMaxDegreeYaw, -1.0, 1.0) * (double)FocusVelocityMaxOffsetX);
				}
				target2 = (float)(Math.Clamp(NormalizeFocusDegree(Math.Atan2(z, num) * 57.295780181884766 - (double)cameraRotator.Pitch) / (double)FocusVelocityMaxDegreePitch, -1.0, 1.0) * (double)FocusVelocityMaxOffsetY * -1.0);
			}
		}
		if (flag)
		{
			FocusOffsetStableTargetX = FilterFocusOffsetDeadZone(target, FocusOffsetStableTargetX);
			FocusOffsetStableTargetY = FilterFocusOffsetDeadZone(target2, FocusOffsetStableTargetY);
		}
		else
		{
			FocusOffsetStableTargetX = 0f;
			FocusOffsetStableTargetY = 0f;
		}
		float num2 = delta * 0.001f;
		FocusOffsetCurrentX = (float)MathUtils.Instance.InterpTo((double)FocusOffsetCurrentX, (double)FocusOffsetStableTargetX, (double)num2, (double)FocusVelocityOffsetInterpSpeed);
		FocusOffsetCurrentY = (float)MathUtils.Instance.InterpTo((double)FocusOffsetCurrentY, (double)FocusOffsetStableTargetY, (double)num2, (double)FocusVelocityOffsetInterpSpeed);
		if (Math.Abs(FocusOffsetStableTargetX - FocusOffsetCurrentX) < 0.2f)
		{
			FocusOffsetCurrentX = FocusOffsetStableTargetX;
		}
		if (Math.Abs(FocusOffsetStableTargetY - FocusOffsetCurrentY) < 0.2f)
		{
			FocusOffsetCurrentY = FocusOffsetStableTargetY;
		}
		if (Math.Abs(FocusOffsetCurrentX - FocusOffsetAppliedX) >= 0.2f)
		{
			FocusOffsetAppliedX = FocusOffsetCurrentX;
			UUIItem? pnlDirItem = PnlDirItem;
			if (pnlDirItem != null)
			{
				pnlDirItem.SetAnchorOffsetX(PnlDirOriginOffsetX + FocusOffsetAppliedX);
			}
		}
		if (Math.Abs(FocusOffsetCurrentY - FocusOffsetAppliedY) >= 0.2f)
		{
			FocusOffsetAppliedY = FocusOffsetCurrentY;
			UUIItem? pnlDirItem2 = PnlDirItem;
			if (pnlDirItem2 != null)
			{
				pnlDirItem2.SetAnchorOffsetY(PnlDirOriginOffsetY + FocusOffsetAppliedY);
			}
		}
	}

	private void ResetFocusVelocityOffset(bool applyToUi = true)
	{
		FocusOffsetStableTargetX = 0f;
		FocusOffsetStableTargetY = 0f;
		FocusOffsetCurrentX = 0f;
		FocusOffsetCurrentY = 0f;
		FocusOffsetAppliedX = 0f;
		FocusOffsetAppliedY = 0f;
		if (applyToUi)
		{
			UUIItem? pnlDirItem = PnlDirItem;
			if (pnlDirItem != null)
			{
				pnlDirItem.SetAnchorOffsetX(PnlDirOriginOffsetX);
			}
			UUIItem? pnlDirItem2 = PnlDirItem;
			if (pnlDirItem2 != null)
			{
				pnlDirItem2.SetAnchorOffsetY(PnlDirOriginOffsetY);
			}
		}
	}

	private void StartProgressInternal(float percent, string title)
	{
		NormalMechaHudUnitData? data = Data;
		if (data != null && data.IsLevelDSubtitleShowing)
		{
			LongPressProgressCurrentAlpha = LongPressProgressTargetAlpha;
		}
		if (string.IsNullOrEmpty(title))
		{
			UUIText? text = GetText(9);
			if (text != null)
			{
				text.SetText("", true);
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(9), title);
		}
		UUISprite? sprite = GetSprite(7);
		if (sprite != null)
		{
			sprite.SetFillAmount(percent);
		}
		UUISprite? sprite2 = GetSprite(8);
		if (sprite2 != null)
		{
			sprite2.SetFillAmount(percent);
		}
		UUIItem? item = GetItem(27);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		RefreshLongPressProgressAlphaTarget();
		ApplyLongPressProgressAlpha();
	}

	private void StopProgressInternal()
	{
		IsWaitingProgressDoneOut = false;
		UUIText? text = GetText(9);
		if (text != null)
		{
			text.SetText("", true);
		}
		UUISprite? sprite = GetSprite(7);
		if (sprite != null)
		{
			sprite.SetFillAmount(0f);
		}
		UUISprite? sprite2 = GetSprite(8);
		if (sprite2 != null)
		{
			sprite2.SetFillAmount(0f);
		}
		UUIItem? item = GetItem(27);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		RefreshLongPressProgressAlphaTarget();
	}

	private void StartProgressWithDelay(float percent, string title)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected Obj, but got Unknown
		PendingLongPressProgressPercent = percent;
		PendingLongPressProgressTitle = title;
		TimerHandle? longPressProgressShowDelayTimer = LongPressProgressShowDelayTimer;
		if (longPressProgressShowDelayTimer != null && longPressProgressShowDelayTimer.Valid())
		{
			return;
		}
		if (LongPressProgressShowDelay <= 0f)
		{
			ShowPendingLongPressProgress();
			return;
		}
		LongPressProgressShowDelayTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			ShowPendingLongPressProgress();
		}), LongPressProgressShowDelay * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f);
		if (LongPressProgressShowDelayTimer == null)
		{
			ShowPendingLongPressProgress();
		}
	}

	private void ShowPendingLongPressProgress()
	{
		LongPressProgressShowDelayTimer = null;
		if (LongPressProgressActive && !LongPressProgressVisible)
		{
			LongPressProgressVisible = true;
			StartProgressInternal(PendingLongPressProgressPercent, PendingLongPressProgressTitle);
		}
	}

	private void ClearLongPressProgressShowDelayTimer()
	{
		TimerHandle? longPressProgressShowDelayTimer = LongPressProgressShowDelayTimer;
		if (longPressProgressShowDelayTimer != null && longPressProgressShowDelayTimer.Valid())
		{
			TimerSystem.Instance.Remove(LongPressProgressShowDelayTimer);
		}
		LongPressProgressShowDelayTimer = null;
	}

	private void UpdateProgressInternal(float percent)
	{
		UUISprite? sprite = GetSprite(7);
		if (sprite != null)
		{
			sprite.SetFillAmount(percent);
		}
		UUISprite? sprite2 = GetSprite(8);
		if (sprite2 != null)
		{
			sprite2.SetFillAmount(percent);
		}
	}

	private void ProgressDoneInternal()
	{
		PlayTweenAnim(63);
	}

	private void RegisterProgressDoneCompleteCallback()
	{
		if (TweenAnimMap != null && TweenAnimMap.TryGetValue(63, out ULGUIPlayTweenComponent[] value) && value.Length != 0)
		{
			ProgressDonePlayTween = value[0].GetPlayTween();
			if (ProgressDonePlayTween != null)
			{
				ProgressDoneEndDelegate = DelegateUtils.ToManualReleaseDelegate<FLGUIPlayTweenCompleteDynamicDelegate>((Delegate)new Action(OnProgressDoneComplete));
				ProgressDoneEndDelegateWrapper = ProgressDonePlayTween.RegisterOnComplete(ref ProgressDoneEndDelegate);
			}
		}
	}

	private void UnregisterProgressDoneCompleteCallback()
	{
		if (ProgressDonePlayTween != null && (UnrealScriptStructProxy)(object)ProgressDoneEndDelegateWrapper != (UnrealScriptStructProxy)null)
		{
			ProgressDonePlayTween.UnregisterOnComplete(ref ProgressDoneEndDelegateWrapper);
			ProgressDoneEndDelegateWrapper = null;
		}
		if (ProgressDoneEndDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action(OnProgressDoneComplete));
			ProgressDoneEndDelegate = null;
		}
		ProgressDonePlayTween = null;
	}

	private void OnProgressDoneComplete()
	{
		if (IsWaitingProgressDoneOut)
		{
			StopProgressInternal();
		}
	}

	private void RefreshLongPressProgressAlphaTarget()
	{
		NormalMechaHudUnitData? data = Data;
		float num = ((data != null && data.IsLevelDSubtitleShowing) ? 0.3f : 1f);
		LongPressProgressTargetAlpha = (LongPressProgressVisible ? num : 0f);
	}

	private void ResetLongPressProgressAlpha(bool immediately = false)
	{
		LongPressProgressTargetAlpha = (LongPressProgressVisible ? 1f : 0f);
		if (immediately)
		{
			LongPressProgressCurrentAlpha = LongPressProgressTargetAlpha;
			ApplyLongPressProgressAlpha();
		}
	}

	private void TickLongPressProgressAlpha(float delta)
	{
		if (Math.Abs(LongPressProgressCurrentAlpha - LongPressProgressTargetAlpha) <= 0.001f)
		{
			if (LongPressProgressVisible)
			{
				ApplyLongPressProgressAlpha();
			}
			return;
		}
		float num = 3.5f * delta;
		if (LongPressProgressCurrentAlpha < LongPressProgressTargetAlpha)
		{
			LongPressProgressCurrentAlpha = Math.Min(LongPressProgressCurrentAlpha + num, LongPressProgressTargetAlpha);
		}
		else
		{
			LongPressProgressCurrentAlpha = Math.Max(LongPressProgressCurrentAlpha - num, LongPressProgressTargetAlpha);
		}
		ApplyLongPressProgressAlpha();
	}

	private void ApplyLongPressProgressAlpha()
	{
		UUIItem? item = GetItem(27);
		if (item != null)
		{
			item.SetAlpha(LongPressProgressCurrentAlpha);
		}
	}

	public void ShowLongPressProgress(float percent, string? barText)
	{
		IsWaitingProgressDoneOut = false;
		LongPressProgressActive = true;
		string text = barText ?? "";
		if (LongPressProgressVisible)
		{
			PendingLongPressProgressPercent = percent;
			PendingLongPressProgressTitle = text;
			StartProgressInternal(percent, text);
		}
		else
		{
			StartProgressWithDelay(percent, text);
		}
	}

	public void RefreshLongPressProgress(float percent)
	{
		if (LongPressProgressActive)
		{
			PendingLongPressProgressPercent = percent;
			if (LongPressProgressVisible)
			{
				UpdateProgressInternal(percent);
			}
		}
	}

	public void FinishLongPressProgress()
	{
		if (!LongPressProgressActive)
		{
			return;
		}
		LongPressProgressActive = false;
		ClearLongPressProgressShowDelayTimer();
		if (LongPressProgressVisible)
		{
			LongPressProgressVisible = false;
			UpdateProgressInternal(1f);
			IsWaitingProgressDoneOut = true;
			ProgressDoneInternal();
			if ((UnrealScriptStructProxy)(object)ProgressDoneEndDelegateWrapper == (UnrealScriptStructProxy)null)
			{
				StopProgressInternal();
			}
		}
	}

	public void BreakLongPressProgress()
	{
		if (LongPressProgressActive)
		{
			LongPressProgressActive = false;
			ClearLongPressProgressShowDelayTimer();
			if (LongPressProgressVisible)
			{
				LongPressProgressVisible = false;
				StopProgressInternal();
			}
		}
	}

	private void SwitchAnimation(EAnimSwitchGroupType aniGroupType, bool active)
	{
		if (!AnimSwitchMap.ContainsKey(aniGroupType) || (AnimSwitchStateMap.ContainsKey(aniGroupType) && AnimSwitchStateMap[aniGroupType] == active))
		{
			return;
		}
		(List<EChildType>, List<EChildType>) tuple = AnimSwitchMap[aniGroupType];
		if (active)
		{
			foreach (EChildType item in tuple.Item2)
			{
				StopTweenAnim((int)item);
			}
			foreach (EChildType item2 in tuple.Item1)
			{
				PlayTweenAnim((int)item2);
			}
		}
		else
		{
			foreach (EChildType item3 in tuple.Item1)
			{
				StopTweenAnim((int)item3);
			}
			foreach (EChildType item4 in tuple.Item2)
			{
				PlayTweenAnim((int)item4);
			}
		}
		AnimSwitchStateMap[aniGroupType] = active;
	}

	private void StopSwitchAnimation(EAnimSwitchGroupType aniGroupType)
	{
		if (!AnimSwitchMap.ContainsKey(aniGroupType))
		{
			return;
		}
		(List<EChildType>, List<EChildType>) tuple = AnimSwitchMap[aniGroupType];
		foreach (EChildType item in tuple.Item2)
		{
			StopTweenAnim((int)item);
		}
		foreach (EChildType item2 in tuple.Item1)
		{
			StopTweenAnim((int)item2);
		}
		AnimSwitchStateMap.Remove(aniGroupType);
	}

	protected new void PlayTweenAnim(int componentType)
	{
		base.PlayTweenAnim(componentType);
	}

	protected new void StopTweenAnim(int componentType)
	{
		if (NeedForceCompleteAnim.Contains((EChildType)componentType))
		{
			ForceCompleteTweenAnim(componentType);
		}
		else
		{
			base.StopTweenAnim(componentType);
		}
	}

	protected new void ForceCompleteTweenAnim(int componentType)
	{
		base.ForceCompleteTweenAnim(componentType);
	}

	public void RefreshCommunicateNodeVisible()
	{
		UUIItem? item = GetItem(24);
		if (item != null)
		{
			item.SetUIActive(CommunicateInfoVisible == true);
		}
	}

	public UUIItem? GetCommunicateBoxContainer()
	{
		return GetItem(24);
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		if (!IsBackgroundEnduranceShowing)
		{
			EmitMechaHudShowEvent();
		}
	}

	protected override void OnBeforeHide()
	{
		BreakLongPressProgress();
		ResetLongPressProgressAlpha(immediately: true);
		EmitMechaHudHideEvent();
		base.OnBeforeHide();
	}

	protected override void OnAfterShow()
	{
		base.OnAfterShow();
		RefreshEnduranceProgress();
		RefreshLowHP();
	}

	private void EmitMechaHudShowEvent()
	{
		if (!IsMechaHudShowEventEmitted)
		{
			IsMechaHudShowEventEmitted = true;
			EventSystem.Instance.Emit(EEventName.BeforeMechaHudShow);
		}
	}

	private void EmitMechaHudHideEvent()
	{
		if (IsMechaHudShowEventEmitted)
		{
			IsMechaHudShowEventEmitted = false;
			EventSystem.Instance.Emit(EEventName.BeforeMechaHudHide);
		}
	}

	public MechaMainHudUnit()
	{
		//IL_08b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0904: Expected Obj, but got Unknown
		Dictionary<EAnimSwitchGroupType, (List<EChildType>, List<EChildType>)> dictionary = new Dictionary<EAnimSwitchGroupType, (List<EChildType>, List<EChildType>)>();
		int num = 5;
		List<EChildType> list = new List<EChildType>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<EChildType> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = EChildType.ExpReset1;
		num2++;
		span[num2] = EChildType.ExpReset2;
		num2++;
		span[num2] = EChildType.ExpInSub1;
		num2++;
		span[num2] = EChildType.ExpInSub2;
		span[num2 + 1] = EChildType.ExpInSub3;
		num2 = 2;
		List<EChildType> list2 = new List<EChildType>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		span = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span[num] = EChildType.ExpOutSub1;
		span[num + 1] = EChildType.ExpOutSub2;
		dictionary.Add(EAnimSwitchGroupType.StartExplore, (list, list2));
		num = 5;
		List<EChildType> list3 = new List<EChildType>(num);
		CollectionsMarshal.SetCount(list3, num);
		span = CollectionsMarshal.AsSpan(list3);
		num2 = 0;
		span[num2] = EChildType.AnnReset1;
		num2++;
		span[num2] = EChildType.AnnReset2;
		num2++;
		span[num2] = EChildType.AnnInSub1;
		num2++;
		span[num2] = EChildType.AnnInSub2;
		span[num2 + 1] = EChildType.AnnInSub3;
		num2 = 2;
		List<EChildType> list4 = new List<EChildType>(num2);
		CollectionsMarshal.SetCount(list4, num2);
		span = CollectionsMarshal.AsSpan(list4);
		num = 0;
		span[num] = EChildType.AnnOutSub1;
		span[num + 1] = EChildType.AnnOutSub2;
		dictionary.Add(EAnimSwitchGroupType.StartAnnihilate, (list3, list4));
		num = 3;
		List<EChildType> list5 = new List<EChildType>(num);
		CollectionsMarshal.SetCount(list5, num);
		span = CollectionsMarshal.AsSpan(list5);
		num2 = 0;
		span[num2] = EChildType.Exp2AnnSub1;
		num2++;
		span[num2] = EChildType.Exp2AnnSub2;
		span[num2 + 1] = EChildType.Exp2AnnSub3;
		num2 = 3;
		List<EChildType> list6 = new List<EChildType>(num2);
		CollectionsMarshal.SetCount(list6, num2);
		span = CollectionsMarshal.AsSpan(list6);
		num = 0;
		span[num] = EChildType.Ann2ExpSub1;
		num++;
		span[num] = EChildType.Ann2ExpSub2;
		span[num + 1] = EChildType.Ann2ExpSub3;
		dictionary.Add(EAnimSwitchGroupType.SwitchMode, (list5, list6));
		num = 1;
		List<EChildType> list7 = new List<EChildType>(num);
		CollectionsMarshal.SetCount(list7, num);
		CollectionsMarshal.AsSpan(list7)[0] = EChildType.AniBorderIn;
		num2 = 1;
		List<EChildType> list8 = new List<EChildType>(num2);
		CollectionsMarshal.SetCount(list8, num2);
		CollectionsMarshal.AsSpan(list8)[0] = EChildType.AniBorderOut;
		dictionary.Add(EAnimSwitchGroupType.BorderInOut, (list7, list8));
		num = 2;
		List<EChildType> list9 = new List<EChildType>(num);
		CollectionsMarshal.SetCount(list9, num);
		span = CollectionsMarshal.AsSpan(list9);
		num2 = 0;
		span[num2] = EChildType.EngageSub1;
		span[num2 + 1] = EChildType.EngageSub2;
		num2 = 2;
		List<EChildType> list10 = new List<EChildType>(num2);
		CollectionsMarshal.SetCount(list10, num2);
		span = CollectionsMarshal.AsSpan(list10);
		num = 0;
		span[num] = EChildType.DisEngageSub1;
		span[num + 1] = EChildType.DisEngageSub2;
		dictionary.Add(EAnimSwitchGroupType.EngageInOut, (list9, list10));
		num = 2;
		List<EChildType> list11 = new List<EChildType>(num);
		CollectionsMarshal.SetCount(list11, num);
		span = CollectionsMarshal.AsSpan(list11);
		num2 = 0;
		span[num2] = EChildType.StateReset;
		span[num2 + 1] = EChildType.AniStatusIn;
		num2 = 1;
		List<EChildType> list12 = new List<EChildType>(num2);
		CollectionsMarshal.SetCount(list12, num2);
		CollectionsMarshal.AsSpan(list12)[0] = EChildType.AniStatusOut;
		dictionary.Add(EAnimSwitchGroupType.StatusBarInOut, (list11, list12));
		num = 1;
		List<EChildType> list13 = new List<EChildType>(num);
		CollectionsMarshal.SetCount(list13, num);
		CollectionsMarshal.AsSpan(list13)[0] = EChildType.AniFlightIn;
		num2 = 1;
		List<EChildType> list14 = new List<EChildType>(num2);
		CollectionsMarshal.SetCount(list14, num2);
		CollectionsMarshal.AsSpan(list14)[0] = EChildType.AniFlightOut;
		dictionary.Add(EAnimSwitchGroupType.FlightInOut, (list13, list14));
		num = 1;
		List<EChildType> list15 = new List<EChildType>(num);
		CollectionsMarshal.SetCount(list15, num);
		CollectionsMarshal.AsSpan(list15)[0] = EChildType.AniSprintIn;
		num2 = 1;
		List<EChildType> list16 = new List<EChildType>(num2);
		CollectionsMarshal.SetCount(list16, num2);
		CollectionsMarshal.AsSpan(list16)[0] = EChildType.AniSprintOut;
		dictionary.Add(EAnimSwitchGroupType.SprintInOut, (list15, list16));
		num = 1;
		List<EChildType> list17 = new List<EChildType>(num);
		CollectionsMarshal.SetCount(list17, num);
		CollectionsMarshal.AsSpan(list17)[0] = EChildType.AniWarningIn;
		num2 = 1;
		List<EChildType> list18 = new List<EChildType>(num2);
		CollectionsMarshal.SetCount(list18, num2);
		CollectionsMarshal.AsSpan(list18)[0] = EChildType.AniWarningOut;
		dictionary.Add(EAnimSwitchGroupType.WarningInOut, (list17, list18));
		num = 1;
		List<EChildType> list19 = new List<EChildType>(num);
		CollectionsMarshal.SetCount(list19, num);
		CollectionsMarshal.AsSpan(list19)[0] = EChildType.AniAltimeterIn;
		num2 = 1;
		List<EChildType> list20 = new List<EChildType>(num2);
		CollectionsMarshal.SetCount(list20, num2);
		CollectionsMarshal.AsSpan(list20)[0] = EChildType.AniAltimeterOut;
		dictionary.Add(EAnimSwitchGroupType.AltimeterInOut, (list19, list20));
		num = 1;
		List<EChildType> list21 = new List<EChildType>(num);
		CollectionsMarshal.SetCount(list21, num);
		CollectionsMarshal.AsSpan(list21)[0] = EChildType.AniAltimeterUp;
		num2 = 1;
		List<EChildType> list22 = new List<EChildType>(num2);
		CollectionsMarshal.SetCount(list22, num2);
		CollectionsMarshal.AsSpan(list22)[0] = EChildType.AniAltimeterDown;
		dictionary.Add(EAnimSwitchGroupType.AltimeterUpDown, (list21, list22));
		num = 1;
		List<EChildType> list23 = new List<EChildType>(num);
		CollectionsMarshal.SetCount(list23, num);
		CollectionsMarshal.AsSpan(list23)[0] = EChildType.AniProgressIn;
		num2 = 1;
		List<EChildType> list24 = new List<EChildType>(num2);
		CollectionsMarshal.SetCount(list24, num2);
		CollectionsMarshal.AsSpan(list24)[0] = EChildType.AniProgressOut;
		dictionary.Add(EAnimSwitchGroupType.ProgressInOut, (list23, list24));
		num = 1;
		List<EChildType> list25 = new List<EChildType>(num);
		CollectionsMarshal.SetCount(list25, num);
		CollectionsMarshal.AsSpan(list25)[0] = EChildType.AniEnduranceIn;
		num2 = 1;
		List<EChildType> list26 = new List<EChildType>(num2);
		CollectionsMarshal.SetCount(list26, num2);
		CollectionsMarshal.AsSpan(list26)[0] = EChildType.AniEnduranceOut;
		dictionary.Add(EAnimSwitchGroupType.EnduranceInOut, (list25, list26));
		num = 1;
		List<EChildType> list27 = new List<EChildType>(num);
		CollectionsMarshal.SetCount(list27, num);
		CollectionsMarshal.AsSpan(list27)[0] = EChildType.AniExhaustIn;
		num2 = 1;
		List<EChildType> list28 = new List<EChildType>(num2);
		CollectionsMarshal.SetCount(list28, num2);
		CollectionsMarshal.AsSpan(list28)[0] = EChildType.AniExhaustOut;
		dictionary.Add(EAnimSwitchGroupType.ExhaustInOut, (list27, list28));
		num = 1;
		List<EChildType> list29 = new List<EChildType>(num);
		CollectionsMarshal.SetCount(list29, num);
		CollectionsMarshal.AsSpan(list29)[0] = EChildType.AniBoresightIn;
		num2 = 1;
		List<EChildType> list30 = new List<EChildType>(num2);
		CollectionsMarshal.SetCount(list30, num2);
		CollectionsMarshal.AsSpan(list30)[0] = EChildType.AniBoresightOut;
		dictionary.Add(EAnimSwitchGroupType.BoresightInOut, (list29, list30));
		num = 3;
		List<EChildType> list31 = new List<EChildType>(num);
		CollectionsMarshal.SetCount(list31, num);
		span = CollectionsMarshal.AsSpan(list31);
		num2 = 0;
		span[num2] = EChildType.AvoidInSub1;
		num2++;
		span[num2] = EChildType.ExpInSub2;
		span[num2 + 1] = EChildType.ExpInSub3;
		num2 = 1;
		List<EChildType> list32 = new List<EChildType>(num2);
		CollectionsMarshal.SetCount(list32, num2);
		CollectionsMarshal.AsSpan(list32)[0] = EChildType.AniAvoidOut;
		dictionary.Add(EAnimSwitchGroupType.AvoidInOut, (list31, list32));
		num = 2;
		List<EChildType> list33 = new List<EChildType>(num);
		CollectionsMarshal.SetCount(list33, num);
		span = CollectionsMarshal.AsSpan(list33);
		num2 = 0;
		span[num2] = EChildType.PilotReset;
		span[num2 + 1] = EChildType.AniPilotIn;
		num2 = 1;
		List<EChildType> list34 = new List<EChildType>(num2);
		CollectionsMarshal.SetCount(list34, num2);
		CollectionsMarshal.AsSpan(list34)[0] = EChildType.AniPilotOut;
		dictionary.Add(EAnimSwitchGroupType.PilotInOut, (list33, list34));
		num = 1;
		List<EChildType> list35 = new List<EChildType>(num);
		CollectionsMarshal.SetCount(list35, num);
		CollectionsMarshal.AsSpan(list35)[0] = EChildType.AniMuteOn;
		num2 = 1;
		List<EChildType> list36 = new List<EChildType>(num2);
		CollectionsMarshal.SetCount(list36, num2);
		CollectionsMarshal.AsSpan(list36)[0] = EChildType.AniMuteOff;
		dictionary.Add(EAnimSwitchGroupType.MuteInOut, (list35, list36));
		num = 1;
		List<EChildType> list37 = new List<EChildType>(num);
		CollectionsMarshal.SetCount(list37, num);
		CollectionsMarshal.AsSpan(list37)[0] = EChildType.AniInfiniteIn;
		num2 = 1;
		List<EChildType> list38 = new List<EChildType>(num2);
		CollectionsMarshal.SetCount(list38, num2);
		CollectionsMarshal.AsSpan(list38)[0] = EChildType.AniInfiniteOut;
		dictionary.Add(EAnimSwitchGroupType.InfiniteInOut, (list37, list38));
		AnimSwitchMap = dictionary;
		NeedForceCompleteAnim = new HashSet<EChildType>
		{
			EChildType.AniPilotIn,
			EChildType.AniPilotOut,
			EChildType.AniStatusIn,
			EChildType.AniStatusOut,
			EChildType.AniAltimeterIn,
			EChildType.AniAltimeterOut
		};
		AnimSwitchStateMap = new Dictionary<EAnimSwitchGroupType, bool>();
		EnduranceMachine = new SpecialEnergyBarPercentMachinePro();
		HpPercent = 1f;
		PitchUpMin = 10f;
		PitchUpMax = 30f;
		PitchDownMin = -40f;
		PitchDownMax = -20f;
		HorizonScaleSpeed = 90f;
		AltimeterScaleSpeed = 100f;
		MaxPitch = 15f;
		MaxRoll = 15f;
		LongPressProgressShowDelay = 0.2f;
		LowEnduranceLimit = 0.2f;
		LowHpLimit = 0.2f;
		FocusVelocityMaxDegreeYaw = 45f;
		FocusVelocityMaxDegreePitch = 30f;
		FocusVelocityMaxOffsetX = 300f;
		FocusVelocityMaxOffsetY = 200f;
		FocusVelocityOffsetDeadZone = 8f;
		FocusVelocityOffsetInterpSpeed = 8f;
		AnchorItemList = new List<UUIItem>();
		KeyItemList = new List<InputMultiKeyItem>();
		AnchorRotation = Rotator.Create(0f, 0f, 0f);
		NameSliderX = FNameUtil.GetDynamicFName("SliderX").Value;
		NameSliderY = FNameUtil.GetDynamicFName("SliderY").Value;
		RotateMachine = new AiMiSiHudUnitRotateMachine();
		TempFVector = new FVector(1f, 1f, 1f);
		tempVector2D = new Vector2D();
		PendingLongPressProgressTitle = "";
		base._002Ector();
	}
}
