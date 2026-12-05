using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeDetailEnhanceTabView : UiTabViewBase
{
	private enum EComponents
	{
		SvMulti,
		PanelTitle,
		ItemBaseGrid,
		PanelEmpty,
		ItemBlessDetail,
		ItemPropDetail,
		ItemReinforceDetail,
		PanelEmptySlot,
		SprEmptyIcon,
		TxtEmptyName,
		PanelEmptyGeneral
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeDetailEnhanceTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeDetailEnhanceTabView roverlikeDetailEnhanceTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					roverlikeDetailEnhanceTabView.ReinforceCard = new RoverlikeReinforcementCardItem();
					list.Add(roverlikeDetailEnhanceTabView.ReinforceCard.CreateThenShowByActorAsync(((UActorComponent)roverlikeDetailEnhanceTabView.GetItem(6)).GetOwner()));
					roverlikeDetailEnhanceTabView.PropCard = new RoverlikePropCardItem();
					list.Add(roverlikeDetailEnhanceTabView.PropCard.CreateThenShowByActorAsync(((UActorComponent)roverlikeDetailEnhanceTabView.GetItem(5)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				UUIMultiTemplateScrollViewComponent multiTemplateScrollViewComponent = roverlikeDetailEnhanceTabView.GetMultiTemplateScrollViewComponent(0);
				roverlikeDetailEnhanceTabView.MultiList = new MultiTemplateScrollView(multiTemplateScrollViewComponent);
				AUIBaseActor content = ((UUIScrollViewComponent)multiTemplateScrollViewComponent).GetContent();
				UActorComponent obj = ((content != null) ? ((AActor)content).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
				roverlikeDetailEnhanceTabView.MultiListAnimController = (UUIInturnAnimController?)(object)((obj is UUIInturnAnimController) ? obj : null);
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

	private MultiTemplateScrollView? MultiList;

	private UUIInturnAnimController? MultiListAnimController;

	private RoverlikeReinforcementCardItem? ReinforceCard;

	private RoverlikePropCardItem? PropCard;

	private readonly List<IMultiTemplateGridData> ScrollDataList = new List<IMultiTemplateGridData>();

	private int SelectedGridIndex = -1;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIMultiTemplateScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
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
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		RefreshList();
	}

	protected override void OnShowUiTabViewFromToggle()
	{
		if (MultiList != null)
		{
			RefreshList();
		}
	}

	protected override void OnBeforeDestroy()
	{
		MultiListAnimController = null;
	}

	private void RefreshList()
	{
		ScrollDataList.Clear();
		SelectedGridIndex = -1;
		List<RoverlikeGainEntry> list = RoverlikeModel.Instance.InstanceData?.GetRoleEnhanceList() ?? new List<RoverlikeGainEntry>();
		List<RoverlikeGainEntry> list2 = RoverlikeModel.Instance.InstanceData?.GetItemList() ?? new List<RoverlikeGainEntry>();
		RoverlikeInstanceData.SortGainEntryList(list);
		RoverlikeInstanceData.SortGainEntryList(list2);
		int num = -1;
		PushTitle("RoverRogue_SystemShow_Enhance");
		if (list.Count > 0)
		{
			foreach (RoverlikeGainEntry item in list)
			{
				int num2 = PushGrid(item);
				if (num < 0)
				{
					num = num2;
				}
			}
		}
		else
		{
			PushEmpty("RoverRogue_EnhanceNotGet");
		}
		PushTitle("RoverRogue_SystemShow_Item");
		if (list2.Count > 0)
		{
			foreach (RoverlikeGainEntry item2 in list2)
			{
				int num3 = PushGrid(item2);
				if (num < 0)
				{
					num = num3;
				}
			}
		}
		else
		{
			PushEmpty("RoverRogue_ItemNotGet");
		}
		MultiTemplateScrollViewRefreshContext multiTemplateScrollViewRefreshContext = new MultiTemplateScrollViewRefreshContext(ScrollDataList);
		multiTemplateScrollViewRefreshContext.ScrollToGridIndex = 0;
		MultiList.RefreshByData(multiTemplateScrollViewRefreshContext);
		UUIInturnAnimController? multiListAnimController = MultiListAnimController;
		if (multiListAnimController != null)
		{
			multiListAnimController.Play("", -1, true);
		}
		if (num >= 0)
		{
			SelectByGridIndex(num);
		}
		else
		{
			ShowEmptyDetail();
		}
	}

	private void PushTitle(string titleKey)
	{
		RoverlikeCollectTitleTemplateData roverlikeCollectTitleTemplateData = new RoverlikeCollectTitleTemplateData();
		roverlikeCollectTitleTemplateData.Data = new RoverlikeCollectTitleData
		{
			TitleKey = titleKey
		};
		ScrollDataList.Add(roverlikeCollectTitleTemplateData);
	}

	private int PushGrid(RoverlikeGainEntry entry)
	{
		RoverlikeEntryGridItemTemplateData roverlikeEntryGridItemTemplateData = new RoverlikeEntryGridItemTemplateData();
		roverlikeEntryGridItemTemplateData.Data = entry;
		roverlikeEntryGridItemTemplateData.OnClickCb = OnGridClick;
		roverlikeEntryGridItemTemplateData.IsSelected = IsGridSelected;
		ScrollDataList.Add(roverlikeEntryGridItemTemplateData);
		return ScrollDataList.Count - 1;
	}

	private void PushEmpty(string txt)
	{
		RoverlikeCollectEmptyItemTemplateData roverlikeCollectEmptyItemTemplateData = new RoverlikeCollectEmptyItemTemplateData();
		RoverlikeCollectEmptyData data = new RoverlikeCollectEmptyData
		{
			Txt = txt
		};
		roverlikeCollectEmptyItemTemplateData.Data = data;
		ScrollDataList.Add(roverlikeCollectEmptyItemTemplateData);
	}

	private void SelectByGridIndex(int gridIndex)
	{
		int selectedGridIndex = SelectedGridIndex;
		SelectedGridIndex = gridIndex;
		if (selectedGridIndex >= 0 && selectedGridIndex != gridIndex)
		{
			MultiList.RefreshProxyDirectly(selectedGridIndex);
		}
		MultiList.RefreshProxyDirectly(gridIndex);
		RoverlikeGainEntry entry = ScrollDataList[gridIndex].Data as RoverlikeGainEntry;
		RefreshDetail(entry);
		if (selectedGridIndex >= 0 && selectedGridIndex != gridIndex)
		{
			UiViewSequence?.PlayOrReplaySequenceByName("Switch");
		}
	}

	private void RefreshDetail(RoverlikeGainEntry? entry)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		bool flag = entry != null && (int)entry.Type == 2;
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(6);
		if (item3 != null)
		{
			item3.SetUIActive(flag);
		}
		UUIItem? item4 = GetItem(5);
		if (item4 != null)
		{
			item4.SetUIActive(!flag);
		}
		if (entry != null)
		{
			if (flag)
			{
				RoverlikeReinforcementItemData data = new RoverlikeReinforcementItemData
				{
					ConfigId = entry.ConfigId,
					IncId = entry.IncId,
					AllowToggleInteract = false
				};
				ReinforceCard?.Refresh(data, isSelected: false, 0);
			}
			else
			{
				RoverlikePropItemData data2 = new RoverlikePropItemData
				{
					ConfigId = entry.ConfigId,
					IsInGame = true,
					IncId = entry.IncId
				};
				PropCard?.Refresh(data2, isSelected: false, 0);
			}
		}
	}

	private void ShowEmptyDetail()
	{
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(7);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		UUIItem? item4 = GetItem(10);
		if (item4 != null)
		{
			item4.SetUIActive(true);
		}
	}

	private void OnGridClick(RoverlikeGainEntry data, int gridIndex)
	{
		if (gridIndex != SelectedGridIndex)
		{
			SelectByGridIndex(gridIndex);
		}
	}

	private bool IsGridSelected(RoverlikeGainEntry data, int gridIndex)
	{
		return gridIndex == SelectedGridIndex;
	}
}
