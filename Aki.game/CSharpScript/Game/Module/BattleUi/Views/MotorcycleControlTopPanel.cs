using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.AutoPilot;
using CSharpScript.Game.Module.MovieMode;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MotorcycleControlTopPanel : BattleVisibleChildView
{
	private enum EChildType
	{
		MusicTitleButton,
		MusicTitleNode,
		MusicTitleText,
		MusicBtnPrev,
		MusicTogPlay,
		MusicBtnNext,
		KeyNode,
		RootItem,
		AniAlphaIn,
		AniAlphaOut,
		MusicPlayEffect,
		KeyItem1,
		KeyItem2,
		KeyItem3
	}

	private enum EScrollState
	{
		NoScroll,
		Begin,
		Scrolling,
		End
	}

	private enum EVisibleReason
	{
		BossStateArea = 1,
		MotorMusicEnable
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleControlTopPanel _003C_003E4__this;

		public string resourceId;

		public UUIItem parentItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleControlTopPanel motorcycleControlTopPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00e7;
					}
					motorcycleControlTopPanel.InitChildType(EBattleUiChild.MotorcycleControlTop);
					val2 = motorcycleControlTopPanel.CreateByResourceIdAsync(resourceId, parentItem);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__22>(ref val, ref this);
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
				motorcycleControlTopPanel.Initialize();
				val2 = motorcycleControlTopPanel.InitializeAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__22>(ref val, ref this);
					return;
				}
				goto IL_00e7;
				IL_00e7:
				val.GetResult();
				if (BattleUiModel.Instance.MotorcycleData.IsDriving)
				{
					motorcycleControlTopPanel.ShowBattleVisibleChildView();
				}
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
	private struct _003CInitKeyItem_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleControlTopPanel _003C_003E4__this;

		public UUIItem item;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleControlTopPanel motorcycleControlTopPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					InputMultiKeyItem inputMultiKeyItem = new InputMultiKeyItem();
					motorcycleControlTopPanel.KeyItemList.Add(inputMultiKeyItem);
					UniTask val = inputMultiKeyItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitKeyItem_003Ed__25>(ref val2, ref this);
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
	private struct _003COnBeforeHideAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleControlTopPanel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleControlTopPanel motorcycleControlTopPanel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e2;
				}
				BattleUiModel.Instance.UpdateBossStateArea(EBossStateAreaType.MotorcycleControlTop, isAdd: false);
				if (!(BattleUiModel.Instance.GetBattleUiAlpha() <= 0f))
				{
					bool flag = AutoPilotModel.Instance?.GetIsInMovieMode() ?? false;
					motorcycleControlTopPanel.StopPromise = new CustomPromise<bool>();
					motorcycleControlTopPanel.LevelSequencePlayer?.PlaySequencePurely(flag ? "MovieOut" : "Close", blockClick: false, playReverse: false, motorcycleControlTopPanel.StopPromise);
					val = motorcycleControlTopPanel.StopPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeHideAsync_003Ed__32>(ref val, ref this);
						return;
					}
					goto IL_00e2;
				}
				goto end_IL_000e;
				IL_00e2:
				val.GetResult();
				motorcycleControlTopPanel.StopPromise = null;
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
	private struct _003COnBeforeStartAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleControlTopPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleControlTopPanel motorcycleControlTopPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b9;
				}
				if (!motorcycleControlTopPanel.IsInTouch)
				{
					UniTask val2 = UniTask.WhenAll(new UniTask[3]
					{
						motorcycleControlTopPanel.InitKeyItem(motorcycleControlTopPanel.GetItem(11)),
						motorcycleControlTopPanel.InitKeyItem(motorcycleControlTopPanel.GetItem(12)),
						motorcycleControlTopPanel.InitKeyItem(motorcycleControlTopPanel.GetItem(13))
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_00b9;
				}
				goto end_IL_000e;
				IL_00b9:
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

	[StaticVariableRuleIgnore]
	private static readonly string[] ActionNameList = new string[3] { "载具音乐上一首", "载具音乐播放暂停", "载具音乐下一首" };

	private readonly BattleUiTweenAnimPlayer TweenAnimPlayer = new BattleUiTweenAnimPlayer();

	private LevelSequencePlayer? LevelSequencePlayer;

	private bool MusicPlayStateDirty;

	private UUIText? MusicTitleText;

	private float MusicTitleViewWidth;

	private float MusicTitleTextWidth;

	private EScrollState MusicTitleScrollState;

	private float MusicTitleScrollTime;

	private float MusicTitleScrollSpeed = 0.1f;

	private float MusicTitleScrollBeginTime = 1000f;

	private float MusicTitleScrollEndTime = 1000f;

	private float MusicTitleTextCurX;

	private IUiItemAspectOffsetConfig? UiItemOffsetConfig;

	private readonly List<InputMultiKeyItem> KeyItemList = new List<InputMultiKeyItem>();

	private EMotorcycleHudColorState ColorState;

	private float AlphaTimeCountdown = -1f;

	private bool IsInTouch;

	private bool MusicEffectPlaying;

	private CustomPromise<bool>? StopPromise;

	[AsyncStateMachine(typeof(_003CInit_003Ed__22))]
	public UniTask Init(UUIItem parentItem, string resourceId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj.resourceId = resourceId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUINiagara));
		ComponentRegisterInfos = list;
		IsInTouch = Info.Instance.IsInTouch();
		if (!IsInTouch)
		{
			ComponentRegisterInfos.Add((11, typeof(UUIItem)));
			ComponentRegisterInfos.Add((12, typeof(UUIItem)));
			ComponentRegisterInfos.Add((13, typeof(UUIItem)));
		}
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickMusicTitleButton));
		num++;
		span2[num] = (3, new Action(OnClickMusicBtnPrev));
		num++;
		span2[num] = (5, new Action(OnClickMusicBtnNext));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__24))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitKeyItem_003Ed__25))]
	private UniTask InitKeyItem(UUIItem item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitKeyItem_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitKeyItem_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		TweenAnimPlayer.InitTweenAnim(8, GetItem(8));
		TweenAnimPlayer.InitTweenAnim(9, GetItem(9));
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		MusicTitleText = GetText(2);
		MusicTitleViewWidth = GetItem(1).GetWidth();
		MusicTitleScrollSpeed = ConfigCommonParamById.GetFloatConfig("MusicTitleScrollSpeed").Value;
		MusicTitleScrollBeginTime = ConfigCommonParamById.GetFloatConfig("MusicTitleScrollBeginTime").Value;
		MusicTitleScrollEndTime = ConfigCommonParamById.GetFloatConfig("MusicTitleScrollEndTime").Value;
		RefreshMusicTitle();
		RefreshMusicPlayState();
		RefreshMusicVisible();
		RefreshBossStateAreaVisible();
		RefreshKeyNodeVisible();
		RefreshKeyItems();
		SetColorState(BattleUiModel.Instance.MotorcycleData.HudColorState);
		if (IsInTouch)
		{
			ApplyTouchUiEditData();
		}
		AddEvents();
	}

	public void OnShowBattleChildViewPanel()
	{
		MusicPlayStateDirty = true;
		RefreshMusicTitle();
	}

	public void OnHideBattleChildViewPanel()
	{
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		BattleUiModel.Instance.UpdateBossStateArea(EBossStateAreaType.MotorcycleControlTop, isAdd: true);
	}

	protected override void OnAfterShow()
	{
		string sequenceName = (AutoPilotModel.Instance.GetIsInMovieMode() ? "MovieIn" : "Start");
		LevelSequencePlayer?.PlayLevelSequenceByName(sequenceName);
		EventSystem.Instance.Emit(EEventName.OnMotorMusicPlayerShow);
		ResetAlpha();
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__32))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAutoDestroy()
	{
		base.OnAutoDestroy();
		if (StopPromise != null)
		{
			StopPromise.SetResult(true);
			StopPromise = null;
		}
	}

	protected override void OnBeforeDestroy()
	{
		TweenAnimPlayer.Clear();
		if (LevelSequencePlayer != null)
		{
			LevelSequencePlayer.Clear();
			LevelSequencePlayer = null;
		}
		RemoveEvents();
	}

	private void AddEvents()
	{
		GetExtendToggle(4).OnStateChange.Add((Action<EToggleState>)OnMusicTogPlayStateChanged);
		EventSystem.Instance.Add<EBossStateAreaType, EBossStateAreaType>(EEventName.BattleUiBossStateAreaChanged, OnBattleUiBossStateAreaChanged);
		EventSystem.Instance.Add(EEventName.OnMotorSwitchMusic, (Action)OnMotorSwitchMusic);
		EventSystem.Instance.Add(EEventName.OnMotorMusicEnableStateChanged, (Delegate)new Action<bool>(OnMotorMusicEnableStateChanged));
		if (!IsInTouch)
		{
			EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
			EventSystem.Instance.Add<bool>(EEventName.BattleUiPressMotorcycleCombineButtonChanged, OnInputCombineButton);
			InputDistributeController.Instance.BindActions(ActionNameList, OnInputAction);
		}
		else
		{
			EventSystem.Instance.Add<ECommonTouchUiEditGroup>(EEventName.OnTouchUiEditSave, OnTouchUiEditSave);
			EventSystem.Instance.Add<bool>(EEventName.OnMotorcycleRoundJoystickChanged, OnMotorcycleRoundJoystickChanged);
		}
		EventSystem.Instance.Add<EMotorcycleHudColorState>(EEventName.BattleUiMotorcycleHudColorStateChanged, OnHudColorStateChanged);
	}

	private void RemoveEvents()
	{
		GetExtendToggle(4).OnStateChange.Remove((Action<EToggleState>)OnMusicTogPlayStateChanged);
		EventSystem.Instance.Remove(EEventName.BattleUiBossStateAreaChanged, (Delegate)new Action<EBossStateAreaType, EBossStateAreaType>(OnBattleUiBossStateAreaChanged));
		EventSystem.Instance.Remove(EEventName.OnMotorSwitchMusic, (Action)OnMotorSwitchMusic);
		EventSystem.Instance.Remove(EEventName.OnMotorMusicEnableStateChanged, (Delegate)new Action<bool>(OnMotorMusicEnableStateChanged));
		if (!IsInTouch)
		{
			EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(OnInputControllerChange));
			EventSystem.Instance.Remove(EEventName.BattleUiPressMotorcycleCombineButtonChanged, (Delegate)new Action<bool>(OnInputCombineButton));
			InputDistributeController.Instance.UnBindActions(ActionNameList, OnInputAction);
		}
		else
		{
			EventSystem.Instance.Remove(EEventName.OnTouchUiEditSave, (Delegate)new Action<ECommonTouchUiEditGroup>(OnTouchUiEditSave));
			EventSystem.Instance.Remove(EEventName.OnMotorcycleRoundJoystickChanged, (Delegate)new Action<bool>(OnMotorcycleRoundJoystickChanged));
		}
		EventSystem.Instance.Remove(EEventName.BattleUiMotorcycleHudColorStateChanged, (Delegate)new Action<EMotorcycleHudColorState>(OnHudColorStateChanged));
	}

	private void OnClickMusicTitleButton()
	{
		ResetAlpha();
		MotorcycleMusicPlayerController.Instance.OpenMusicPlayerView();
	}

	private void OnClickMusicBtnPrev()
	{
		ResetAlpha();
		MotorcycleMusicPlayerController.Instance.QuickPlayMusic(isNext: false);
	}

	private void OnClickMusicBtnNext()
	{
		ResetAlpha();
		MotorcycleMusicPlayerController.Instance.QuickPlayMusic();
	}

	private void OnMusicTogPlayStateChanged(EToggleState state)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		ResetAlpha();
		if (!MotorcycleMusicPlayerController.Instance.CheckIsEnable())
		{
			RefreshMusicPlayState();
			return;
		}
		bool flag = (int)state == 1;
		if (MotorcycleMusicPlayerModel.Instance.GetCurPlayMusicId() > 0)
		{
			if (!MotorcycleMusicPlayerModel.Instance.GetIsPause() != flag)
			{
				if (flag)
				{
					MotorcycleMusicPlayerController.Instance.ResumeMusic();
				}
				else
				{
					MotorcycleMusicPlayerController.Instance.PauseMusic();
				}
			}
		}
		else
		{
			MotorcycleMusicPlayerController.Instance.QuickPlayMusic();
		}
		RefreshMusicPlayEffect(flag);
	}

	private void OnBattleUiBossStateAreaChanged(EBossStateAreaType lastType, EBossStateAreaType curType)
	{
		RefreshBossStateAreaVisible();
	}

	private void OnMotorMusicEnableStateChanged(bool isEnable)
	{
		RefreshMusicPlayState();
		RefreshMusicVisible();
	}

	private void RefreshMusicVisible()
	{
		SetVisible(2, MotorcycleMusicPlayerModel.Instance.IsEnable);
	}

	private void OnMotorSwitchMusic()
	{
		RefreshMusicTitle();
		RefreshMusicPlayState();
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		RefreshKeyNodeVisible();
	}

	private void OnInputCombineButton(bool isPress)
	{
		RefreshKeyNodeVisible();
	}

	private void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Invalid comparison between Unknown and I4
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (!BattleUiModel.Instance.MotorcycleData.IsDriving || !MotorcycleMusicPlayerController.Instance.CheckIsEnable() || actionType != InputDistributeDefine.EActionType.Press)
		{
			return;
		}
		switch (actionName)
		{
		case "载具音乐上一首":
			OnClickMusicBtnPrev();
			break;
		case "载具音乐下一首":
			OnClickMusicBtnNext();
			break;
		case "载具音乐播放暂停":
		{
			UUIExtendToggle extendToggle = GetExtendToggle(4);
			if ((int)extendToggle.GetToggleState() == 1)
			{
				extendToggle.SetToggleState((EToggleState)0, true, false, false);
			}
			else
			{
				extendToggle.SetToggleState((EToggleState)1, true, false, false);
			}
			break;
		}
		}
	}

	private void RefreshKeyNodeVisible()
	{
		if (Info.Instance.IsInGamepad())
		{
			bool uIActive = SkillButtonUiModel.Instance.GetGamepadDataByType(ESkillButtonGamepadDataType.Motorcycle)?.GetIsPressCombineButton() ?? false;
			GetItem(6).SetUIActive(uIActive);
		}
		else
		{
			GetItem(6).SetUIActive(false);
		}
	}

	private void RefreshMusicTitle()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		int curPlayMusicId = MotorcycleMusicPlayerModel.Instance.GetCurPlayMusicId();
		if (curPlayMusicId > 0)
		{
			Nullable musicById = PhonographConfig.Instance.GetMusicById(curPlayMusicId);
			object obj;
			if (!musicById.HasValue)
			{
				obj = null;
			}
			else
			{
				PhonographMusic valueOrDefault = musicById.GetValueOrDefault();
				obj = valueOrDefault.Title;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			string text = (string)obj;
			UUIText? musicTitleText = MusicTitleText;
			if (musicTitleText != null)
			{
				musicTitleText.ShowTextNew(text);
			}
		}
		else
		{
			UUIText? musicTitleText2 = MusicTitleText;
			if (musicTitleText2 != null)
			{
				musicTitleText2.SetText(string.Empty, true);
			}
		}
		ResetMusicTitleScroll();
	}

	private void RefreshMusicPlayState()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (MotorcycleMusicPlayerModel.Instance.GetCurPlayMusicId() > 0)
		{
			flag = !MotorcycleMusicPlayerModel.Instance.GetIsPause() && MotorcycleMusicPlayerModel.Instance.IsEnable;
		}
		GetExtendToggle(4).SetToggleState((EToggleState)(flag ? 1 : 0), false, false, false);
		RefreshMusicPlayEffect(flag);
		MusicPlayStateDirty = false;
	}

	private void RefreshMusicPlayEffect(bool bPlaying)
	{
		if (MusicEffectPlaying != bPlaying)
		{
			MusicEffectPlaying = bPlaying;
			((UUIItem)GetUiNiagara(10)).SetUIActive(bPlaying);
			if (bPlaying)
			{
				LevelSequencePlayer?.PlaySequencePurely("Loop");
			}
			else
			{
				LevelSequencePlayer?.StopSequenceByKey("Loop");
			}
		}
	}

	private void ResetMusicTitleScroll()
	{
		MusicTitleScrollState = EScrollState.Begin;
		UUIText? musicTitleText = MusicTitleText;
		if (musicTitleText != null)
		{
			((UUIItem)musicTitleText).SetAnchorOffsetX(0f);
		}
	}

	private void RefreshBossStateAreaVisible()
	{
		bool bVisible = BattleUiModel.Instance.GetBossStateAreaType() >= EBossStateAreaType.MotorcycleControlTop;
		SetVisible(1, bVisible);
	}

	private void RefreshKeyItems()
	{
		if (!IsInTouch)
		{
			for (int i = 0; i < KeyItemList.Count; i++)
			{
				InputMultiKeyItem inputMultiKeyItem = KeyItemList[i];
				string actionOrAxisName = ActionNameList[i];
				InputActionOrAxisKeyItem actionOrAxisKeyItem = new InputActionOrAxisKeyItem
				{
					ActionOrAxisName = actionOrAxisName
				};
				inputMultiKeyItem.RefreshByActionOrAxis(actionOrAxisKeyItem, hideMainKey: true);
			}
		}
	}

	public void Tick(float delta)
	{
		if (!IsShowOrShowing)
		{
			return;
		}
		if (MusicPlayStateDirty)
		{
			RefreshMusicPlayState();
		}
		switch (MusicTitleScrollState)
		{
		case EScrollState.Begin:
			MusicTitleScrollTime -= delta;
			if (MusicTitleScrollTime <= 0f)
			{
				MusicTitleScrollTime = MusicTitleScrollEndTime;
				MusicTitleTextWidth = ((UUIItem)MusicTitleText).GetWidth();
				if (MusicTitleTextWidth > MusicTitleViewWidth)
				{
					MusicTitleScrollState = EScrollState.Scrolling;
					MusicTitleTextCurX = 0f;
				}
				else
				{
					MusicTitleScrollState = EScrollState.NoScroll;
				}
			}
			break;
		case EScrollState.Scrolling:
		{
			MusicTitleTextCurX -= delta * MusicTitleScrollSpeed;
			float num = MusicTitleViewWidth - MusicTitleTextWidth;
			if (MusicTitleTextCurX <= num)
			{
				MusicTitleTextCurX = num;
				MusicTitleScrollState = EScrollState.End;
			}
			((UUIItem)MusicTitleText).SetAnchorOffsetX(MusicTitleTextCurX);
			break;
		}
		case EScrollState.End:
			MusicTitleScrollTime -= delta;
			if (MusicTitleScrollTime <= 0f)
			{
				MusicTitleScrollTime = MusicTitleScrollBeginTime;
				MusicTitleScrollState = EScrollState.Begin;
				((UUIItem)MusicTitleText).SetAnchorOffsetX(0f);
			}
			break;
		}
		UpdateAlpha(delta);
	}

	private void OnHudColorStateChanged(EMotorcycleHudColorState state)
	{
		SetColorState(state);
	}

	private void SetColorState(EMotorcycleHudColorState state)
	{
		if (state != EMotorcycleHudColorState.Parkour && ColorState != state)
		{
			ColorState = state;
			if (state == EMotorcycleHudColorState.Nitrogen)
			{
				LevelSequencePlayer?.StopSequenceByKey("TurnBlue");
				LevelSequencePlayer?.PlaySequencePurely("TurnGreen");
			}
			else
			{
				LevelSequencePlayer?.StopSequenceByKey("TurnGreen");
				LevelSequencePlayer?.PlaySequencePurely("TurnBlue");
			}
		}
	}

	private void UpdateAlpha(float delta)
	{
		if (!(AlphaTimeCountdown < 0f))
		{
			AlphaTimeCountdown -= delta;
			if (AlphaTimeCountdown <= 0f)
			{
				AlphaTimeCountdown = -1f;
				TweenAnimPlayer.StopTweenAnim(9);
				TweenAnimPlayer.PlayTweenAnim(8);
			}
		}
	}

	private void ResetAlpha()
	{
		if (AlphaTimeCountdown == -1f)
		{
			TweenAnimPlayer.StopTweenAnim(8);
			TweenAnimPlayer.PlayTweenAnim(9);
		}
		AlphaTimeCountdown = 5000f;
	}

	private void ApplyTouchUiEditData()
	{
		TouchUiEditApplyHelper.CacheTouchUiEditInitData(ECommonTouchUiEditGroup.Motorcycle, this, "UiItem_MotorcycleControlTopEdit");
		TouchUiEditApplyHelper.CacheTouchUiEditInitData(ECommonTouchUiEditGroup.MotorcycleRoundStick, this, "UiItem_MotorcycleControlTopEdit");
		TouchUiEditApplyHelper.ApplyCommonTouchUiEditData(BattleUiModel.Instance.MotorcycleData.GetIsRoundJoystickButtonLayout() ? ECommonTouchUiEditGroup.MotorcycleRoundStick : ECommonTouchUiEditGroup.Motorcycle, this, "UiItem_MotorcycleControlTopEdit");
	}

	private void OnTouchUiEditSave(ECommonTouchUiEditGroup group)
	{
		if (group == ECommonTouchUiEditGroup.Motorcycle || group == ECommonTouchUiEditGroup.MotorcycleRoundStick)
		{
			ApplyTouchUiEditData();
		}
	}

	private void OnMotorcycleRoundJoystickChanged(bool b)
	{
		ApplyTouchUiEditData();
	}
}
