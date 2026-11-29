using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class ChatPanel : BattleChildViewPanel
{
	private enum EDesktopChildType
	{
		ChatButton,
		ChatScrollView,
		ChatRowItemContent,
		PanelChatScrollViewRoot,
		ChatItem,
		ChatKeyItem,
		KeyItemGroup,
		EnvironmentKeyItemContainer,
		EnvironmentKeyItem,
		EnvironmentKeyItemText,
		RouletteItem,
		PanelChatItem
	}

	private enum EPadChildType
	{
		ChatButton,
		RedDotItem,
		ChatPadItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChatPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChatPanel chatPanel = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem item;
				switch (num)
				{
				default:
					val2 = ((BattleChildViewPanel)chatPanel).InitializeAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_007b;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007b;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0124;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a4;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01a4:
					val.GetResult();
					val2 = chatPanel.NewRouletteItem();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__14>(ref val, ref this);
						return;
					}
					break;
					IL_007b:
					val.GetResult();
					if (!Info.Instance.IsInTouch())
					{
						chatPanel.ChatBaseItem = new ChatRowDynamicItemSize();
						chatPanel.ChatLoopScrollView = new DynamicScrollView<ChatRowDynamicItem, ChatRowDynamicItemSize, ChatRowData>(chatPanel.GetUIDynScrollViewComponent(1), chatPanel.GetItem(11), chatPanel.ChatBaseItem, chatPanel.CreateNodeGrid);
						val2 = chatPanel.ChatLoopScrollView.Init();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_0124;
					}
					goto end_IL_000e;
					IL_0124:
					val.GetResult();
					item = chatPanel.GetItem(8);
					chatPanel.EnvironmentKeyItem = new CommonKeyItem();
					val2 = chatPanel.EnvironmentKeyItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_01a4;
				}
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
	private struct _003CNewRouletteItem_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChatPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChatPanel chatPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0091;
				}
				UUIItem? item = chatPanel.GetItem(10);
				AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				if (val2 != null)
				{
					chatPanel.RouletteItem = new BattleSkillLeftRouletteItem();
					UniTask val3 = chatPanel.RouletteItem.CreateThenShowByActorAsync(val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewRouletteItem_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_0091;
				}
				goto end_IL_000e;
				IL_0091:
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

	private TimerHandle? ChatViewTimeDownId;

	private int ChatViewTimeDown;

	private TimerHandle? ScrollDelayId;

	private bool IsPressMainCombineAction;

	private CommonKeyItem? EnvironmentKeyItem;

	private BattleSkillLeftRouletteItem? RouletteItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private DynamicScrollView<ChatRowDynamicItem, ChatRowDynamicItemSize, ChatRowData>? ChatLoopScrollView;

	private ChatRowDynamicItemSize? ChatBaseItem;

	private readonly List<ChatRowData> ActualChatDataList = new List<ChatRowData>();

	protected override void OnRegisterComponent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Invalid comparison between Unknown and I4
		EOperationType operationType = GetOperationType();
		if ((int)operationType == 2)
		{
			int num = 11;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIButtonComponent));
			num2++;
			span[num2] = (1, typeof(UUIDynScrollViewComponent));
			num2++;
			span[num2] = (2, typeof(UUIItem));
			num2++;
			span[num2] = (3, typeof(UUIItem));
			num2++;
			span[num2] = (4, typeof(UUIItem));
			num2++;
			span[num2] = (5, typeof(UUIItem));
			num2++;
			span[num2] = (7, typeof(UUIItem));
			num2++;
			span[num2] = (8, typeof(UUIItem));
			num2++;
			span[num2] = (9, typeof(UUIText));
			num2++;
			span[num2] = (10, typeof(UUIItem));
			num2++;
			span[num2] = (11, typeof(UUIItem));
			ComponentRegisterInfos = list;
			num2 = 1;
			List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
			num = 0;
			span2[num] = (0, new Action(OnClickChatButton));
			BtnBindInfo = list2;
		}
		else if ((int)operationType == 1)
		{
			int num = 3;
			List<(int, Type)> list3 = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list3, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list3);
			int num2 = 0;
			span[num2] = (0, typeof(UUIButtonComponent));
			num2++;
			span[num2] = (1, typeof(UUIItem));
			num2++;
			span[num2] = (2, typeof(UUIItem));
			ComponentRegisterInfos = list3;
			num2 = 1;
			List<(int, Delegate)> list4 = new List<(int, Delegate)>(num2);
			CollectionsMarshal.SetCount(list4, num2);
			Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list4);
			num = 0;
			span2[num] = (0, new Action(OnClickChatButton));
			BtnBindInfo = list4;
		}
	}

	public override void InitializeTemp()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_003b: Invalid comparison between Unknown and I4
		ChatViewTimeDown = ConfigCommonParamById.GetIntConfig("ChatViewTimeDown").Value;
		EOperationType operationType = GetOperationType();
		if ((int)operationType == 2)
		{
			RefreshChatRowItem();
			LevelSequencePlayer = new LevelSequencePlayer(GetItem(3));
		}
		if ((int)operationType == 1)
		{
			RedDotController.Instance.BindRedDot(ERedDotName.ChatView, GetItem(1));
			LevelSequencePlayer = new LevelSequencePlayer(GetItem(2));
		}
		LevelSequencePlayer?.BindSequenceCloseEvent((string sequenceName) =>
		{
			if (sequenceName == "Close")
			{
				SetChatScrollViewRootVisible(bVisible: false);
			}
		});
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__14))]
	public override UniTask InitializeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private ChatRowDynamicItem CreateNodeGrid(ChatRowData data, UUIItem uiItem, int index)
	{
		return new ChatRowDynamicItem();
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Emit(EEventName.OnRefreshChatRedDot);
	}

	public override void Reset()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		base.Reset();
		RemoveScrollDelay();
		RemoveChatViewTimeDown();
		if ((int)GetOperationType() == 1)
		{
			RedDotController.Instance.UnBindRedDot(ERedDotName.ChatView);
		}
	}

	protected override void OnAfterDestroy()
	{
		base.OnAfterDestroy();
		BattleUiModel.Instance.ChatScrollViewVisible = false;
	}

	[AsyncStateMachine(typeof(_003CNewRouletteItem_003Ed__19))]
	private UniTask NewRouletteItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewRouletteItem_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewRouletteItem_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnShowBattleChildViewPanel(bool isFirst)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)Info.Instance.OperationType == 2)
		{
			RefreshChatRowItem();
			RefreshAfterInit();
			BattleUiEnvironmentKeyData? environmentKeyData = BattleUiModel.Instance.EnvironmentKeyData;
			environmentKeyData.SetEnvironmentKeyVisible(EEnvironmentKey.TowerBuff, CheckInTower());
			environmentKeyData.SetEnvironmentKeyVisible(EEnvironmentKey.RogueInfo, CheckInRogue());
			environmentKeyData.SetEnvironmentKeyVisible(EEnvironmentKey.RogueRes, CheckInRogueRes());
			environmentKeyData.SetEnvironmentKeyVisible(EEnvironmentKey.MoraleAreaSum, CheckInMorale());
			EnvironmentKeyItem?.RefreshAction("功能菜单");
			RefreshEnvironmentKeyText();
			RefreshItemVisibleByPlatform();
			LevelSequencePlayer?.StopCurrentSequence();
			LevelSequencePlayer?.PlaySequencePurely("Start");
		}
	}

	private void RefreshItemVisibleByPlatform()
	{
		bool uIActive = Info.Instance.IsInGamepad();
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		RefreshEnvironmentKeyVisible();
		RefreshRouletteItemVisible();
	}

	private void RefreshEnvironmentKeyVisible()
	{
		bool flag = Info.Instance.IsInGamepad();
		EEnvironmentKey eEnvironmentKey = BattleUiModel.Instance.EnvironmentKeyData?.GetCurEnvironmentalKey() ?? EEnvironmentKey.None;
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive((eEnvironmentKey != EEnvironmentKey.None && IsPressMainCombineAction) & flag);
		}
	}

	private void RefreshEnvironmentKeyText()
	{
		string text = BattleUiModel.Instance.EnvironmentKeyData?.GetCurKeyText();
		if (!string.IsNullOrEmpty(text))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(9), text);
		}
	}

	private void RefreshRouletteItemVisible()
	{
		RouletteItem?.RefreshVisible();
	}

	protected override void AddEvents()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)GetOperationType() == 2)
		{
			EventSystem.Instance.Add(EEventName.OnRefreshChatRowData, (Delegate)new Action<bool>(OnRefreshChatRowData));
			EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, InputControllerChange);
			EventSystem.Instance.Add(EEventName.BattleUiEnvironmentKeyChanged, (Action)OnEnvironmentKeyChanged);
			EventSystem.Instance.Add<bool>(EEventName.BattleUiPressCombineButtonChanged, OnInputCombineButton);
			EventSystem.Instance.Add<bool>(EEventName.BattleUiPressMotorcycleCombineButtonChanged, OnInputCombineButton);
			EventSystem.Instance.Add<bool>(EEventName.BattleUiMotorcycleStateChanged, BattleUiMotorcycleStateChanged);
			InputDistributeController.Instance.BindActions(new _003C_003Ez__ReadOnlyArray<string>(new string[2] { "环境特性", "组合主键" }), OnInputAction);
		}
	}

	protected override void RemoveEvents()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)GetOperationType() == 2)
		{
			if (EventSystem.Instance.Has(EEventName.OnRefreshChatRowData, (Delegate)new Action<bool>(OnRefreshChatRowData)))
			{
				EventSystem.Instance.Remove(EEventName.OnRefreshChatRowData, (Delegate)new Action<bool>(OnRefreshChatRowData));
			}
			if (EventSystem.Instance.Has(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(InputControllerChange)))
			{
				EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(InputControllerChange));
			}
			if (EventSystem.Instance.Has(EEventName.BattleUiEnvironmentKeyChanged, OnEnvironmentKeyChanged))
			{
				EventSystem.Instance.Remove(EEventName.BattleUiEnvironmentKeyChanged, (Action)OnEnvironmentKeyChanged);
			}
			if (EventSystem.Instance.Has(EEventName.BattleUiPressCombineButtonChanged, (Delegate)new Action<bool>(OnInputCombineButton)))
			{
				EventSystem.Instance.Remove(EEventName.BattleUiPressCombineButtonChanged, (Delegate)new Action<bool>(OnInputCombineButton));
			}
			if (EventSystem.Instance.Has(EEventName.BattleUiPressMotorcycleCombineButtonChanged, (Delegate)new Action<bool>(OnInputCombineButton)))
			{
				EventSystem.Instance.Remove(EEventName.BattleUiPressMotorcycleCombineButtonChanged, (Delegate)new Action<bool>(OnInputCombineButton));
			}
			if (EventSystem.Instance.Has(EEventName.BattleUiMotorcycleStateChanged, (Delegate)new Action<bool>(BattleUiMotorcycleStateChanged)))
			{
				EventSystem.Instance.Remove(EEventName.BattleUiMotorcycleStateChanged, (Delegate)new Action<bool>(BattleUiMotorcycleStateChanged));
			}
			InputDistributeController.Instance.UnBindActions(new _003C_003Ez__ReadOnlyArray<string>(new string[2] { "环境特性", "组合主键" }), OnInputAction);
		}
	}

	private void OnRefreshChatRowData(bool bHistory)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)GetOperationType() == 2)
		{
			RefreshChatRowItem();
			RefreshAfterUpdate(bHistory);
		}
	}

	private void InputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		RefreshItemVisibleByPlatform();
	}

	private void OnEnvironmentKeyChanged()
	{
		if (!Info.Instance.IsInTouch())
		{
			RefreshEnvironmentKeyVisible();
			RefreshEnvironmentKeyText();
		}
	}

	private void OnInputCombineButton(bool isPress)
	{
		RefreshRouletteItemVisible();
	}

	private void BattleUiMotorcycleStateChanged(bool isDriving)
	{
		RefreshRouletteItemVisible();
	}

	private void OnClickChatButton()
	{
		if (!UiManager.Instance.IsViewShow(EUiViewName.ChatView))
		{
			UiManager.Instance.OpenView(EUiViewName.ChatView);
		}
	}

	private void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (actionName == "环境特性")
		{
			if (InputManager.Instance.IsAllowOpenViewByShortcutKey() && actionType == InputDistributeDefine.EActionType.Press)
			{
				switch (BattleUiModel.Instance.EnvironmentKeyData?.GetCurEnvironmentalKey() ?? EEnvironmentKey.None)
				{
				case EEnvironmentKey.SilentArea:
					OpenSilentInfoView();
					break;
				case EEnvironmentKey.TowerBuff:
					OpenTowerBuffView();
					break;
				case EEnvironmentKey.DungeonGuide:
					OpenDungeonGuideView();
					break;
				case EEnvironmentKey.RogueInfo:
					OpenRogueInfoView();
					break;
				case EEnvironmentKey.TowerDefense:
					OpenTowerDefenseInfoView();
					break;
				case EEnvironmentKey.ShipTowerBuff:
					OpenShipTowerBuffView();
					break;
				case EEnvironmentKey.MoraleBuff:
					OpenMoraleBuffView();
					break;
				case EEnvironmentKey.RogueRes:
					OpenRogueResSummaryView();
					break;
				case EEnvironmentKey.MoraleAreaSum:
					OpenMoraleAreaSumView();
					break;
				}
			}
		}
		else if (actionName == "组合主键")
		{
			OnInputMainCombineAction(actionType);
		}
	}

	private void OnInputMainCombineAction(InputDistributeDefine.EActionType actionType)
	{
		IsPressMainCombineAction = actionType == InputDistributeDefine.EActionType.Press;
		RefreshEnvironmentKeyVisible();
	}

	private bool CheckInTower()
	{
		return TowerModel.Instance.CheckInTower();
	}

	private bool CheckInRogue()
	{
		if (!RoguelikeModel.Instance.CheckInRoguelike())
		{
			return WeeklyRogueModel.Instance.CheckIsInWeeklyRogue();
		}
		return true;
	}

	private bool CheckInRogueRes()
	{
		return MapRogueController.Instance.CheckInMapRogueInstance();
	}

	private bool CheckInMorale()
	{
		return MoraleBattleModel.Instance.IsMoraleActive();
	}

	private void OpenTowerBuffView()
	{
		if (CheckInTower() && !UiManager.Instance.IsViewShow(EUiViewName.TowerGuideView))
		{
			UiManager.Instance.OpenView(EUiViewName.TowerGuideView);
		}
	}

	private void OpenDungeonGuideView()
	{
		InstanceDungeonGuideController.StartReplayGuide();
	}

	private void OpenRogueInfoView()
	{
		if (!CheckInRogue())
		{
			return;
		}
		EUiViewName eUiViewName = (WeeklyRogueModel.Instance.CheckIsInWeeklyRogue() ? EUiViewName.WeeklyRogueInfo : EUiViewName.RogueInfoView);
		if (!UiManager.Instance.IsViewShow(eUiViewName))
		{
			if (eUiViewName == EUiViewName.RogueInfoView)
			{
				RoguelikeController.Instance.OpenRogueInfoView();
			}
			else
			{
				UiManager.Instance.OpenView(eUiViewName);
			}
		}
	}

	private static void OpenSilentInfoView()
	{
		EventSystem.Instance.Emit(EEventName.BattleUiToggleSilentAreaInfoView);
	}

	private static void OpenTowerDefenseInfoView()
	{
		EventSystem.Instance.Emit(EEventName.BattleUiToggleTowerDefenseInfoView);
	}

	private static void OpenShipTowerBuffView()
	{
		EventSystem.Instance.Emit(EEventName.BattleUiToggleShipTowerBuffInfo);
	}

	private static void OpenMoraleBuffView()
	{
		EventSystem.Instance.Emit(EEventName.BattleUiToggleMoraleBuffInfo);
	}

	private static void OpenRogueResSummaryView()
	{
		if (!UiManager.Instance.IsViewOpen(EUiViewName.RogueBattleSummary))
		{
			UiManager.Instance.OpenView(EUiViewName.RogueBattleSummary);
		}
	}

	private static void OpenMoraleAreaSumView()
	{
		if (MoraleModel.Instance.IsInitData && MoraleBattleModel.Instance.IsMoraleActive())
		{
			UiManager.Instance.OpenView(EUiViewName.MoraleAreaSumView);
		}
	}

	private void RefreshChatRowItem()
	{
		ActualChatDataList.Clear();
		BuildActualChatDataList();
		ChatLoopScrollView?.RefreshByData(ActualChatDataList.ToArray(), keepContentPosition: true, skipGridAnim: true);
		ChatLoopScrollView?.BindLateUpdate((float _) =>
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			DynamicScrollView<ChatRowDynamicItem, ChatRowDynamicItemSize, ChatRowData>? chatLoopScrollView = ChatLoopScrollView;
			if (chatLoopScrollView != null)
			{
				UniTaskExtensions.Forget(chatLoopScrollView.ScrollToItemIndex(ActualChatDataList.Count - 1));
			}
			ChatLoopScrollView?.UnBindLateUpdate();
		});
	}

	private void RefreshAfterInit()
	{
		if (ActualChatDataList.Count <= 0)
		{
			SetChatScrollViewRootVisible(bVisible: false);
		}
		else if (ChatModel.Instance.HasOfflineMassage())
		{
			ActivateChatScrollView();
			DelayScroll(200f);
		}
		else
		{
			SetChatScrollViewRootVisible(bVisible: false);
		}
	}

	private void RefreshAfterUpdate(bool bHistory)
	{
		if (ActualChatDataList.Count <= 0)
		{
			SetChatScrollViewRootVisible(bVisible: false);
			return;
		}
		DelayScroll(200f);
		if (!bHistory)
		{
			ActivateChatScrollView();
		}
		else if (ChatModel.Instance.HasOfflineMassage())
		{
			ActivateChatScrollView();
		}
	}

	private void BuildActualChatDataList()
	{
		foreach (ChatRowData chatRowData in ChatModel.Instance.GetChatRowDataList())
		{
			if (chatRowData.ContentChatRoomType == EChatRoomType.Private)
			{
				int? targetPlayerId = chatRowData.TargetPlayerId;
				if (!targetPlayerId.HasValue)
				{
					continue;
				}
				FriendModel instance = FriendModel.Instance;
				FriendData friendById = instance.GetFriendById(targetPlayerId.Value);
				if (friendById == null || instance.HasBlockedPlayer(targetPlayerId.Value) || friendById.GetBlockBySdk())
				{
					continue;
				}
			}
			ActualChatDataList.Add(chatRowData);
		}
	}

	public void DelayScroll(float delayTime)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		RemoveScrollDelay();
		if ((int)GetOperationType() == 2)
		{
			ScrollDelayId = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)OnSetScrollProgressDelay, delayTime, (Stat)null, (string)null, true, 1f);
		}
	}

	private void RemoveScrollDelay()
	{
		if (TimerSystem.GameplayTimeInstance.Has(ScrollDelayId))
		{
			TimerSystem.GameplayTimeInstance.Remove(ScrollDelayId);
		}
		ScrollDelayId = null;
	}

	private void RemoveChatViewTimeDown()
	{
		if (TimerSystem.GameplayTimeInstance.Has(ChatViewTimeDownId))
		{
			TimerSystem.GameplayTimeInstance.Remove(ChatViewTimeDownId);
		}
		ChatViewTimeDownId = null;
	}

	private void OnSetScrollProgressDelay(float _)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (ActualChatDataList.Count > 0)
		{
			DynamicScrollView<ChatRowDynamicItem, ChatRowDynamicItemSize, ChatRowData>? chatLoopScrollView = ChatLoopScrollView;
			if (chatLoopScrollView != null)
			{
				UniTaskExtensions.Forget(chatLoopScrollView.ScrollToItemIndex(ActualChatDataList.Count - 1));
			}
		}
	}

	private void ActivateChatScrollView()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		RemoveChatViewTimeDown();
		UUIItem? item = GetItem(3);
		if (item == null || !item.bIsUIActive)
		{
			LevelSequencePlayer?.StopCurrentSequence();
			LevelSequencePlayer?.PlaySequencePurely("Start");
		}
		SetChatScrollViewRootVisible(bVisible: true);
		ChatViewTimeDownId = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)OnChatViewTimeDown, (float)ChatViewTimeDown, (Stat)null, (string)null, true, 1f);
	}

	private void OnChatViewTimeDown(float _)
	{
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlaySequencePurely("Close");
	}

	private void SetChatScrollViewRootVisible(bool bVisible)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(bVisible);
		}
		BattleUiModel.Instance.ChatScrollViewVisible = bVisible;
	}
}
