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
		ScaleRight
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
		PilotInOut
	}

	private enum EMechaMode
	{
		Explore,
		Annihilate
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitKeyItem_003Ed__94 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitKeyItem_003Ed__94>(ref val2, ref this);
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
	private struct _003COnBeforeHideAsync_003Ed__90 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaMainHudUnit _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Expected Obj, but got Unknown
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Expected Obj, but got Unknown
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaMainHudUnit mechaMainHudUnit = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					mechaMainHudUnit.Promise = new CustomPromise();
					mechaMainHudUnit.CloseTimer = TimerSystem.Instance.Delay((TTimerAction)mechaMainHudUnit.OnCloseAnimTimerEnd, 100f, (Stat)null, (string)null, true, 1f);
					UniTask promise = mechaMainHudUnit.Promise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__90>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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
	private struct _003COnBeforeStartAsync_003Ed__86 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaMainHudUnit _003C_003E4__this;

		private UUIItem _003CkeyNode2_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_00c1;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0128;
				}
				UUIItem item = mechaMainHudUnit.GetItem(10);
				_003CkeyNode2_003E5__2 = mechaMainHudUnit.GetItem(11);
				UniTask val2;
				if (item != null && _003CkeyNode2_003E5__2 != null)
				{
					if (!Info.Instance.IsInTouch() && !mechaMainHudUnit.IsInitKey)
					{
						mechaMainHudUnit.IsInitKey = true;
						val2 = mechaMainHudUnit.InitKeyItem(item, "跳跃");
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__86>(ref val, ref this);
							return;
						}
						goto IL_00c1;
					}
					goto IL_012f;
				}
				goto end_IL_000e;
				IL_012f:
				mechaMainHudUnit.EnduranceMachine.Init(1f);
				goto end_IL_000e;
				IL_00c1:
				val.GetResult();
				val2 = mechaMainHudUnit.InitKeyItem(_003CkeyNode2_003E5__2, "下降");
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__86>(ref val, ref this);
					return;
				}
				goto IL_0128;
				IL_0128:
				val.GetResult();
				goto IL_012f;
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

	private const int CLOSE_ANIM_TIME = 100;

	private const float LOW_HP_PERCENT = 0.2f;

	private const float LOW_ENDURANCE_PERCENT = 0.2f;

	private Dictionary<EAnimSwitchGroupType, (EChildType OnAnim, EChildType OffAnim)> AnimSwitchMap = new Dictionary<EAnimSwitchGroupType, (EChildType, EChildType)>
	{
		{
			EAnimSwitchGroupType.StartExplore,
			(EChildType.AniExploreIn, EChildType.AniExploreOut)
		},
		{
			EAnimSwitchGroupType.StartAnnihilate,
			(EChildType.AniAnnihilateIn, EChildType.AniAnnihilateOut)
		},
		{
			EAnimSwitchGroupType.SwitchMode,
			(EChildType.AniExplore2Annihilate, EChildType.AniAnnihilate2Explore)
		},
		{
			EAnimSwitchGroupType.BorderInOut,
			(EChildType.AniBorderIn, EChildType.AniBorderOut)
		},
		{
			EAnimSwitchGroupType.EngageInOut,
			(EChildType.AniEngage, EChildType.AniDisEngage)
		},
		{
			EAnimSwitchGroupType.StatusBarInOut,
			(EChildType.AniStatusIn, EChildType.AniStatusOut)
		},
		{
			EAnimSwitchGroupType.FlightInOut,
			(EChildType.AniFlightIn, EChildType.AniFlightOut)
		},
		{
			EAnimSwitchGroupType.SprintInOut,
			(EChildType.AniSprintIn, EChildType.AniSprintOut)
		},
		{
			EAnimSwitchGroupType.WarningInOut,
			(EChildType.AniWarningIn, EChildType.AniWarningOut)
		},
		{
			EAnimSwitchGroupType.AltimeterInOut,
			(EChildType.AniAltimeterIn, EChildType.AniAltimeterOut)
		},
		{
			EAnimSwitchGroupType.AltimeterUpDown,
			(EChildType.AniAltimeterUp, EChildType.AniAltimeterDown)
		},
		{
			EAnimSwitchGroupType.ProgressInOut,
			(EChildType.AniProgressIn, EChildType.AniProgressOut)
		},
		{
			EAnimSwitchGroupType.EnduranceInOut,
			(EChildType.AniEnduranceIn, EChildType.AniEnduranceOut)
		},
		{
			EAnimSwitchGroupType.ExhaustInOut,
			(EChildType.AniExhaustIn, EChildType.AniExhaustOut)
		},
		{
			EAnimSwitchGroupType.BoresightInOut,
			(EChildType.AniBoresightIn, EChildType.AniBoresightOut)
		},
		{
			EAnimSwitchGroupType.AvoidInOut,
			(EChildType.AniAvoidIn, EChildType.AniAvoidOut)
		},
		{
			EAnimSwitchGroupType.PilotInOut,
			(EChildType.AniPilotIn, EChildType.AniPilotOut)
		}
	};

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

	private Dictionary<EAnimSwitchGroupType, bool> AnimSwitchStateMap = new Dictionary<EAnimSwitchGroupType, bool>();

	private EMechaMode CurMode;

	private EMechaMoveState MoveState;

	private bool? MoveStateInfoVisible;

	private bool? DriverInfoVisible;

	private bool? CommunicateInfoVisible;

	private bool IsInFly;

	private bool SprintVisible;

	private bool CrosshairVisible;

	private bool AirNodeVisible;

	private bool OutNodeVisible;

	private bool LeftRightVisible;

	private bool IsInFight;

	private bool SelfVisible;

	private int DriverRoleId;

	private int RoleId;

	private SpecialEnergyBarPercentMachine EnduranceMachine = new SpecialEnergyBarPercentMachine();

	private bool EnduranceVisible;

	private bool TargetEnduranceVisible;

	private bool IsInExhaustAnim;

	private int PlayerLocationX;

	private int PlayerLocationY;

	private int PlayerLocationZ;

	private double AltimeterZ;

	private bool IsInitAltimeterZ;

	private int UpDownState;

	private bool IsLowHp;

	private bool IsInitKey;

	private bool LongPressProgressVisible;

	private float PitchUpMin = 10f;

	private float PitchUpMax = 30f;

	private float PitchDownMin = -40f;

	private float PitchDownMax = -20f;

	private float HorizonScaleSpeed = 90f;

	private float AltimeterScaleSpeed = 100f;

	private float MaxPitch = 15f;

	private float MaxRoll = 15f;

	private bool RotateAnimInFight;

	private float FocusVelocityMaxDegreeYaw = 45f;

	private float FocusVelocityMaxDegreePitch = 30f;

	private float FocusVelocityMaxOffsetX = 300f;

	private float FocusVelocityMaxOffsetY = 200f;

	private float FocusVelocityOffsetDeadZone = 8f;

	private float FocusVelocityOffsetInterpSpeed = 8f;

	private UUIItem? TopItem;

	private UUIItem? BottomItem;

	private UUIItem? PnlDirItem;

	private UUITexture? TexAltimeterScale;

	private UUITexture? TexHorizonScaleL;

	private UUITexture? TexHorizonScaleR;

	private UUITexture? EnduranceBarTexture;

	private readonly List<UUIItem> AnchorItemList = new List<UUIItem>();

	private readonly List<InputMultiKeyItem> KeyItemList = new List<InputMultiKeyItem>();

	private TimerHandle? CloseTimer;

	private CustomPromise? Promise;

	private TimerHandle? DelayHideEnduranceTimer;

	private readonly Rotator AnchorRotation = Rotator.Create(0f, 0f, 0f);

	private bool AnchorRotationDirty;

	private float ValueSliderX;

	private float ValueSliderY;

	private readonly FName NameSliderX = FNameUtil.GetDynamicFName("SliderX").Value;

	private readonly FName NameSliderY = FNameUtil.GetDynamicFName("SliderY").Value;

	private readonly AiMiSiHudUnitRotateMachine RotateMachine = new AiMiSiHudUnitRotateMachine();

	private FVector TempFVector = new FVector(1f, 1f, 1f);

	private Vector2D tempVector2D = new Vector2D();

	private float PnlDirOriginOffsetX;

	private float PnlDirOriginOffsetY;

	private float FocusOffsetStableTargetX;

	private float FocusOffsetStableTargetY;

	private float FocusOffsetCurrentX;

	private float FocusOffsetCurrentY;

	private float FocusOffsetAppliedX;

	private float FocusOffsetAppliedY;

	private MechaMainHudData? CustomData;

	private const float FOCUS_OFFSET_APPLY_EPSILON = 0.2f;

	protected override void OnRegisterComponent()
	{
		int num = 68;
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
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUITexture));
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
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__86))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__86 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__86>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitTweenAnims();
		InitNormalConfig();
		EnduranceBarTexture = GetTexture(6);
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
		EnduranceVisible = false;
		((UUIItem)EnduranceBarTexture).SetUIActive(false);
		ResetFocusVelocityOffset();
		RefreshKeyNode();
		StopProgressInternal();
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
		InitTweenAnim(64);
		InitTweenAnim(65);
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__90))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__90 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__90>(ref obj);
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
		StopTweenAnim(55);
		StopTweenAnim(56);
		base.OnBeforeDestroy();
		if (CloseTimer != null)
		{
			TimerSystem.Instance.Remove(CloseTimer);
			CloseTimer = null;
			Promise.SetResult();
			Promise = null;
		}
		StopDelayHideEnduranceTimer();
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
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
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
		item.SetUIActive(!IsInFight);
		item2.SetUIActive(!IsInFight);
		if (!IsInitKey)
		{
			IsInitKey = true;
			InitKeyItem(item, "跳跃");
			InitKeyItem(item2, "下降");
		}
	}

	[AsyncStateMachine(typeof(_003CInitKeyItem_003Ed__94))]
	private UniTask InitKeyItem(UUIItem parentItem, string actionName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitKeyItem_003Ed__94 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj.actionName = actionName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitKeyItem_003Ed__94>(ref obj);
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
		if (immediately)
		{
			EnduranceMachine.Init(progress);
		}
		else
		{
			EnduranceMachine.SetTargetPercent(progress);
		}
		RefreshEnduranceProgress();
		RefreshEnduranceVisible();
	}

	public void RefreshEnduranceProgress()
	{
		float curPercent = EnduranceMachine.GetCurPercent();
		UUITexture? enduranceBarTexture = EnduranceBarTexture;
		if (enduranceBarTexture != null)
		{
			enduranceBarTexture.SetFillAmount(EnduranceMachine.GetCurPercent());
		}
		if (curPercent < 0.2f && !IsInExhaustAnim)
		{
			SwitchAnimation(EAnimSwitchGroupType.ExhaustInOut, active: true);
			IsInExhaustAnim = true;
		}
		if (curPercent > 0.2f && IsInExhaustAnim)
		{
			SwitchAnimation(EAnimSwitchGroupType.ExhaustInOut, active: false);
			IsInExhaustAnim = false;
		}
	}

	private void RefreshEnduranceVisible()
	{
		if (SelfVisible)
		{
			if (EnduranceMachine.GetTargetPercent() < 1f)
			{
				SetEnduranceVisible(bVisible: true);
			}
			else
			{
				SetEnduranceVisible(bVisible: false);
			}
		}
		else
		{
			SetEnduranceVisible(bVisible: false, immediately: true);
		}
	}

	private void SetEnduranceVisible(bool bVisible, bool immediately = false)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected Obj, but got Unknown
		if (EnduranceVisible == bVisible && TargetEnduranceVisible == bVisible)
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
				UUITexture? enduranceBarTexture = EnduranceBarTexture;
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
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		base.Tick(delta);
		if ((!IsShowOrShowing && !IsHideOrHiding) || Data == null)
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
		NormalMechaHudUnitData? data = Data;
		EMechaMode eMechaMode = ((data == null || !data.IsExplore) ? EMechaMode.Annihilate : EMechaMode.Explore);
		EMechaMoveState moveState = Data.MoveState;
		bool inFight = Data.InFight;
		bool flag = Data.IsTPSLock || Data.IsLongPressLock;
		bool isForeground = Data.IsForeground;
		bool flag2 = moveState == EMechaMoveState.JetFly || moveState == EMechaMoveState.FocusFly;
		bool isSprint = Data.IsSprint;
		bool flag3 = moveState == EMechaMoveState.FocusFly && !flag;
		bool valueOrDefault = CustomData.IsInCommunicate == true;
		bool flag4 = !inFight && eMechaMode == EMechaMode.Explore && !flag;
		bool flag5 = !inFight && !valueOrDefault && eMechaMode == EMechaMode.Explore && !flag;
		bool flag6 = !inFight;
		bool flag7 = !flag;
		bool flag8 = isForeground && Data.InAir && Data.IsForeground;
		int driverRoleId = Data.DriverRoleId;
		int roleId = Data.RoleId;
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
			DriverRoleId = driverRoleId;
			MoveState = moveState;
			CrosshairVisible = flag3;
			MoveStateInfoVisible = flag4;
			CommunicateInfoVisible = valueOrDefault;
			DriverInfoVisible = flag5;
			LeftRightVisible = flag7;
			ForceRefreshAllInfo();
			return;
		}
		if (CurMode != eMechaMode)
		{
			CurMode = eMechaMode;
			RefreshCurMode();
		}
		if (isForeground != SelfVisible)
		{
			SelfVisible = isForeground;
			RefreshSelfVisible();
		}
		if (RoleId != roleId)
		{
			RoleId = roleId;
			RefreshRole();
		}
		if (IsInFight != inFight)
		{
			IsInFight = inFight;
			RefreshFightState();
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
		if (MoveState != moveState)
		{
			MoveState = moveState;
			RefreshMoveState();
		}
		if (flag4 != MoveStateInfoVisible)
		{
			MoveStateInfoVisible = flag4;
			RefreshMoveStateInfoVisible();
		}
		if (flag2 != IsInFly)
		{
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
			AirNodeVisible = flag8;
			RefreshInAir();
		}
		if (flag3 != CrosshairVisible)
		{
			CrosshairVisible = flag3;
			RefreshCrossVisible();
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
		RefreshOutNode(isInit: true);
		RefreshLeftRightNode(isInit: true);
		RefreshInAir(isInit: true);
		RefreshEnduranceProgress();
		RefreshEnduranceVisible();
		RefreshCrossVisible();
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
		RefreshKeyNode();
	}

	private void RefreshSelfVisible()
	{
		if (!SelfVisible)
		{
			SwitchAnimation(EAnimSwitchGroupType.StartAnnihilate, active: false);
			SwitchAnimation(EAnimSwitchGroupType.StartExplore, active: false);
			RefreshEnduranceVisible();
			return;
		}
		if (CurMode == EMechaMode.Explore)
		{
			SwitchAnimation(EAnimSwitchGroupType.StartExplore, SelfVisible);
		}
		else
		{
			SwitchAnimation(EAnimSwitchGroupType.StartAnnihilate, SelfVisible);
		}
		RefreshEnduranceVisible();
	}

	private void RefreshCurMode(bool isInit = false)
	{
		if (!isInit)
		{
			SwitchAnimation(EAnimSwitchGroupType.SwitchMode, CurMode == EMechaMode.Annihilate);
		}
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
		PlayTweenAnim(51);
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

	private void RefreshOutNode(bool isInit = false)
	{
		if (OutNodeVisible)
		{
			SwitchAnimation(EAnimSwitchGroupType.BorderInOut, active: true);
		}
		else if (!isInit)
		{
			SwitchAnimation(EAnimSwitchGroupType.BorderInOut, active: false);
		}
	}

	private void RefreshLeftRightNode(bool isInit = false)
	{
		if (LeftRightVisible)
		{
			SwitchAnimation(EAnimSwitchGroupType.AvoidInOut, active: true);
		}
		else if (!isInit)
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
		if (Data.MoveState == EMechaMoveState.JetFly || Data.MoveState == EMechaMoveState.FocusFly)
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
		double num = 0.0;
		num = ((!Data.InFight || RotateAnimInFight) ? ((double)CameraController.Instance.MainModel.CameraRotator.Yaw) : 0.0);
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
			IsInitAltimeterZ = true;
			return;
		}
		double num = val.Z - AltimeterZ;
		AltimeterZ = val.Z;
		int num2 = 0;
		if (num > 1.0)
		{
			num2 = 1;
		}
		else if (num < -1.0)
		{
			num2 = -1;
		}
		if (UpDownState != num2)
		{
			UpDownState = num2;
			switch (num2)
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

	public void RefreshInAir(bool isInit = false)
	{
		if (AirNodeVisible)
		{
			SwitchAnimation(EAnimSwitchGroupType.AltimeterInOut, active: true);
		}
		else if (!isInit)
		{
			SwitchAnimation(EAnimSwitchGroupType.AltimeterInOut, active: false);
		}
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

	public void SetHpPercent(float percent)
	{
		bool flag = percent <= 0.2f;
		if (IsLowHp != flag)
		{
			IsLowHp = flag;
			SwitchAnimation(EAnimSwitchGroupType.WarningInOut, IsLowHp);
		}
	}

	public override void OnRefreshVisible()
	{
		TargetVisible = Data.RoleId != 0 && Data.ShouldHudVisible;
	}

	public void RefreshCrossVisible()
	{
		SwitchAnimation(EAnimSwitchGroupType.BoresightInOut, CrosshairVisible);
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
		UUITexture? texture = GetTexture(7);
		if (texture != null)
		{
			texture.SetFillAmount(percent);
		}
		UUITexture? texture2 = GetTexture(8);
		if (texture2 != null)
		{
			texture2.SetFillAmount(percent);
		}
		SwitchAnimation(EAnimSwitchGroupType.ProgressInOut, active: true);
	}

	private void StopProgressInternal()
	{
		UUIText? text = GetText(9);
		if (text != null)
		{
			text.SetText("", true);
		}
		UUITexture? texture = GetTexture(7);
		if (texture != null)
		{
			texture.SetFillAmount(0f);
		}
		UUITexture? texture2 = GetTexture(8);
		if (texture2 != null)
		{
			texture2.SetFillAmount(0f);
		}
		SwitchAnimation(EAnimSwitchGroupType.ProgressInOut, active: false);
	}

	private void UpdateProgressInternal(float percent)
	{
		UUITexture? texture = GetTexture(7);
		if (texture != null)
		{
			texture.SetFillAmount(percent);
		}
		UUITexture? texture2 = GetTexture(8);
		if (texture2 != null)
		{
			texture2.SetFillAmount(percent);
		}
	}

	private void ProgressDoneInternal()
	{
		PlayTweenAnim(63);
	}

	public void ShowLongPressProgress(float percent, string? barText)
	{
		LongPressProgressVisible = true;
		StartProgressInternal(percent, barText ?? "");
	}

	public void RefreshLongPressProgress(float percent)
	{
		if (LongPressProgressVisible)
		{
			UpdateProgressInternal(percent);
		}
	}

	public void FinishLongPressProgress()
	{
		if (LongPressProgressVisible)
		{
			LongPressProgressVisible = false;
			UpdateProgressInternal(1f);
			ProgressDoneInternal();
			StopProgressInternal();
		}
	}

	public void BreakLongPressProgress()
	{
		if (LongPressProgressVisible)
		{
			LongPressProgressVisible = false;
			StopProgressInternal();
		}
	}

	private void SwitchAnimation(EAnimSwitchGroupType aniGroupType, bool active)
	{
		if (AnimSwitchMap.ContainsKey(aniGroupType) && (!AnimSwitchStateMap.ContainsKey(aniGroupType) || AnimSwitchStateMap[aniGroupType] != active))
		{
			(EChildType, EChildType) tuple = AnimSwitchMap[aniGroupType];
			if (active)
			{
				StopTweenAnim((int)tuple.Item2);
				PlayTweenAnim((int)tuple.Item1);
			}
			else
			{
				StopTweenAnim((int)tuple.Item1);
				PlayTweenAnim((int)tuple.Item2);
			}
			AnimSwitchStateMap[aniGroupType] = active;
		}
	}

	private void StopSwitchAnimation(EAnimSwitchGroupType aniGroupType)
	{
		if (AnimSwitchMap.ContainsKey(aniGroupType))
		{
			(EChildType, EChildType) tuple = AnimSwitchMap[aniGroupType];
			StopTweenAnim((int)tuple.Item2);
			StopTweenAnim((int)tuple.Item1);
			AnimSwitchStateMap.Remove(aniGroupType);
		}
	}

	protected new void PlayTweenAnim(int componentType)
	{
		base.PlayTweenAnim(componentType);
	}

	protected new void StopTweenAnim(int componentType)
	{
		base.StopTweenAnim(componentType);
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
		EventSystem.Instance.Emit(EEventName.BeforeMechaHudShow);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Emit(EEventName.BeforeMechaHudHide);
		base.OnBeforeHide();
	}

	public MechaMainHudUnit()
	{
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Expected Obj, but got Unknown
	}
}
