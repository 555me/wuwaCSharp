using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.PrizeDrawing.Components;

public class PrizeDrawingQuestItem : UiPanelBase
{
	private enum EComp
	{
		TxtName,
		TxtProgress,
		ItemGrid,
		BtnSkip,
		PnlNormal,
		PnlFinish,
		PnlChecked,
		RedDot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PrizeDrawingQuestItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PrizeDrawingQuestItem prizeDrawingQuestItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					prizeDrawingQuestItem.PreviewItemGrid = new SmallItemGrid();
					prizeDrawingQuestItem.PreviewItemGrid.BindOnExtendToggleClicked(prizeDrawingQuestItem.OnClickReward);
					prizeDrawingQuestItem.PreviewItemGrid.BindOnCanExecuteChange((object? _1, bool _2, EToggleState _3) => false);
					UniTask val = prizeDrawingQuestItem.PreviewItemGrid.CreateThenShowByActorAsync(((UActorComponent)prizeDrawingQuestItem.GetItem(2)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	private int CachedQuestId = -1;

	private int CachedPreviewRewardItemId = -1;

	private SmallItemGrid? PreviewItemGrid;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickSkip));
		BtnBindInfo = list2;
	}

	private void OnClickSkip()
	{
		UiManager.Instance.OpenView(EUiViewName.QuestView, CachedQuestId);
		ActivityPrizeDrawingController.Instance.ActivityData.ReadQuestRedDot();
		RefreshRedDot();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshFinishState(bool isFinished)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(isFinished);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(!isFinished);
		}
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(!isFinished);
		UUIItem? item3 = GetItem(6);
		if (item3 != null)
		{
			item3.SetUIActive(isFinished);
		}
	}

	public void RefreshByQuestId(int questId, int currentProgress, int targetProgress)
	{
		CachedQuestId = questId;
		RefreshQuestName(questId);
		RefreshSkipButton(questId);
		RefreshRewardPreview(questId);
		RefreshProgress(currentProgress, targetProgress);
		RefreshRedDot();
	}

	private void RefreshQuestName(int questId)
	{
		IQuest questConfig = QuestNewModel.Instance.GetQuestConfig(questId);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), questConfig.TidName);
	}

	private void RefreshSkipButton(int questId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		bool flag = QuestNewModel.Instance.CheckQuestFinished(questId);
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!flag);
		}
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
	}

	private void RefreshRewardPreview(int questId)
	{
		List<TItem> displayRewardCommonInfoFromQuestConfig = QuestNewModel.Instance.GetDisplayRewardCommonInfoFromQuestConfig(questId);
		if (displayRewardCommonInfoFromQuestConfig != null && displayRewardCommonInfoFromQuestConfig.Count != 0)
		{
			TItem tItem = displayRewardCommonInfoFromQuestConfig[0];
			int itemId = tItem.ItemData.ItemId;
			int count = tItem.Count;
			PropSmallItemGrid parameters = new PropSmallItemGrid
			{
				Data = InventoryConfig.Instance.GetItemConfig(itemId),
				ItemConfigId = itemId,
				BottomText = ((count == 0) ? "" : count.ToString())
			};
			PreviewItemGrid?.Apply(parameters);
			CachedPreviewRewardItemId = itemId;
		}
	}

	private void RefreshProgress(int currentProgress, int totalProgress)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "Ichiban_Kuji_Progress_Task", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { currentProgress, totalProgress }));
	}

	private void RefreshRedDot()
	{
		bool flag = ActivityPrizeDrawingController.Instance.ActivityData.IsCurQuestReaded();
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
	}

	private void OnClickReward(MediumItemGridExtendCallback callbackParameter)
	{
		if (CachedPreviewRewardItemId != -1)
		{
			ItemController.Instance.OpenItemTipsByItemId(CachedPreviewRewardItemId);
		}
	}
}
