using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.Manufacture.Compose.QuicklyPopup;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleBreachView : UiViewBase
{
	private enum EComponents
	{
		NewLevelLimitText,
		SkillRewardPanel,
		NewSkillIconTexture,
		BreachPanel,
		DescText,
		StarHorizontalLayout,
		AttributeLayout,
		CaptionItem,
		ConsumeItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleBreachView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleBreachView roleBreachView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0100;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0202;
				}
				UniTask val2;
				if (roleBreachView.OpenParam is RoleViewViewModel viewModel)
				{
					roleBreachView.ViewModel = viewModel;
					roleBreachView.RoleId = roleBreachView.ViewModel.RoleId;
					roleBreachView.StarLayout = new GenericLayout<CSharpScript.Game.Module.RoleUi.StarItem, IStarItemData>((UUILayoutBase)(object)roleBreachView.GetHorizontalLayout(5), roleBreachView.InitStarItem);
					roleBreachView.CaptionItem = new PopupCaptionItem(roleBreachView.GetItem(7));
					val2 = roleBreachView.CaptionItem.SetCurrencyItemList(new int[1] { 2 });
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0100;
				}
				Log.Instance.Error((ELogModule)63, (ELogAuthor)89, "进入突破界面未传参", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0202:
				val.GetResult();
				goto end_IL_000e;
				IL_0100:
				val.GetResult();
				roleBreachView.CaptionItem.SetCloseCallBack(roleBreachView.CloseClick);
				roleBreachView.CostItemGridComponent = new CostItemGridComponent(roleBreachView.GetItem(8), roleBreachView.LevelUpClick, roleBreachView.LevelUpLockTipClick, roleBreachView.ViewInfo?.Name);
				roleBreachView.CostItemGridComponent.SetMaxItemActive(active: false);
				roleBreachView.CostItemGridComponent.SetButtonItemLocalText("RoleBreakup");
				roleBreachView.AttributeLayout = new GenericLayout<AttributeItem, CSharpScript.Game.Module.Common.AttributeData>((UUILayoutBase)(object)roleBreachView.GetVerticalLayout(6), roleBreachView.InitAttributeItem);
				val2 = roleBreachView.ViewModel.InitRoleActor();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_0202;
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
	private struct _003COnPlayingCloseSequenceAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleBreachView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleBreachView roleBreachView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					RoleViewViewModel? viewModel = roleBreachView.ViewModel;
					if (viewModel != null && viewModel.NeedHideOnViewPlayingCloseSequence)
					{
						roleBreachView.ViewModel.HideActor();
					}
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingCloseSequenceAsync_003Ed__15>(ref val, ref this);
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
	private struct _003COnPlayingStartSequenceAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleBreachView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleBreachView roleBreachView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					RoleViewViewModel? viewModel = roleBreachView.ViewModel;
					if (viewModel != null && viewModel.NeedShowOnViewPlayingStartSequence)
					{
						roleBreachView.ViewModel.ShowActor();
					}
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingStartSequenceAsync_003Ed__14>(ref val, ref this);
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

	private int RoleId;

	protected GenericLayout<AttributeItem, CSharpScript.Game.Module.Common.AttributeData>? AttributeLayout;

	protected GenericLayout<CSharpScript.Game.Module.RoleUi.StarItem, IStarItemData>? StarLayout;

	private PopupCaptionItem? CaptionItem;

	private CostItemGridComponent? CostItemGridComponent;

	private ERoleBreachState? RoleBreachState;

	private RoleViewViewModel? ViewModel;

	private List<ISelectedData>? CachedConsumeList;

	public RoleBreachView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshCostItemButton()
	{
		if (RoleBreachState == ERoleBreachState.CanBreach)
		{
			CostItemGridComponent.SetButtonItemLocalText("RoleBreakup");
			CostItemGridComponent.SetButtonItemInteractive(interactive: true);
		}
		else if (RoleBreachState == ERoleBreachState.NoEnoughMaterial || RoleBreachState == ERoleBreachState.NoEnoughMoney)
		{
			bool flag = ComposePopupModel.Instance.CheckOpenResult(GetSelectedDataList());
			if (flag)
			{
				CostItemGridComponent.SetButtonItemLocalTextNew("AutoSynthesis_MaterialReplenishBtn_Text");
			}
			else
			{
				CostItemGridComponent.SetButtonItemLocalTextNew("AutoSynthesis_MaterialMissingBtn_Text");
			}
			CostItemGridComponent.SetButtonItemInteractive(flag);
		}
	}

	protected override void OnBeforeShow()
	{
		UpdateView();
	}

	[AsyncStateMachine(typeof(_003COnPlayingStartSequenceAsync_003Ed__14))]
	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingStartSequenceAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingStartSequenceAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnPlayingCloseSequenceAsync_003Ed__15))]
	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingCloseSequenceAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingCloseSequenceAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnHandleLoadScene()
	{
		ViewModel.HandleLoadScene(() =>
		{
			RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Attribute_Perform, reLoop: false, reLoopFromLoopToStart: true);
		});
	}

	protected override void OnHandleReleaseScene()
	{
		ViewModel.HandleReleaseScene();
	}

	protected void CloseClick()
	{
		UiInteractLogReport.ReportSpaceKeyInteract(EUiInteractSpaceKeyType.RoleBreach);
		UiManager.Instance.CloseView(EUiViewName.RoleLevelUpView);
		CloseMe();
	}

	protected void LevelUpClick(int _)
	{
		Action action = () =>
		{
			RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(RoleId);
			RoleController.Instance.SendPbOverRoleRequest(roleInstanceById.GetRoleId());
		};
		if (RoleBreachState == ERoleBreachState.NoEnoughMaterial || RoleBreachState == ERoleBreachState.NoEnoughMoney)
		{
			List<ISelectedData> selectedDataList = GetSelectedDataList();
			IComposePopupViewData param = new ComposePopupViewData
			{
				SelectedItemList = selectedDataList,
				ClickConfirm = action,
				BelongView = EUiViewName.RoleBreachView
			};
			UiManager.Instance.OpenView(EUiViewName.SynthesisTipsInfoView, param, (bool isSuccess, int viewId) =>
			{
				if (isSuccess)
				{
					AddChildViewById(viewId);
				}
			});
		}
		else
		{
			action();
		}
	}

	private List<ISelectedData> GetSelectedDataList()
	{
		return CachedConsumeList ?? new List<ISelectedData>();
	}

	protected void LevelUpLockTipClick()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RoleBreakUpTip);
		int curQuestId = QuestNewModel.Instance.GetCurWorldLevelBreakQuest();
		if (curQuestId < 0)
		{
			confirmBoxDataNew.InteractionMap[1] = false;
		}
		else
		{
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				UiManager.Instance.OpenView(EUiViewName.QuestView, curQuestId);
			};
			confirmBoxDataNew.InteractionMap[1] = true;
		}
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int, int>(EEventName.RoleBreakUp, RoleBreakUp);
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoleBreakUp, (Delegate)new Action<int, int>(RoleBreakUp));
		EventSystem.Instance.Remove(EEventName.OnCommonItemCountAnyChange, (Delegate)new Action<int, int>(OnCommonItemCountAnyChange));
	}

	private void UpdateView()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		RoleLevelData levelData = RoleModel.Instance.GetRoleInstanceById(RoleId).GetLevelData();
		int breachLevel = levelData.GetBreachLevel();
		LguiUtil.Instance.SetLocalText(GetText(4), "RoleBreakUpLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(breachLevel + 1));
		RoleBreach value = levelData.GetBreachConfig(breachLevel + 1).Value;
		GetText(0).SetText(value.MaxLevel.ToString(), true);
		int num = 0;
		List<ISelectedData> list = new List<ISelectedData>();
		Dictionary<int, int> dictionary = value.BreachConsume();
		if (dictionary != null)
		{
			foreach (KeyValuePair<int, int> item2 in dictionary)
			{
				int key = item2.Key;
				int value2 = item2.Value;
				if (key == 2)
				{
					num = value2;
					continue;
				}
				SelectedData item = new SelectedData
				{
					ItemId = key,
					IncId = 0,
					SelectedCount = InventoryModel.Instance.GetItemCountByConfigId(key),
					Count = value2
				};
				list.Add(item);
			}
		}
		CachedConsumeList = new List<ISelectedData>();
		foreach (ISelectedData item3 in list)
		{
			CachedConsumeList.Add(new SelectedData
			{
				ItemId = item3.ItemId,
				IncId = item3.IncId,
				Count = item3.Count,
				SelectedCount = item3.SelectedCount,
				OnlyTextFlag = item3.OnlyTextFlag
			});
		}
		if (num > 0)
		{
			CachedConsumeList.Add(new SelectedData
			{
				ItemId = 2,
				IncId = 0,
				Count = num,
				SelectedCount = InventoryModel.Instance.GetItemCountByConfigId(2)
			});
		}
		RoleBreachState = RoleModel.Instance.GetRoleBreachState(RoleId);
		if (RoleBreachState == ERoleBreachState.NoEnoughCondition)
		{
			string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(value.ConditionId);
			CostItemGridComponent.SetButtonItemActive(active: false);
			CostItemGridComponent.SetLockItemActive(active: true);
			CostItemGridComponent.SetLockLocalText(conditionGroupHintText);
		}
		else
		{
			CostItemGridComponent.SetButtonItemActive(active: true);
			CostItemGridComponent.SetLockItemActive(active: false);
		}
		CostItemGridComponent.Update(list, 2, num);
		UpdateStar(breachLevel, levelData.GetMaxBreachLevel());
		UpdateAttribute();
		RefreshCostItemButton();
	}

	private void UpdateAttribute()
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("RoleAttributeDisplay3");
		RoleLevelData levelData = RoleModel.Instance.GetRoleInstanceById(RoleId).GetLevelData();
		int level = levelData.GetLevel();
		int breachLevel = levelData.GetBreachLevel();
		int maxBreachLevel = levelData.GetMaxBreachLevel();
		List<CSharpScript.Game.Module.Common.AttributeData> list = new List<CSharpScript.Game.Module.Common.AttributeData>();
		foreach (int item2 in intArrayConfig)
		{
			float num = RoleModel.Instance.GetAttributeByLevel(RoleId, (EAttributeType)item2, level, breachLevel);
			int num2 = 0;
			if (breachLevel < maxBreachLevel)
			{
				int addAttrLevelUp = RoleModel.Instance.GetAddAttrLevelUp(RoleId, level, breachLevel, level, breachLevel + 1, item2);
				if (addAttrLevelUp > 0)
				{
					num2 = (int)(num + (float)addAttrLevelUp);
				}
			}
			CSharpScript.Game.Module.Common.AttributeData item = new CSharpScript.Game.Module.Common.AttributeData
			{
				Id = item2,
				IsRatio = false,
				CurValue = num,
				BgActive = false,
				ShowNext = ((float)num2 > num),
				NextValue = num2,
				UseAnotherName = true
			};
			list.Add(item);
		}
		AttributeLayout.RefreshByData(list);
	}

	private AttributeItem InitAttributeItem()
	{
		return new AttributeItem();
	}

	private void UpdateStar(int breachLevel, int maxLevel)
	{
		List<IStarItemData> list = new List<IStarItemData>(maxLevel);
		for (int i = 0; i < maxLevel; i++)
		{
			StarItemData item = new StarItemData
			{
				StarOnActive = (i < breachLevel),
				StarOffActive = (i > breachLevel),
				StarNextActive = (i == breachLevel),
				StarLoopActive = (i == breachLevel),
				PlayLoopSequence = (i == breachLevel),
				PlayActivateSequence = false
			};
			list.Add(item);
		}
		StarLayout.RefreshByData(list);
	}

	private CSharpScript.Game.Module.RoleUi.StarItem InitStarItem()
	{
		return new CSharpScript.Game.Module.RoleUi.StarItem();
	}

	private void BreakUpSuccess()
	{
		RoleBreachSuccessViewData param = new RoleBreachSuccessViewData(RoleId, OnBreachSuccessViewMaskClick);
		UiManager.Instance.OpenView(EUiViewName.RoleBreachSuccessView, param);
	}

	private void OnBreachSuccessViewMaskClick()
	{
		if (!RoleModel.Instance.GetRoleInstanceById(RoleId).GetLevelData().GetRoleIsMaxLevel())
		{
			RoleViewViewModel viewModel = new RoleViewViewModel(RoleId, isNeedLoadRole: false)
			{
				FadeInCurveId = ViewModel.FadeInCurveId,
				NeedHideOnViewPlayingCloseSequence = ViewModel.NeedHideOnViewPlayingCloseSequence
			};
			ViewModel.NeedHideOnViewPlayingCloseSequence = false;
			CloseMe();
			RoleController.Instance.CloseAndOpenRoleViewByViewModel(EUiViewName.RoleBreachSuccessView, EUiViewName.RoleLevelUpView, viewModel);
		}
		else
		{
			CloseMe();
			UiManager.Instance.CloseView(EUiViewName.RoleBreachSuccessView);
		}
	}

	private void RoleBreakUp(int roleId, int level)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		GetItem(3).SetUIActive(false);
		CostItemGridComponent.GetRootItem().SetUIActive(false);
		CaptionItem.GetRootItem().SetUIActive(false);
		UiRoleUtils.PlayRoleBreachFinishEffect(ViewModel.TsUiSceneRoleActor);
		int? roleBreachSuccessDelayTime = RoleConfig.Instance.GetRoleBreachSuccessDelayTime();
		TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Attribute_Perform);
			BreakUpSuccess();
		}), (float)roleBreachSuccessDelayTime.Value, (Stat)null, (string)null, true, 1f);
		int? num = RoleModel.Instance.GetRoleDataById(roleId)?.GetRoleSkinId();
		if (!num.HasValue)
		{
			Log.Instance.Error((ELogModule)34, (ELogAuthor)43, "[Game.RoleBreachView] 没有皮肤ID", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
			return;
		}
		Nullable roleConfig = AudioConfig.Instance.GetRoleConfig(num.Value);
		if (!roleConfig.HasValue)
		{
			return;
		}
		RoleSkinAudio value = roleConfig.Value;
		if (level < value.BreakUpEventListLength)
		{
			value = roleConfig.Value;
			string text = value.BreakUpEventList(level);
			if (!string.IsNullOrEmpty(text))
			{
				AudioSystem.Instance.PostEvent(text);
			}
		}
	}

	private void OnCommonItemCountAnyChange(int i, int i1)
	{
		UpdateView();
	}
}
