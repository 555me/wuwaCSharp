using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class AiMiSiHudUnit : HudUnitBase
{
	private enum EChildType
	{
		EnduranceItem,
		EnduranceBarSprite,
		TopItem,
		BottomItem,
		LeftItem1,
		LeftItem2,
		LeftRedItem,
		RightItem1,
		RightItem2,
		RightRedItem,
		MidItem,
		ArtTextPosX,
		ArtTextPosY,
		ArtTextPosZ,
		ArtTextTime,
		LeftModeItem,
		RightModeItem,
		AniDefaultSet,
		AniPilotSet,
		AniAssaultIn,
		AniAssaultExIn,
		AniAssaultOut,
		AniPilotIn,
		AniDisEngage,
		AniEngage,
		AniPilotOut,
		AniBuffIn,
		AniBuffOut,
		AniSprintBarIn,
		AniSprintBarOut,
		AniAltimeterIn,
		AniAltimeterSet,
		AniAltimeterUp,
		AniAltimeterDown,
		AniAltimeterOut,
		AniHurt,
		AniWarningIn,
		AniWarningOut,
		TexAltimeterScale,
		TexHorizonScaleL,
		TexHorizonScaleR,
		TexTopScale,
		AnchorItem1,
		AniEnduranceIn,
		AniEnduranceOut,
		KeyNode1,
		KeyNode2,
		AniSprintIn,
		AniSprintOut,
		AniExhaustIn,
		AniExhaustOut,
		AnchorItem2,
		AnchorItem3
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitKeyItem_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIItem parentItem;

		public AiMiSiHudUnit _003C_003E4__this;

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
			AiMiSiHudUnit aiMiSiHudUnit = _003C_003E4__this;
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitKeyItem_003Ed__64>(ref val2, ref this);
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
				if (aiMiSiHudUnit.IsDestroyOrDestroying)
				{
					_003CkeyItem_003E5__2.Destroy();
				}
				else
				{
					aiMiSiHudUnit.KeyItemList.Add(_003CkeyItem_003E5__2);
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
	private struct _003COnBeforeHideAsync_003Ed__60 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AiMiSiHudUnit _003C_003E4__this;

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
			AiMiSiHudUnit aiMiSiHudUnit = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					aiMiSiHudUnit.Promise = new CustomPromise();
					aiMiSiHudUnit.CloseTimer = TimerSystem.Instance.Delay((TTimerAction)aiMiSiHudUnit.OnCloseAnimTimerEnd, 100f, (Stat)null, (string)null, true, 1f);
					UniTask promise = aiMiSiHudUnit.Promise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__60>(ref val, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AiMiSiHudUnit _003C_003E4__this;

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
			AiMiSiHudUnit aiMiSiHudUnit = _003C_003E4__this;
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
				UUIItem item = aiMiSiHudUnit.GetItem(45);
				_003CkeyNode2_003E5__2 = aiMiSiHudUnit.GetItem(46);
				UniTask val2;
				if (item != null && _003CkeyNode2_003E5__2 != null && !Info.Instance.IsInTouch() && !aiMiSiHudUnit.IsInitKey)
				{
					aiMiSiHudUnit.IsInitKey = true;
					val2 = aiMiSiHudUnit.InitKeyItem(item, "跳跃");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__58>(ref val, ref this);
						return;
					}
					goto IL_00c1;
				}
				goto end_IL_000e;
				IL_00c1:
				val.GetResult();
				val2 = aiMiSiHudUnit.InitKeyItem(_003CkeyNode2_003E5__2, "下降");
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__58>(ref val, ref this);
					return;
				}
				goto IL_0128;
				IL_0128:
				val.GetResult();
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

	private const int CLOSE_ANIM_TIME = 100;

	private bool TargetVisible;

	private AiMiSiHudData? Data;

	private bool DataDirty;

	private bool MechanismNodeVisible;

	private bool JointNodeVisible;

	private bool NoJointNodeVisible;

	private bool JointBgNodeVisible;

	private bool SpecialJointNodeVisible;

	private bool SprintVisible;

	private bool OutNodeVisible;

	private bool AirNodeVisible;

	private bool UltraBuffVisible;

	private bool PlayExhaustAnim;

	private TimerHandle? CloseTimer;

	private CustomPromise? Promise;

	private UUIItem? EnduranceItem;

	private UUISprite? EnduranceBarSprite;

	private float EnduranceProgress;

	private bool EnduranceVisible;

	private bool TargetEnduranceVisible;

	private TimerHandle? DelayHideEnduranceTimer;

	private UUIItem? TopItem;

	private UUIItem? BottomItem;

	private UUIItem? LeftItem1;

	private UUIItem? RightItem1;

	private UUITexture? TexAltimeterScale;

	private UUITexture? TexHorizonScaleL;

	private UUITexture? TexHorizonScaleR;

	private UUITexture? TexTopScale;

	private readonly List<UUIItem> AnchorItemList = new List<UUIItem>();

	private float PitchUpMin = 10f;

	private float PitchUpMax = 30f;

	private float PitchDownMin = -40f;

	private float PitchDownMax = -20f;

	private float HorizonScaleSpeed = 90f;

	private float AltimeterScaleSpeed = 100f;

	private float MaxPitch = 15f;

	private float MaxRoll = 15f;

	private int PlayerLocationX;

	private int PlayerLocationY;

	private int PlayerLocationZ;

	private double AltimeterZ;

	private bool IsInitAltimeterZ;

	private bool LowHp;

	private int UpDownState;

	private bool IsInitKey;

	private readonly List<InputMultiKeyItem> KeyItemList = new List<InputMultiKeyItem>();

	private readonly AiMiSiHudUnitRotateMachine RotateMachine = new AiMiSiHudUnitRotateMachine();

	private readonly Rotator AnchorRotation = Rotator.Create(0f, 0f, 0f);

	private bool AnchorRotationDirty;

	private bool RotateAnimInFight;

	private float ValueSliderX;

	private float ValueSliderY;

	private readonly FName NameSliderX = FNameUtil.GetDynamicFName("SliderX").Value;

	private readonly FName NameSliderY = FNameUtil.GetDynamicFName("SliderY").Value;

	protected override void OnRegisterComponent()
	{
		int num = 51;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIArtText));
		num2++;
		span[num2] = (12, typeof(UUIArtText));
		num2++;
		span[num2] = (13, typeof(UUIArtText));
		num2++;
		span[num2] = (14, typeof(UUIArtText));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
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
		span[num2] = (38, typeof(UUITexture));
		num2++;
		span[num2] = (39, typeof(UUITexture));
		num2++;
		span[num2] = (40, typeof(UUITexture));
		num2++;
		span[num2] = (41, typeof(UUITexture));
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
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__58))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__58 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__58>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitTweenAnim(17);
		InitTweenAnim(18);
		InitTweenAnim(19);
		InitTweenAnim(20);
		InitTweenAnim(21);
		InitTweenAnim(22);
		InitTweenAnim(23);
		InitTweenAnim(24);
		InitTweenAnim(25);
		InitTweenAnim(26);
		InitTweenAnim(27);
		InitTweenAnim(47);
		InitTweenAnim(48);
		InitTweenAnim(30);
		InitTweenAnim(31);
		InitTweenAnim(32);
		InitTweenAnim(33);
		InitTweenAnim(34);
		InitTweenAnim(35);
		InitTweenAnim(36);
		InitTweenAnim(37);
		InitTweenAnim(43);
		InitTweenAnim(44);
		InitTweenAnim(49);
		InitTweenAnim(50);
		EnduranceItem = GetItem(0);
		EnduranceBarSprite = GetSprite(1);
		TopItem = GetItem(2);
		BottomItem = GetItem(3);
		LeftItem1 = GetItem(4);
		RightItem1 = GetItem(7);
		TexAltimeterScale = GetTexture(38);
		TexHorizonScaleL = GetTexture(39);
		TexHorizonScaleR = GetTexture(40);
		TexTopScale = GetTexture(41);
		AnchorItemList.Add(GetItem(42));
		AnchorItemList.Add(GetItem(51));
		AnchorItemList.Add(GetItem(52));
		PitchUpMin = ConfigCommonParamById.GetFloatConfig("AimisiHudPitchUpMin").Value;
		PitchUpMax = ConfigCommonParamById.GetFloatConfig("AimisiHudPitchUpMax").Value;
		PitchDownMin = ConfigCommonParamById.GetFloatConfig("AimisiHudPitchDownMin").Value;
		PitchDownMax = ConfigCommonParamById.GetFloatConfig("AimisiHudPitchDownMax").Value;
		HorizonScaleSpeed = ConfigCommonParamById.GetFloatConfig("AimisiHudHorizonScaleSpeed").Value;
		AltimeterScaleSpeed = ConfigCommonParamById.GetFloatConfig("AimisiHudAltimeterScaleSpeed").Value;
		MaxPitch = ConfigCommonParamById.GetFloatConfig("AimisiHudMaxPitch").Value;
		MaxRoll = ConfigCommonParamById.GetFloatConfig("AimisiHudMaxRoll").Value;
		RotateMachine.Speed = ConfigCommonParamById.GetFloatConfig("AimisiHudRollAnimSpeed").Value;
		RotateMachine.Countdown = (int)ConfigCommonParamById.GetFloatConfig("AimisiHudRollAnimTime").Value;
		RotateAnimInFight = ConfigCommonParamById.GetBoolConfig("AimisiHudAnimInFight").Value;
		EnduranceVisible = false;
		EnduranceItem.SetUIActive(false);
		RefreshKeyNode();
		RefreshRotateMachineSpeed();
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__60))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__60 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__60>(ref obj);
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
		StopTweenAnim(32);
		StopTweenAnim(33);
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
	}

	public void RefreshKeyNode()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(45);
		UUIItem item2 = GetItem(46);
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
		item.SetUIActive(true);
		item2.SetUIActive(true);
		if (!IsInitKey)
		{
			IsInitKey = true;
			InitKeyItem(item, "跳跃");
			InitKeyItem(item2, "下降");
		}
	}

	[AsyncStateMachine(typeof(_003CInitKeyItem_003Ed__64))]
	private UniTask InitKeyItem(UUIItem parentItem, string actionName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitKeyItem_003Ed__64 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj.actionName = actionName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitKeyItem_003Ed__64>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshRotateMachineSpeed()
	{
		if (Info.Instance.IsInTouch())
		{
			RotateMachine.YawSpeedMin = ConfigCommonParamById.GetFloatConfig("AimisiHudCameraRotateMinSpeedMobile").Value;
		}
		else
		{
			RotateMachine.YawSpeedMin = ConfigCommonParamById.GetFloatConfig("AimisiHudCameraRotateMinSpeed").Value;
		}
	}

	public void InitData(AiMiSiHudData data)
	{
		Data = data;
		RefreshAll(isInit: true);
	}

	public void SetTargetVisible(bool visible)
	{
		TargetVisible = visible;
		SetVisible(visible);
	}

	public override void SetActive(bool visibility)
	{
		if (!visibility || TargetVisible)
		{
			base.SetActive(visibility);
		}
	}

	public void MarkDataDirty()
	{
		DataDirty = true;
	}

	public void SetEnduranceProgress(float progress)
	{
		EnduranceProgress = progress;
		UUISprite? enduranceBarSprite = EnduranceBarSprite;
		if (enduranceBarSprite != null)
		{
			enduranceBarSprite.SetFillAmount(progress);
		}
		RefreshEnduranceVisible();
	}

	private void RefreshEnduranceVisible()
	{
		if (MechanismNodeVisible)
		{
			if (EnduranceProgress < 1f)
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
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected Obj, but got Unknown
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
				StopTweenAnim(44);
				PlayTweenAnim(43);
			}
		}
		else if (immediately)
		{
			StopDelayHideEnduranceTimer();
			if (EnduranceVisible)
			{
				EnduranceVisible = false;
				StopTweenAnim(43);
				PlayTweenAnim(44);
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
					PlayTweenAnim(44);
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

	public override void Tick(float delta)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		base.Tick(delta);
		if ((!IsShowOrShowing && !IsHideOrHiding) || Data == null)
		{
			return;
		}
		if (DataDirty)
		{
			DataDirty = false;
			RefreshAll();
		}
		if (Data.IsMechanism)
		{
			RefreshCamera();
			if (OutNodeVisible)
			{
				RefreshLocation();
				RefreshLocalTime();
			}
		}
		RefreshAltimeterUpDownAnim();
		RefreshRotateAnim(delta);
		RefreshHorizonAnim();
		RefreshAltimeterAnim();
		if (!AnchorRotationDirty)
		{
			return;
		}
		AnchorRotationDirty = false;
		FRotator val = AnchorRotation.ToUeRotator();
		foreach (UUIItem anchorItem in AnchorItemList)
		{
			anchorItem.SetUIRelativeRotation(ref val);
		}
	}

	private void RefreshAll(bool isInit = false)
	{
		bool num = Data.IsJoint || Data.IsSpecialJoint;
		bool flag = Data.IsMechanism && Data.IsForeground;
		bool flag2 = num;
		bool flag3 = !num && Data.IsMechanism;
		bool flag4 = num || Data.IsMechanism;
		bool isSpecialJoint = Data.IsSpecialJoint;
		bool isSprint = Data.IsSprint;
		bool flag5 = !Data.InFight && !Data.IsUltraBuff;
		bool flag6 = flag && Data.InAir && Data.IsForeground;
		bool isUltraBuff = Data.IsUltraBuff;
		bool emptyEndurance = Data.EmptyEndurance;
		if (isInit)
		{
			MechanismNodeVisible = flag;
			JointNodeVisible = flag2;
			NoJointNodeVisible = flag3;
			JointBgNodeVisible = flag4;
			SpecialJointNodeVisible = isSpecialJoint;
			SprintVisible = isSprint;
			OutNodeVisible = flag5;
			AirNodeVisible = flag6;
			UltraBuffVisible = isUltraBuff;
			PlayExhaustAnim = emptyEndurance;
			RefreshMechanismNode(isInit);
			RefreshJointNode(isInit);
			RefreshNoJointNode();
			RefreshJointBgNode();
			RefreshSpecialJointNode();
			RefreshSprint(isInit);
			RefreshOutNode(isInit);
			RefreshModeIcon();
			RefreshInAir(isInit);
			RefreshUltraBuff(isInit);
			RefreshExhaustAnim(isInit);
			return;
		}
		if (MechanismNodeVisible != flag)
		{
			MechanismNodeVisible = flag;
			RefreshMechanismNode();
		}
		if (JointNodeVisible != flag2)
		{
			JointNodeVisible = flag2;
			RefreshJointNode();
		}
		if (NoJointNodeVisible != flag3)
		{
			NoJointNodeVisible = flag3;
			RefreshNoJointNode();
		}
		if (JointBgNodeVisible != flag4)
		{
			JointBgNodeVisible = flag4;
			RefreshJointBgNode();
		}
		if (SpecialJointNodeVisible != isSpecialJoint)
		{
			SpecialJointNodeVisible = isSpecialJoint;
			RefreshSpecialJointNode();
		}
		if (SprintVisible != isSprint)
		{
			SprintVisible = isSprint;
			RefreshSprint();
		}
		if (OutNodeVisible != flag5)
		{
			OutNodeVisible = flag5;
			RefreshOutNode();
		}
		if (AirNodeVisible != flag6)
		{
			AirNodeVisible = flag6;
			RefreshInAir();
		}
		if (UltraBuffVisible != isUltraBuff)
		{
			UltraBuffVisible = isUltraBuff;
			RefreshUltraBuff();
		}
		if (PlayExhaustAnim != emptyEndurance)
		{
			PlayExhaustAnim = emptyEndurance;
			RefreshExhaustAnim();
		}
	}

	private void RefreshMechanismNode(bool isInit = false)
	{
		if (MechanismNodeVisible)
		{
			StopTweenAnim(25);
			PlayTweenAnim(22);
		}
		else if (isInit)
		{
			PlayTweenAnim(17);
		}
		else
		{
			StopTweenAnim(22);
			PlayTweenAnim(25);
		}
		RefreshEnduranceVisible();
	}

	private void RefreshJointNode(bool isInit = false)
	{
		if (JointNodeVisible)
		{
			StopTweenAnim(21);
			PlayTweenAnim(19);
		}
		else if (!isInit)
		{
			StopTweenAnim(19);
			PlayTweenAnim(21);
		}
	}

	private void RefreshNoJointNode()
	{
		LeftItem1.SetUIActive(NoJointNodeVisible);
		RightItem1.SetUIActive(NoJointNodeVisible);
	}

	private void RefreshJointBgNode()
	{
	}

	private void RefreshSpecialJointNode()
	{
		if (SpecialJointNodeVisible)
		{
			PlayTweenAnim(20);
		}
	}

	private void RefreshSprint(bool isInit = false)
	{
		if (SprintVisible)
		{
			StopTweenAnim(48);
			PlayTweenAnim(47);
		}
		else if (!isInit)
		{
			StopTweenAnim(47);
			PlayTweenAnim(48);
		}
	}

	private void RefreshOutNode(bool isInit = false)
	{
		if (OutNodeVisible)
		{
			StopTweenAnim(24);
			PlayTweenAnim(23);
		}
		else if (!isInit)
		{
			StopTweenAnim(23);
			PlayTweenAnim(24);
		}
		TopItem.SetUIActive(OutNodeVisible);
		BottomItem.SetUIActive(OutNodeVisible);
	}

	private void RefreshCamera()
	{
		if (Data.InFight && !RotateAnimInFight)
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
				GetArtText(11).SetText(num.ToString("F0"));
			}
			int num2 = (int)Math.Round(val.Y);
			if (num2 != PlayerLocationY)
			{
				PlayerLocationY = num2;
				GetArtText(12).SetText(num2.ToString("F0"));
			}
			int num3 = (int)Math.Round(val.Z);
			if (num3 != PlayerLocationZ)
			{
				PlayerLocationZ = num3;
				GetArtText(13).SetText(num3.ToString("F0"));
			}
		}
	}

	private void RefreshLocalTime()
	{
		DateTime now = DateTime.Now;
		string text = $"{now.Hour:D2}{now.Minute:D2}.{now.Second:D2}";
		GetArtText(14).SetText(text);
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
				StopTweenAnim(33);
				PlayTweenAnim(32);
				break;
			case -1:
				StopTweenAnim(32);
				PlayTweenAnim(33);
				break;
			default:
				StopTweenAnim(32);
				StopTweenAnim(33);
				PlayTweenAnim(31);
				break;
			}
		}
	}

	public void RefreshModeIcon()
	{
		if (Data != null)
		{
			if (Data.IsModeOne)
			{
				GetItem(15).SetAlpha(1f);
				GetItem(16).SetAlpha(0.168628f);
			}
			else
			{
				GetItem(15).SetAlpha(0.168628f);
				GetItem(16).SetAlpha(1f);
			}
		}
	}

	public void RefreshInAir(bool isInit = false)
	{
		if (AirNodeVisible)
		{
			StopTweenAnim(34);
			PlayTweenAnim(30);
		}
		else if (!isInit)
		{
			StopTweenAnim(30);
			PlayTweenAnim(34);
		}
	}

	public void RefreshUltraBuff(bool isInit = false)
	{
		if (UltraBuffVisible)
		{
			StopTweenAnim(27);
			PlayTweenAnim(26);
		}
		else if (!isInit)
		{
			StopTweenAnim(26);
			PlayTweenAnim(27);
		}
	}

	private void RefreshExhaustAnim(bool isInit = false)
	{
		if (PlayExhaustAnim)
		{
			StopTweenAnim(50);
			PlayTweenAnim(49);
		}
		else if (!isInit)
		{
			StopTweenAnim(49);
			PlayTweenAnim(50);
		}
	}

	public void OnHurt()
	{
		PlayTweenAnim(35);
	}

	public void SetHpPercent(float percent)
	{
		bool flag = percent <= 0.2f;
		if (LowHp != flag)
		{
			LowHp = flag;
			if (flag)
			{
				StopTweenAnim(37);
				PlayTweenAnim(36);
			}
			else
			{
				StopTweenAnim(36);
				PlayTweenAnim(37);
			}
		}
	}

	private void RefreshHorizonAnim()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (JointBgNodeVisible)
		{
			float num = CameraController.Instance.MainModel.CameraRotator.Yaw % HorizonScaleSpeed / HorizonScaleSpeed;
			if (!((double)Math.Abs(ValueSliderX - num) < 0.001))
			{
				ValueSliderX = num;
				((UUIBatchGeometryRenderable)TexHorizonScaleL).SetCustomMaterialScalarParameter(NameSliderX, num);
				((UUIBatchGeometryRenderable)TexHorizonScaleR).SetCustomMaterialScalarParameter(NameSliderX, 0f - num);
				((UUIBatchGeometryRenderable)TexTopScale).SetCustomMaterialScalarParameter(NameSliderX, num);
			}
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

	protected new void PlayTweenAnim(int componentType)
	{
		base.PlayTweenAnim(componentType);
	}

	protected new void StopTweenAnim(int componentType)
	{
		base.StopTweenAnim(componentType);
	}

	public AiMiSiHudUnit()
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
	}
}
