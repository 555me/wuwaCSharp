using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryQuestView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EHonamiStoryQuestComponents
	{
		CaptionItem,
		TaskScrollView,
		TaskItem,
		TaskNameText,
		DetailsStepsRoot,
		ParentStep,
		TimeNode,
		TimeText,
		TaskDescriptionText,
		RewardScrollView,
		RewardItem,
		PanelDetailTipsNode,
		BtnLeft,
		BtnRight,
		RewardTitleText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitTaskScrollViewAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryQuestView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryQuestView honamiStoryQuestView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<EHonamiStoryQuestType> list = new List<EHonamiStoryQuestType>();
					if (HonamiStoryUtil.CheckInActivityQuest())
					{
						list.Add(EHonamiStoryQuestType.Main);
					}
					if (FunctionModel.Instance.IsOpen(10113) && HonamiStoryModel.Instance.GetQuestDataListByQuestType(EHonamiStoryQuestType.Sub).Count > 0)
					{
						list.Add(EHonamiStoryQuestType.Sub);
					}
					UniTask val = honamiStoryQuestView.TaskScrollVieW.RefreshByDataAsync(list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTaskScrollViewAsync_003Ed__13>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryQuestView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Expected Obj, but got Unknown
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryQuestView CS_0024_003C_003E8__locals21 = _003C_003E4__this;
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
						goto IL_019a;
					}
					CS_0024_003C_003E8__locals21.CaptionItem = new PopupCaptionItem();
					val2 = CS_0024_003C_003E8__locals21.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals21.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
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
				CS_0024_003C_003E8__locals21.CaptionItem.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals21.CloseMe();
				});
				CS_0024_003C_003E8__locals21.CaptionItem.SetHelpBtnActive(state: false);
				CS_0024_003C_003E8__locals21.TaskScrollVieW = new GenericLayout<HonamiStoryQuestItem, EHonamiStoryQuestType>((UUILayoutBase)(object)CS_0024_003C_003E8__locals21.GetVerticalLayout(1), CS_0024_003C_003E8__locals21.InitTaskItem, (AUIBaseActor)((UActorComponent)CS_0024_003C_003E8__locals21.GetItem(2)).GetOwner(), isRefreshAsync: true);
				CS_0024_003C_003E8__locals21.RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)CS_0024_003C_003E8__locals21.GetHorizontalLayout(9), CS_0024_003C_003E8__locals21.InitRewardItem);
				CS_0024_003C_003E8__locals21.ConfirmButtonItem = new ButtonItem(CS_0024_003C_003E8__locals21.GetItem(13));
				CS_0024_003C_003E8__locals21.ConfirmButtonItem.SetFunction(CS_0024_003C_003E8__locals21.OnClickConfirm);
				CS_0024_003C_003E8__locals21.LevelSequencePlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals21.RootItem);
				val2 = CS_0024_003C_003E8__locals21.InitTaskScrollViewAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_019a;
				IL_019a:
				val.GetResult();
				CS_0024_003C_003E8__locals21.InitTaskChildItemList();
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
	private struct _003CRefreshQuestSteps_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryQuestView _003C_003E4__this;

		public HonamiStoryQuestDataBase taskData;

		private BehaviorTreeViewShowData _003CshowData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryQuestView honamiStoryQuestView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c9;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0130;
				}
				UUIItem item = honamiStoryQuestView.GetItem(5);
				_003CshowData_003E5__2 = taskData.GetTreeShowData();
				UniTask val2;
				if (_003CshowData_003E5__2 != null)
				{
					item.SetUIActive(true);
					if (honamiStoryQuestView.QuestViewStep == null)
					{
						honamiStoryQuestView.QuestViewStep = new QuestViewStep(EMissionItemView.FirstRow, -1);
						val2 = honamiStoryQuestView.QuestViewStep.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshQuestSteps_003Ed__18>(ref val, ref this);
							return;
						}
						goto IL_00c9;
					}
					goto IL_00d0;
				}
				item.SetUIActive(false);
				goto end_IL_000e;
				IL_0130:
				val.GetResult();
				honamiStoryQuestView.QuestViewStep.SetActive(visibility: true);
				goto end_IL_000e;
				IL_00d0:
				val2 = honamiStoryQuestView.QuestViewStep.Update(_003CshowData_003E5__2);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshQuestSteps_003Ed__18>(ref val, ref this);
					return;
				}
				goto IL_0130;
				IL_00c9:
				val.GetResult();
				goto IL_00d0;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CshowData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CshowData_003E5__2 = null;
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

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<HonamiStoryQuestItem, EHonamiStoryQuestType>? TaskScrollVieW;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardLayout;

	private LevelSequencePlayer? LevelSequencePlayer;

	private ButtonItem ConfirmButtonItem;

	private QuestViewStep? QuestViewStep;

	private HonamiStoryQuestItemChildItem? CurSelectChildItem;

	private readonly List<HonamiStoryQuestItemChildItem> TaskChildItemList = new List<HonamiStoryQuestItemChildItem>();

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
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

	protected override void OnBeforeShow()
	{
		GetItem(11).SetUIActive(false);
		GetItem(6).SetUIActive(false);
		GetItem(5).SetUIActive(false);
		RefreshDetail();
	}

	[AsyncStateMachine(typeof(_003CInitTaskScrollViewAsync_003Ed__13))]
	private UniTask InitTaskScrollViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTaskScrollViewAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTaskScrollViewAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitTaskChildItemList()
	{
		if (CurSelectChildItem != null)
		{
			CurSelectChildItem.OnDeselected();
			CurSelectChildItem = null;
		}
		List<HonamiStoryQuestItem> layoutItemList = TaskScrollVieW.GetLayoutItemList();
		TaskChildItemList.Clear();
		foreach (HonamiStoryQuestItem item in layoutItemList)
		{
			foreach (HonamiStoryQuestItemChildItem taskChildItem in item.GetTaskChildItemList())
			{
				TaskChildItemList.Add(taskChildItem);
			}
		}
		if (TaskChildItemList.Count == 0)
		{
			Log.Instance.Error((ELogModule)287, (ELogAuthor)79, "HonamiStoryQuestView 没有任务子item", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (CurSelectChildItem == null)
		{
			CurSelectChildItem = TaskChildItemList[0];
		}
		CurSelectChildItem.OnSelected();
	}

	private void RefreshDetail()
	{
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		if (CurSelectChildItem == null)
		{
			Log.Instance.Error((ELogModule)287, (ELogAuthor)79, "HonamiStoryQuestView 没有当前选中任务item", default(ReadOnlySpan<(string, object)>));
			return;
		}
		HonamiStoryQuestDataBase data = CurSelectChildItem.Data;
		if (data == null)
		{
			Log.Instance.Error((ELogModule)287, (ELogAuthor)79, "HonamiStoryQuestView 没有任务数据", default(ReadOnlySpan<(string, object)>));
			return;
		}
		bool isInDungeon = data.IsInDungeon;
		RefreshDetailTitle(data);
		GetText(8).SetText(data.GetDesc(), true);
		int rewardId = data.GetRewardId();
		if (rewardId == 0)
		{
			RewardLayout.SetActive(bActive: false);
			((UUIItem)GetText(14)).SetUIActive(false);
		}
		else
		{
			List<TItem> rewardItems = GetRewardItems(rewardId);
			bool flag = rewardItems.Count > 0;
			RewardLayout.RefreshByData(rewardItems);
			RewardLayout.SetActive(flag);
			((UUIItem)GetText(14)).SetUIActive(flag);
		}
		ConfirmButtonItem.SetActive(visibility: false);
		if (isInDungeon && data.TaskType == EHonamiStoryQuestType.Sub)
		{
			bool flag2 = data.IsFinished();
			GetItem(11).SetUIActive(flag2);
			if (!flag2)
			{
				RefreshConfirmButtonText(data);
				ConfirmButtonItem.SetEnableClick(state: true);
				ConfirmButtonItem.SetActive(visibility: true);
			}
		}
		if (!isInDungeon && data.TaskType == EHonamiStoryQuestType.Main)
		{
			ConfirmButtonItem.SetLocalTextNew("HonamiStory_MainTask_Tracking");
			ConfirmButtonItem.SetEnableClick(state: false);
			ConfirmButtonItem.SetActive(visibility: true);
		}
		RefreshQuestSteps(data);
	}

	private void RefreshDetailTitle(HonamiStoryQuestDataBase taskData)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(taskData.GetNameKey(), (string)null);
		UUIText text = GetText(3);
		string text2;
		if (taskData.TaskType == EHonamiStoryQuestType.Main)
		{
			text2 = StringUtils.Format("<color=#b3dffa>{0}</color>", new string[1] { localTextNew });
			if (text != null)
			{
				text.SetRichText(true);
			}
		}
		else
		{
			HonamiStoryAreaTask value = ((HonamiStorySubQuestData)taskData).Config.Value;
			if (value.TaskType != 1)
			{
				if (text != null)
				{
					text.SetRichText(false);
				}
				text2 = localTextNew;
			}
			else
			{
				if (text != null)
				{
					text.SetRichText(true);
				}
				text2 = StringUtils.Format("<color=#b3dffa>{0}</color>", new string[1] { localTextNew });
			}
		}
		if (text != null)
		{
			text.SetText(text2, true);
		}
	}

	private void RefreshConfirmButtonText(HonamiStoryQuestDataBase taskData)
	{
		if (taskData.Id == HonamiStoryModel.Instance.CurTrackTaskData?.Id)
		{
			ConfirmButtonItem.SetLocalTextNew("HonamiStory_Cancel_Track");
		}
		else
		{
			ConfirmButtonItem.SetLocalTextNew("HonamiStory_Track");
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshQuestSteps_003Ed__18))]
	private UniTask RefreshQuestSteps(HonamiStoryQuestDataBase taskData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshQuestSteps_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.taskData = taskData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshQuestSteps_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickTaskToggle(HonamiStoryQuestItemChildItem taskItem)
	{
		if (CurSelectChildItem != taskItem)
		{
			CurSelectChildItem?.OnDeselected();
			CurSelectChildItem = taskItem;
			CurSelectChildItem.OnSelected();
			RefreshDetail();
			if (LevelSequencePlayer?.GetCurrentSequence() != "Switch")
			{
				LevelSequencePlayer?.PlayLevelSequenceByName("Switch");
			}
			else
			{
				LevelSequencePlayer?.ReplaySequenceByKey("Switch");
			}
		}
	}

	private HonamiStoryQuestItem InitTaskItem()
	{
		HonamiStoryQuestItem honamiStoryQuestItem = new HonamiStoryQuestItem();
		honamiStoryQuestItem.BindOnClickTask(OnClickTaskToggle);
		return honamiStoryQuestItem;
	}

	private CommonItemSmallItemGrid InitRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private List<TItem> GetRewardItems(int dropId)
	{
		List<TItem> list = new List<TItem>();
		Dictionary<int, int>? dropPackagePreview = RewardConfig.Instance.GetDropPackagePreview(dropId);
		HonamiStoryQuestDataBase honamiStoryQuestDataBase = CurSelectChildItem?.Data;
		foreach (var (itemId, num3) in dropPackagePreview)
		{
			if (honamiStoryQuestDataBase != null && honamiStoryQuestDataBase.TaskType == EHonamiStoryQuestType.Sub)
			{
				int count = num3 * HonamiStoryModel.Instance.GetSubTaskBonusDataList();
				list.Add(new TItem(new InventoryDefine.GetItemData(itemId, 0), count));
			}
			else
			{
				list.Add(new TItem(new InventoryDefine.GetItemData(itemId, 0), num3));
			}
		}
		return list;
	}

	private void OnClickConfirm(int _)
	{
		HonamiStoryQuestDataBase honamiStoryQuestDataBase = CurSelectChildItem?.Data;
		if (honamiStoryQuestDataBase != null)
		{
			HonamiStoryModel.Instance.SetSubQuestTrack(honamiStoryQuestDataBase);
			CloseMe();
		}
	}
}
