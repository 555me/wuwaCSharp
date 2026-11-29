using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeDetailBlessTabView : UiTabViewBase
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
		TexEmptyIcon,
		TxtEmptyName,
		PanelEmptyGeneral
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeDetailBlessTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeDetailBlessTabView roverlikeDetailBlessTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roverlikeDetailBlessTabView.DetailCard = new RoverlikeBlessingCardItem();
					UniTask val = roverlikeDetailBlessTabView.DetailCard.CreateThenShowByActorAsync(((UActorComponent)roverlikeDetailBlessTabView.GetItem(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
				UUIMultiTemplateScrollViewComponent multiTemplateScrollViewComponent = roverlikeDetailBlessTabView.GetMultiTemplateScrollViewComponent(0);
				roverlikeDetailBlessTabView.MultiList = new MultiTemplateScrollView(multiTemplateScrollViewComponent);
				AUIBaseActor content = ((UUIScrollViewComponent)multiTemplateScrollViewComponent).GetContent();
				UActorComponent obj = ((content != null) ? ((AActor)content).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
				roverlikeDetailBlessTabView.MultiListAnimController = (UUIInturnAnimController?)(object)((obj is UUIInturnAnimController) ? obj : null);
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

	private RoverlikeBlessingCardItem? DetailCard;

	private readonly List<IMultiTemplateGridData> ScrollDataList = new List<IMultiTemplateGridData>();

	private int SelectedGridIndex = -1;

	private List<int> SlotList = new List<int>();

	private int FirstSlotIndex = -1;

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
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(false);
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
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		ScrollDataList.Clear();
		SelectedGridIndex = -1;
		List<RoverlikeGainEntry> obj = RoverlikeModel.Instance.InstanceData?.GetBlessList() ?? new List<RoverlikeGainEntry>();
		RoverlikeActivityController instance = RoverlikeActivityController.Instance;
		object obj2;
		if (instance == null)
		{
			obj2 = null;
		}
		else
		{
			RoverlikeActivityData? currentActivityData = instance.GetCurrentActivityData();
			if (currentActivityData == null)
			{
				obj2 = null;
			}
			else
			{
				RoverRogueActivity value = currentActivityData.GetParamConfig().Value;
				obj2 = value.SlotList();
			}
		}
		if (obj2 == null)
		{
			obj2 = Array.Empty<int>();
		}
		int[] array = (int[])obj2;
		HashSet<int> hashSet = new HashSet<int>(array);
		Dictionary<int, RoverlikeGainEntry> dictionary = new Dictionary<int, RoverlikeGainEntry>();
		List<RoverlikeGainEntry> list = new List<RoverlikeGainEntry>();
		foreach (RoverlikeGainEntry item in obj)
		{
			Nullable blessConfig = RoverlikeConfig.Instance.GetBlessConfig(item.ConfigId);
			if (blessConfig.HasValue)
			{
				RoverRogueBless value2 = blessConfig.Value;
				if (hashSet.Contains(value2.SlotId))
				{
					value2 = blessConfig.Value;
					dictionary[value2.SlotId] = item;
					continue;
				}
			}
			list.Add(item);
		}
		PushTitle("RoverRogue_SystemShow_CoreBlessing");
		int count = ScrollDataList.Count;
		SlotList = new List<int>(array);
		FirstSlotIndex = count;
		int[] array2 = array;
		foreach (int key in array2)
		{
			dictionary.TryGetValue(key, out var value3);
			RoverlikeGainEntry entry = value3 ?? new RoverlikeGainEntry();
			PushGrid(entry, isSlotGroup: true);
		}
		RoverlikeInstanceData.SortGainEntryList(list);
		PushTitle("RoverRogue_SystemShow_NormalBlessing");
		if (list.Count > 0)
		{
			foreach (RoverlikeGainEntry item2 in list)
			{
				PushGrid(item2);
			}
		}
		else
		{
			PushEmpty("RoverRogue_BlessingNotGet");
		}
		MultiTemplateScrollViewRefreshContext multiTemplateScrollViewRefreshContext = new MultiTemplateScrollViewRefreshContext(ScrollDataList);
		multiTemplateScrollViewRefreshContext.ScrollToGridIndex = 0;
		MultiList.RefreshByData(multiTemplateScrollViewRefreshContext);
		UUIInturnAnimController? multiListAnimController = MultiListAnimController;
		if (multiListAnimController != null)
		{
			multiListAnimController.Play("", -1, true);
		}
		SelectByGridIndex(count);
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

	private int PushGrid(RoverlikeGainEntry entry, bool isSlotGroup = false)
	{
		RoverlikeEntryGridItemTemplateData roverlikeEntryGridItemTemplateData = new RoverlikeEntryGridItemTemplateData();
		roverlikeEntryGridItemTemplateData.Data = entry;
		roverlikeEntryGridItemTemplateData.OnClickCb = OnGridClick;
		roverlikeEntryGridItemTemplateData.IsSelected = IsGridSelected;
		if (isSlotGroup)
		{
			roverlikeEntryGridItemTemplateData.GetSlotId = GetSlotIdByGridIndex;
		}
		ScrollDataList.Add(roverlikeEntryGridItemTemplateData);
		return ScrollDataList.Count - 1;
	}

	private int GetSlotIdByGridIndex(int gridIndex)
	{
		int num = gridIndex - FirstSlotIndex;
		if (FirstSlotIndex < 0 || num < 0 || num >= SlotList.Count)
		{
			return 0;
		}
		return SlotList[num];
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
		if (entry == null || entry.ConfigId <= 0)
		{
			int num = SelectedGridIndex - FirstSlotIndex;
			if (FirstSlotIndex >= 0 && num >= 0 && num < SlotList.Count)
			{
				ShowSlotEmptyDetail(SlotList[num]);
			}
			else
			{
				ShowEmptyDetail();
			}
			return;
		}
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(10);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		RoverlikeBlessingItemData data = new RoverlikeBlessingItemData
		{
			BlessId = entry.ConfigId,
			IncId = entry.IncId,
			AllowToggleInteract = false
		};
		DetailCard?.Refresh(data, isSelected: false, 0);
	}

	private void ShowSlotEmptyDetail(int slotId)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(7);
		if (item3 != null)
		{
			item3.SetUIActive(true);
		}
		Nullable val = RoverlikeActivityController.Instance?.GetCurrentActivityData()?.GetParamConfig();
		if (!val.HasValue)
		{
			return;
		}
		RoverRogueActivity value = val.Value;
		string text = null;
		DicIntString val3;
		for (int i = 0; i < value.SlotEmptyIconLength; i++)
		{
			Nullable val2 = value.SlotEmptyIcon(i);
			if (val2.HasValue)
			{
				val3 = val2.GetValueOrDefault();
				if (val3.Key == slotId)
				{
					val3 = val2.Value;
					text = val3.Value;
					break;
				}
			}
		}
		UUITexture texture = GetTexture(8);
		if (texture != null)
		{
			if (text != null)
			{
				SetTextureShowUntilLoaded(text, texture);
			}
			else
			{
				((UUIItem)texture).SetUIActive(false);
			}
		}
		string text2 = null;
		for (int j = 0; j < value.SlotNameLength; j++)
		{
			Nullable val4 = value.SlotName(j);
			if (val4.HasValue)
			{
				val3 = val4.GetValueOrDefault();
				if (val3.Key == slotId)
				{
					val3 = val4.Value;
					text2 = val3.Value;
					break;
				}
			}
		}
		UUIText text3 = GetText(9);
		if (text3 != null && text2 != null)
		{
			LguiUtil.Instance.SetLocalTextNew(text3, text2);
		}
	}

	private void ShowEmptyDetail()
	{
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(10);
		if (item3 != null)
		{
			item3.SetUIActive(true);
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
