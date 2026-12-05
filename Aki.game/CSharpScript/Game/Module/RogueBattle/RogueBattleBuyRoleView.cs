using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleBuyRoleView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CRefreshRoleList_003Eb__23_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattleBuyRoleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattleBuyRoleView rogueBattleBuyRoleView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0158;
				}
				MapRogueOp opData = MapRogueModel.Instance.GetOpData(rogueBattleBuyRoleView.IncId);
				if (opData != null)
				{
					RepeatedField<RogueResGainData> rogueResGainDatas = opData.Data.SelectViewOp.RogueResOption.RogueResGainDatas;
					rogueBattleBuyRoleView.RefreshBtnRefresh();
					UUILoopScrollViewComponent loopScrollViewComponent = rogueBattleBuyRoleView.GetLoopScrollViewComponent(2);
					float width = rogueBattleBuyRoleView.GetItem(3).GetWidth();
					int num2 = (int)(((UUIScrollViewWithScrollbarComponent)loopScrollViewComponent).GetViewport().GetUIItem().GetWidth() / (width + loopScrollViewComponent.SpacingHorizontal)) * 2;
					int num3 = ((num2 > rogueResGainDatas.Count) ? num2 : rogueResGainDatas.Count);
					List<RoleBuyInfoGroupData> list = new List<RoleBuyInfoGroupData>();
					for (int i = 0; i < num3; i += 2)
					{
						RoleBuyInfoGroupData roleBuyInfoGroupData = new RoleBuyInfoGroupData();
						if (i < rogueResGainDatas.Count)
						{
							roleBuyInfoGroupData.Data1 = rogueResGainDatas[i];
						}
						if (i + 1 < rogueResGainDatas.Count)
						{
							roleBuyInfoGroupData.Data2 = rogueResGainDatas[i + 1];
						}
						list.Add(roleBuyInfoGroupData);
					}
					UniTask val2 = rogueBattleBuyRoleView.ScrollViewComponent.RefreshByDataAsync(list, keepContentPosition: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshRoleList_003Eb__23_0_003Ed>(ref val, ref this);
						return;
					}
					goto IL_0158;
				}
				goto end_IL_000e;
				IL_0158:
				val.GetResult();
				rogueBattleBuyRoleView.DeselectCurrentRole();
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
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattleBuyRoleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_0316: Unknown result type (might be due to invalid IL or missing references)
			//IL_031b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0322: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0300: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattleBuyRoleView CS_0024_003C_003E8__locals39 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					CS_0024_003C_003E8__locals39.IncId = (int)CS_0024_003C_003E8__locals39.OpenParam;
					if (MapRogueModel.Instance.GetOpData(CS_0024_003C_003E8__locals39.IncId) is MapRogueOpSelectView mapRogueOpSelectView)
					{
						mapRogueOpSelectView.UpdateViewFunc = () =>
						{
							//IL_0001: Unknown result type (might be due to invalid IL or missing references)
							UniTaskExtensions.Forget(CS_0024_003C_003E8__locals39.RefreshRoleList());
						};
						mapRogueOpSelectView.CloseViewFunc = () =>
						{
							CS_0024_003C_003E8__locals39.CloseMe();
						};
					}
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals39.MapTitleItem = new MapRogueTitleItem();
					list.Add(CS_0024_003C_003E8__locals39.MapTitleItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals39.GetItem(0)).GetOwner()));
					CS_0024_003C_003E8__locals39.CaptionItem = new PopupCaptionItem();
					list.Add(CS_0024_003C_003E8__locals39.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals39.GetItem(1)).GetOwner()));
					CS_0024_003C_003E8__locals39.PanelFetter = new MapRoguePanelFetter();
					list.Add(CS_0024_003C_003E8__locals39.PanelFetter.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals39.GetItem(6)).GetOwner()));
					CS_0024_003C_003E8__locals39.PanelSelectOn = new RogueBattleBuyRolePreviewPanel(CS_0024_003C_003E8__locals39.IncId);
					CS_0024_003C_003E8__locals39.PanelSelectOn.BackBtnFunc = CS_0024_003C_003E8__locals39.OnSelectOnPanelBack;
					list.Add(CS_0024_003C_003E8__locals39.PanelSelectOn.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals39.GetItem(8)).GetOwner()));
					CS_0024_003C_003E8__locals39.RefreshButton = new RogueBattleShopButton();
					list.Add(CS_0024_003C_003E8__locals39.RefreshButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals39.GetItem(4)).GetOwner()));
					UUILoopScrollViewComponent? loopScrollViewComponent = CS_0024_003C_003E8__locals39.GetLoopScrollViewComponent(2);
					AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals39.GetItem(3)).GetOwner();
					CS_0024_003C_003E8__locals39.ScrollViewComponent = new LoopScrollView<RogueBattleBuyRoleGroupItem, RoleBuyInfoGroupData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CS_0024_003C_003E8__locals39.CreateItem, isAsync: true);
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_01ea;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ea;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0261;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01ea:
					val.GetResult();
					val2 = CS_0024_003C_003E8__locals39.CaptionItem.SetCurrencyItemList(new int[1] { MapRogueModel.Instance.GetRogueCurrencyItemId() });
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_0261;
					IL_0261:
					val.GetResult();
					CS_0024_003C_003E8__locals39.CaptionItem.SetHelpCallBack(CS_0024_003C_003E8__locals39.OnBtnHelp);
					CS_0024_003C_003E8__locals39.CaptionItem.SetCloseCallBack(CS_0024_003C_003E8__locals39.OnBtnCancel);
					CS_0024_003C_003E8__locals39.CaptionItem.SetHelpBtnActive(state: true);
					CS_0024_003C_003E8__locals39.UiViewSequence.AddSequenceFinishEvent("SwClose", (string _) =>
					{
						CS_0024_003C_003E8__locals39.GetItem(7).SetUIActive(false);
					});
					CS_0024_003C_003E8__locals39.RefreshButton.SetFunction(CS_0024_003C_003E8__locals39.OnBtnRefresh);
					CS_0024_003C_003E8__locals39.InitViewState();
					val2 = CS_0024_003C_003E8__locals39.RefreshRoleList();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
						return;
					}
					break;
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
	private struct _003CRefreshRoleList_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattleBuyRoleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattleBuyRoleView CS_0024_003C_003E8__locals2 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UiAsyncTask task = new UiAsyncTask("RogueBattleBuyRoleView.RefreshRoleList", [AsyncStateMachine(typeof(_003C_003CRefreshRoleList_003Eb__23_0_003Ed))] () =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003CRefreshRoleList_003Eb__23_0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj._003C_003E4__this = CS_0024_003C_003E8__locals2;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003CRefreshRoleList_003Eb__23_0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					});
					UniTask val = CS_0024_003C_003E8__locals2.RunAsyncTask(task);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleList_003Ed__23>(ref val2, ref this);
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

	private int SelectUiIndex = -1;

	private bool ViewSelectState;

	private int IncId;

	private MapRogueTitleItem? MapTitleItem;

	private PopupCaptionItem? CaptionItem;

	private MapRoguePanelFetter? PanelFetter;

	private RogueBattleBuyRolePreviewPanel? PanelSelectOn;

	private RogueBattleShopButton? RefreshButton;

	private LoopScrollView<RogueBattleBuyRoleGroupItem, RoleBuyInfoGroupData>? ScrollViewComponent;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUILoopScrollViewComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (9, new Action(OnSelectOnPanelBack)) };
	}

	private void OnBtnHelp()
	{
		MapRogueController.Instance.OpenMapHelpView();
	}

	private void OnBtnCancel()
	{
		if (MapRogueModel.Instance.GetOpData(IncId) is MapRogueOpSelectView mapRogueOpSelectView)
		{
			mapRogueOpSelectView.Select(-2);
		}
	}

	private void OnBtnRefresh()
	{
		if (MapRogueModel.Instance.GetOpData(IncId) is MapRogueOpSelectView mapRogueOpSelectView)
		{
			RogueResOption rogueResOption = mapRogueOpSelectView.Data.SelectViewOp.RogueResOption;
			if (rogueResOption.RefreshCost > InventoryModel.Instance.GetItemCountByConfigId(rogueResOption.RefreshItem))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("RogueBattle_RefreshItemNotEnough");
			}
			else if (rogueResOption.UseRefreshCount >= rogueResOption.MaxRefreshCount)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("RogueBattle_RefreshCountMax");
			}
			else
			{
				mapRogueOpSelectView.Select(-1);
			}
		}
	}

	private int GetGroupIndex(int index)
	{
		return index / 2;
	}

	private void OnSelectOnPanelBack()
	{
		if (ViewSelectState)
		{
			DeselectCurrentRole();
		}
	}

	private void DeselectCurrentRole()
	{
		if (SelectUiIndex >= 0)
		{
			int groupIndex = GetGroupIndex(SelectUiIndex);
			if (ScrollViewComponent.IsGridDisplaying(groupIndex))
			{
				ScrollViewComponent.UnsafeGetGridProxy(groupIndex)?.Deselect(SelectUiIndex);
			}
		}
		SelectUiIndex = -1;
		SetViewState(selectOn: false);
	}

	private void OnSelectCallback(int index, RogueResGainData data)
	{
		int selectUiIndex = SelectUiIndex;
		if (SelectUiIndex >= 0)
		{
			int groupIndex = GetGroupIndex(SelectUiIndex);
			if (ScrollViewComponent.IsGridDisplaying(groupIndex))
			{
				ScrollViewComponent.UnsafeGetGridProxy(groupIndex)?.Deselect(SelectUiIndex);
			}
		}
		SelectUiIndex = index;
		ScrollViewComponent.UnsafeGetGridProxy(GetGroupIndex(SelectUiIndex))?.Select(index);
		RogueBattleShopButton? refreshButton = RefreshButton;
		RogueResRole rogueResRole = data.RogueResRole;
		refreshButton.SetInteractive(rogueResRole == null || !rogueResRole.IsSell);
		PanelSelectOn.Refresh(data);
		SetViewState(selectOn: true);
		if (selectUiIndex == -1)
		{
			UiViewSequence?.StopSequenceByKey("Switch02", needEvent: false, toLastFrame: true);
			UiViewSequence?.StopSequenceByKey("Switch", needEvent: false, toLastFrame: true);
			UiViewSequence?.PlaySequence("Switch");
		}
		else if (selectUiIndex != SelectUiIndex)
		{
			UiViewSequence?.StopSequenceByKey("Switch02", needEvent: false, toLastFrame: true);
			UiViewSequence?.StopSequenceByKey("Switch", needEvent: false, toLastFrame: true);
			UiViewSequence?.PlaySequence("Switch02");
		}
	}

	private bool IsSelectOn(int index)
	{
		return SelectUiIndex == index;
	}

	private RogueBattleBuyRoleGroupItem CreateItem()
	{
		return new RogueBattleBuyRoleGroupItem
		{
			OnSelectCallback = OnSelectCallback,
			IsSelectOn = IsSelectOn
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitViewState()
	{
		ViewSelectState = false;
		CaptionItem.SetCloseBtnActive(state: true);
		CaptionItem.SetHelpBtnActive(state: true);
		GetItem(5).SetUIActive(true);
		GetItem(7).SetUIActive(false);
	}

	private void SetViewState(bool selectOn)
	{
		if (ViewSelectState != selectOn)
		{
			ViewSelectState = selectOn;
			CaptionItem.SetCloseBtnActive(!selectOn);
			CaptionItem.SetHelpBtnActive(!selectOn);
			RefreshBtnRefresh();
			UiViewSequence?.StopSequenceByKey("SwClose", needEvent: false, toLastFrame: true);
			GetItem(7).SetUIActive(true);
			if (!selectOn)
			{
				PanelFetter.RefreshFetter();
				UiViewSequence?.PlaySequence("SwClose");
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleList_003Ed__23))]
	private UniTask RefreshRoleList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleList_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleList_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshBtnRefresh()
	{
		if (!(MapRogueModel.Instance.GetOpData(IncId) is MapRogueOpSelectView mapRogueOpSelectView))
		{
			return;
		}
		RogueResOption rogueResOption = mapRogueOpSelectView.Data.SelectViewOp.RogueResOption;
		bool flag = rogueResOption.MaxRefreshCount > 0 && !ViewSelectState;
		RefreshButton.SetActive(flag);
		if (flag)
		{
			if (rogueResOption.RefreshCost != 0)
			{
				int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(rogueResOption.RefreshItem);
				RefreshButton.SetCostText(rogueResOption.RefreshCost.ToString(), itemCountByConfigId < rogueResOption.RefreshCost);
			}
			RefreshButton.SetText("RogueBattle_BuyRole_RefreshCost", rogueResOption.UseRefreshCount, rogueResOption.MaxRefreshCount);
			if (rogueResOption.RefreshItem != 0)
			{
				RefreshButton.SetCostItem(rogueResOption.RefreshItem);
			}
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		string text = configParams[0];
		if (text == "FirstRole")
		{
			return ScrollViewComponent?.UnsafeGetGridProxy(0)?.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
		if (text == "FirstFetter")
		{
			return PanelFetter?.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
		return null;
	}
}
