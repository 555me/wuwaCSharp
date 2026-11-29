using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MechaMusicPlayerPanel : BattleVisibleChildView
{
	private enum EChildType
	{
		MusicTitleButton,
		MusicTitleNode,
		MusicTitleText,
		MusicBtnPrev,
		MusicTogPlay,
		MusicBtnNext,
		AniPlayerIn,
		AniPlayerOut,
		AniPlayerPlay,
		AniPlayerPause,
		PnlPlayer,
		PnlKey,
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
		MechaMusicEnable,
		MechaHudVisible,
		MechaInFight,
		MechaInShoot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaMusicPlayerPanel _003C_003E4__this;

		public string resourceId;

		public UUIItem parentItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaMusicPlayerPanel mechaMusicPlayerPanel = _003C_003E4__this;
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
						goto IL_0126;
					}
					IReadOnlyList<float> readOnlyList = ConfigCommonParamById.GetFloatArrayConfig("MechaMusicPlayerAlpha") ?? Array.Empty<float>();
					mechaMusicPlayerPanel.IdleAlpha = ListExtensions.GetValueOrDefault<float>(readOnlyList, 0, mechaMusicPlayerPanel.IdleAlpha);
					mechaMusicPlayerPanel.NormalAlpha = ListExtensions.GetValueOrDefault<float>(readOnlyList, 1, mechaMusicPlayerPanel.NormalAlpha);
					mechaMusicPlayerPanel.InitChildType(EBattleUiChild.MechaMusicPlayer);
					val2 = mechaMusicPlayerPanel.CreateByResourceIdAsync(resourceId, parentItem);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__32>(ref val, ref this);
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
				mechaMusicPlayerPanel.Initialize();
				val2 = mechaMusicPlayerPanel.InitializeAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__32>(ref val, ref this);
					return;
				}
				goto IL_0126;
				IL_0126:
				val.GetResult();
				mechaMusicPlayerPanel.ShowBattleVisibleChildView();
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
	private struct _003CInitKeyItem_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaMusicPlayerPanel _003C_003E4__this;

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
			MechaMusicPlayerPanel mechaMusicPlayerPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					InputMultiKeyItem inputMultiKeyItem = new InputMultiKeyItem();
					mechaMusicPlayerPanel.KeyItemList.Add(inputMultiKeyItem);
					UniTask val = inputMultiKeyItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitKeyItem_003Ed__35>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaMusicPlayerPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaMusicPlayerPanel mechaMusicPlayerPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bd;
				}
				if (!Info.Instance.IsInTouch())
				{
					UniTask val2 = UniTask.WhenAll(new UniTask[3]
					{
						mechaMusicPlayerPanel.InitKeyItem(mechaMusicPlayerPanel.GetItem(12)),
						mechaMusicPlayerPanel.InitKeyItem(mechaMusicPlayerPanel.GetItem(13)),
						mechaMusicPlayerPanel.InitKeyItem(mechaMusicPlayerPanel.GetItem(14))
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_00bd;
				}
				goto end_IL_000e;
				IL_00bd:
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

	private const float DEFAULT_SCROLL_SPEED = 0.1f;

	private const float DEFAULT_SCROLL_BEGIN_TIME = 1000f;

	private const float DEFAULT_SCROLL_END_TIME = 1000f;

	private const float ALPHA_IDLE_DELAY = 5000f;

	private const float ALPHA_CHANGE_DURATION = 300f;

	private float NormalAlpha = 1f;

	private float IdleAlpha = 0.3f;

	private readonly List<InputMultiKeyItem> KeyItemList = new List<InputMultiKeyItem>();

	private readonly BattleUiTweenAnimPlayer TweenAnimPlayer = new BattleUiTweenAnimPlayer();

	private UUIText? MusicTitleText;

	private float MusicTitleViewWidth;

	private float MusicTitleTextWidth;

	private EScrollState MusicTitleScrollState;

	private float MusicTitleScrollTime;

	private float MusicTitleScrollSpeed = 0.1f;

	private float MusicTitleScrollBeginTime = 1000f;

	private float MusicTitleScrollEndTime = 1000f;

	private float MusicTitleTextCurX;

	private BaseTagComponent? TagComp;

	private readonly List<ITagTask> TagTaskList = new List<ITagTask>();

	private readonly MotorcyclePercentMachine AlphaMachine = new MotorcyclePercentMachine();

	private float AlphaTimeCountdown = -1f;

	private bool IsEnableAlphaUpdate;

	private bool? PlayAnimPlaying;

	private static MotorcycleMusicPlayerModel Model => MotorcycleMusicPlayerModel.Instance;

	private static MotorcycleMusicPlayerController Controller => MotorcycleMusicPlayerController.Instance;

	[AsyncStateMachine(typeof(_003CInit_003Ed__32))]
	public UniTask Init(UUIItem parentItem, string resourceId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj.resourceId = resourceId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 12;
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
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((12, typeof(UUIItem)));
			ComponentRegisterInfos.Add((13, typeof(UUIItem)));
			ComponentRegisterInfos.Add((14, typeof(UUIItem)));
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

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__34))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitKeyItem_003Ed__35))]
	private UniTask InitKeyItem(UUIItem item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitKeyItem_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitKeyItem_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		MusicTitleText = GetText(2);
		UUIItem? item = GetItem(1);
		MusicTitleViewWidth = ((item != null) ? item.GetWidth() : 0f);
		MusicTitleScrollSpeed = ConfigCommonParamById.GetFloatConfig("MusicTitleScrollSpeed") ?? 0.1f;
		MusicTitleScrollBeginTime = ConfigCommonParamById.GetFloatConfig("MusicTitleScrollBeginTime") ?? 1000f;
		MusicTitleScrollEndTime = ConfigCommonParamById.GetFloatConfig("MusicTitleScrollEndTime") ?? 1000f;
		InitTweenAnim(6);
		InitTweenAnim(7);
		InitTweenAnim(8);
		InitTweenAnim(9);
		AlphaMachine.Init(NormalAlpha, 300f);
		UUIItem? rootItem = GetRootItem();
		if (rootItem != null)
		{
			rootItem.SetAlpha(NormalAlpha);
		}
		AddEvents();
		ListenMechaTags();
		RefreshKeyNodeVisible();
		RefreshKeyItems();
		RefreshMusicTitle();
		RefreshMusicPlayState();
		RefreshMusicVisible();
		RefreshBossStateAreaVisible();
		if (Info.Instance.IsInTouch())
		{
			ApplyTouchUiEditData();
		}
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEvents();
		ClearMechaTags();
		TweenAnimPlayer.Clear();
		MusicTitleText = null;
		PlayAnimPlaying = null;
		IsEnableAlphaUpdate = false;
		AlphaTimeCountdown = -1f;
	}

	public override void Reset()
	{
		BattleUiModel.Instance.UpdateBossStateArea(EBossStateAreaType.MechaMusicPlayer, isAdd: false);
		base.Reset();
	}

	public void Tick(float delta)
	{
		if (IsShowOrShowing)
		{
			TickMusicTitleScroll(delta);
			TickAlpha(delta);
		}
	}

	private void RefreshKeyNodeVisible()
	{
		if (Info.Instance.IsInGamepad())
		{
			bool uIActive = SkillButtonUiModel.Instance.GetGamepadDataByType(ESkillButtonGamepadDataType.Normal)?.GetIsPressCombineButton() ?? false;
			GetItem(11).SetUIActive(uIActive);
		}
		else
		{
			GetItem(11).SetUIActive(false);
		}
	}

	private void RefreshKeyItems()
	{
		if (!Info.Instance.IsInTouch())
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

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		BattleUiModel.Instance.UpdateBossStateArea(EBossStateAreaType.MechaMusicPlayer, isAdd: true);
	}

	protected override void OnShowBattleChildView()
	{
		base.OnShowBattleChildView();
		StopTweenAnim(7);
		PlayTweenAnim(6);
		RefreshMusicTitle();
		RefreshMusicPlayState();
		ResetAlpha(force: true);
	}

	protected override void OnHideBattleChildView()
	{
		base.OnHideBattleChildView();
		IsEnableAlphaUpdate = false;
		StopTweenAnim(6);
		PlayTweenAnim(7);
	}

	protected override void OnAfterHide()
	{
		base.OnAfterHide();
		BattleUiModel.Instance.UpdateBossStateArea(EBossStateAreaType.MechaMusicPlayer, isAdd: false);
	}

	private void AddEvents()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Add((Action<EToggleState>)OnMusicTogPlayStateChanged);
		}
		EventSystem.Instance.Add<EBossStateAreaType, EBossStateAreaType>(EEventName.BattleUiBossStateAreaChanged, OnBattleUiBossStateAreaChanged);
		EventSystem.Instance.Add(EEventName.OnMotorSwitchMusic, (Action)OnMechaSwitchMusic);
		EventSystem.Instance.Add<bool>(EEventName.OnMotorMusicEnableStateChanged, OnMechaMusicEnableStateChanged);
		if (!Info.Instance.IsInTouch())
		{
			EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
			EventSystem.Instance.Add<bool>(EEventName.BattleUiPressCombineButtonChanged, OnInputCombineButton);
			InputDistributeController.Instance.BindActions(ActionNameList, OnInputAction);
		}
		else
		{
			EventSystem.Instance.Add<ECommonTouchUiEditGroup>(EEventName.OnTouchUiEditSave, OnTouchUiEditSave);
		}
	}

	private void RemoveEvents()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Remove((Action<EToggleState>)OnMusicTogPlayStateChanged);
		}
		EventSystem.Instance.Remove(EEventName.BattleUiBossStateAreaChanged, (Delegate)new Action<EBossStateAreaType, EBossStateAreaType>(OnBattleUiBossStateAreaChanged));
		EventSystem.Instance.Remove(EEventName.OnMotorSwitchMusic, (Action)OnMechaSwitchMusic);
		EventSystem.Instance.Remove<bool>(EEventName.OnMotorMusicEnableStateChanged, OnMechaMusicEnableStateChanged);
		if (!Info.Instance.IsInTouch())
		{
			EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(OnInputControllerChange));
			EventSystem.Instance.Remove(EEventName.BattleUiPressCombineButtonChanged, (Delegate)new Action<bool>(OnInputCombineButton));
			InputDistributeController.Instance.UnBindActions(ActionNameList, OnInputAction);
		}
		else
		{
			EventSystem.Instance.Remove(EEventName.OnTouchUiEditSave, (Delegate)new Action<ECommonTouchUiEditGroup>(OnTouchUiEditSave));
		}
	}

	private void OnBattleUiBossStateAreaChanged(EBossStateAreaType lastType, EBossStateAreaType curType)
	{
		RefreshBossStateAreaVisible();
	}

	private void OnMechaSwitchMusic()
	{
		RefreshMusicTitle();
		RefreshMusicPlayState();
	}

	private void OnMechaMusicEnableStateChanged(bool isEnable)
	{
		RefreshMusicPlayState();
		RefreshMusicVisible();
		RefreshFightVisible();
	}

	private void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (!IsShowOrShowing || !Controller.CheckIsEnable() || actionType != InputDistributeDefine.EActionType.Press)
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
			if (extendToggle != null)
			{
				bool flag = (int)extendToggle.GetToggleState() == 1;
				extendToggle.SetToggleState((EToggleState)(!flag), true, false, false);
			}
			break;
		}
		}
	}

	private void OnClickMusicTitleButton()
	{
		ResetAlpha();
		Controller.OpenMusicPlayerView();
	}

	private void OnClickMusicBtnPrev()
	{
		ResetAlpha();
		Controller.QuickPlayMusic(isNext: false);
	}

	private void OnClickMusicBtnNext()
	{
		ResetAlpha();
		Controller.QuickPlayMusic();
	}

	private void OnMusicTogPlayStateChanged(EToggleState state)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		ResetAlpha();
		if (!Controller.CheckIsEnable())
		{
			RefreshMusicPlayState();
			return;
		}
		bool flag = (int)state == 1;
		if (Model.GetCurPlayMusicId() > 0)
		{
			if (!Model.GetIsPause() != flag)
			{
				if (flag)
				{
					Controller.ResumeMusic();
				}
				else
				{
					Controller.PauseMusic();
				}
			}
		}
		else
		{
			Controller.QuickPlayMusic();
		}
		RefreshPlayAnim(flag);
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		RefreshKeyNodeVisible();
	}

	private void OnInputCombineButton(bool isPress)
	{
		RefreshKeyNodeVisible();
	}

	private void ListenMechaTags()
	{
		TagComp = BattleUiModel.Instance.GetCurRoleData()?.GameplayTagComponent;
		if (TagComp != null)
		{
			ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.禁用HUD界面"], OnHudVisibleTagChanged);
			ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"], OnFightTagChanged);
			ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.标记.开启瞄准"], OnShootTagChanged);
			ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.技能.探索模式技能.E技能.锁定目标"], OnShootTagChanged);
			RefreshHudVisible();
			RefreshFightVisible();
			RefreshShootVisible();
		}
	}

	private void ListenForTagAddOrRemove(int tagId, Action<int, bool> callback)
	{
		ITagTask tagTask = TagComp?.ListenForTagAddOrRemove(tagId, callback.Invoke);
		if (tagTask != null)
		{
			TagTaskList.Add(tagTask);
		}
	}

	private void ClearMechaTags()
	{
		foreach (ITagTask tagTask in TagTaskList)
		{
			tagTask.EndTask();
		}
		TagTaskList.Clear();
		TagComp = null;
	}

	private void OnHudVisibleTagChanged(int tagId, bool tagExist)
	{
		RefreshHudVisible();
	}

	private void OnFightTagChanged(int tagId, bool tagExist)
	{
		RefreshFightVisible();
	}

	private void OnShootTagChanged(int tagId, bool tagExist)
	{
		RefreshShootVisible();
	}

	private void RefreshBossStateAreaVisible()
	{
		bool bVisible = BattleUiModel.Instance.GetBossStateAreaType() >= EBossStateAreaType.MechaMusicPlayer;
		SetVisible(1, bVisible);
	}

	private void RefreshMusicVisible()
	{
		SetVisible(2, Model.IsEnable);
	}

	private void RefreshHudVisible()
	{
		BaseTagComponent? tagComp = TagComp;
		bool bVisible = tagComp == null || !tagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.禁用HUD界面"]);
		SetVisible(3, bVisible);
	}

	private void RefreshFightVisible()
	{
		bool flag = TagComp?.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]) ?? false;
		if (Controller.IsInMecha)
		{
			SetVisible(4, Controller.FightMusicEnable);
		}
		else
		{
			SetVisible(4, !flag);
		}
	}

	private void RefreshShootVisible()
	{
		bool flag = TagComp?.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.标记.开启瞄准"]) ?? false;
		bool flag2 = TagComp?.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.技能.探索模式技能.E技能.锁定目标"]) ?? false;
		SetVisible(5, !flag && !flag2);
	}

	private void RefreshMusicTitle()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		int curPlayMusicId = Model.GetCurPlayMusicId();
		if (curPlayMusicId > 0)
		{
			Nullable config = ConfigPhonographMusicById.GetConfig(curPlayMusicId, true);
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				PhonographMusic valueOrDefault = config.GetValueOrDefault();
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
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (Model.GetCurPlayMusicId() > 0)
		{
			flag = !Model.GetIsPause() && Model.IsEnable;
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(flag ? 1 : 0), false, false, false);
		}
		RefreshPlayAnim(flag);
	}

	private void RefreshPlayAnim(bool isPlaying)
	{
		if (PlayAnimPlaying != isPlaying)
		{
			PlayAnimPlaying = isPlaying;
			if (isPlaying)
			{
				StopTweenAnim(9);
				PlayTweenAnim(8);
			}
			else
			{
				StopTweenAnim(8);
				PlayTweenAnim(9);
			}
		}
	}

	private void InitTweenAnim(int componentType)
	{
		UUIItem item = GetItem(componentType);
		if (item != null)
		{
			TweenAnimPlayer.InitTweenAnim(componentType, item);
		}
	}

	private void PlayTweenAnim(int componentType)
	{
		TweenAnimPlayer.PlayTweenAnim(componentType);
	}

	private void StopTweenAnim(int componentType)
	{
		TweenAnimPlayer.StopTweenAnim(componentType);
	}

	private void ResetMusicTitleScroll()
	{
		MusicTitleScrollState = EScrollState.Begin;
		MusicTitleScrollTime = MusicTitleScrollBeginTime;
		MusicTitleTextCurX = 0f;
		UUIText? musicTitleText = MusicTitleText;
		if (musicTitleText != null)
		{
			((UUIItem)musicTitleText).SetAnchorOffsetX(0f);
		}
	}

	private void TickMusicTitleScroll(float delta)
	{
		if (MusicTitleText == null)
		{
			return;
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
	}

	private void ResetAlpha(bool force = false)
	{
		AlphaTimeCountdown = 5000f;
		IsEnableAlphaUpdate = true;
		if (force)
		{
			AlphaMachine.Init(NormalAlpha, 300f);
			UUIItem? rootItem = GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetAlpha(NormalAlpha);
			}
		}
		else
		{
			AlphaMachine.SetTargetPercent(NormalAlpha);
		}
	}

	private void TickAlpha(float delta)
	{
		if (!IsEnableAlphaUpdate)
		{
			return;
		}
		if (AlphaTimeCountdown >= 0f)
		{
			AlphaTimeCountdown -= delta;
			if (AlphaTimeCountdown <= 0f)
			{
				AlphaTimeCountdown = -1f;
				AlphaMachine.SetTargetPercent(IdleAlpha);
			}
		}
		if (AlphaMachine.Update(delta))
		{
			UUIItem? rootItem = GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetAlpha(AlphaMachine.GetCurPercent());
			}
		}
	}

	private void ApplyTouchUiEditData()
	{
		TouchUiEditApplyHelper.ApplyCommonTouchUiEditData(ECommonTouchUiEditGroup.Mecha, this, "UiItem_MechaMusicPlayerEdit");
	}

	private void OnTouchUiEditSave(ECommonTouchUiEditGroup group)
	{
		if (group == ECommonTouchUiEditGroup.Mecha)
		{
			ApplyTouchUiEditData();
		}
	}
}
