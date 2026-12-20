using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleExploreView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponents
	{
		CaptionItem,
		LoopSv,
		ExploreItem,
		PnlToggle,
		PnlHLayout,
		TogTopTabItem,
		TexMapDeco,
		BtnMapChange
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChronicleExploreView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChronicleExploreView chronicleExploreView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CommonTabComponentData<CommonTabItem> data = new CommonTabComponentData<CommonTabItem>(chronicleExploreView.ProxyCreate, chronicleExploreView.ToggleCallBack, chronicleExploreView.GetCommonData);
					chronicleExploreView.TabComponent = new TabComponentWithCaptionItem<CommonTabItem>(chronicleExploreView.GetItem(0), data, chronicleExploreView.CloseClick);
					chronicleExploreView.TabComponent.SetTabRootActive(active: false);
					chronicleExploreView.TabComponent.SetTabComponentShowState(state: false);
					chronicleExploreView.TabComponent.SetHelpButtonShowState(state: false);
					chronicleExploreView.ChangeZoneItem = new ChronicleChangeZoneItem
					{
						BlurSourceView = chronicleExploreView
					};
					chronicleExploreView.ChangeZoneItem.OnChangeZoneClick = chronicleExploreView.OnChangeZoneClick;
					UniTask val = chronicleExploreView.ChangeZoneItem.CreateThenShowByActorAsync(((UActorComponent)chronicleExploreView.GetItem(7)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
				chronicleExploreView.OpenZoneId = ((chronicleExploreView.OpenParam is int num2) ? num2 : 0);
				chronicleExploreView.RefreshAllInfo();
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

	private TabComponentWithCaptionItem<CommonTabItem>? TabComponent;

	private ChronicleChangeZoneItem? ChangeZoneItem;

	private TabComponent<ChronicleExploreStateItem>? StateTabGroup;

	private LoopScrollView<ChronicleExploreAreaItem, ExploreAreaData>? AreaScroll;

	private List<ExploreStateData> StateDataList = new List<ExploreStateData>();

	private int CurSelectStateIndex;

	private int OpenZoneId;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		if (TabComponent != null)
		{
			TabComponent.Destroy();
			TabComponent = null;
		}
		if (StateTabGroup != null)
		{
			StateTabGroup.Destroy();
			StateTabGroup = null;
		}
	}

	private void RefreshAllInfo()
	{
		IReadOnlyList<ChronicleZoneData> zoneDataList = ChronicleModel.Instance.GetZoneDataList();
		if (zoneDataList.Count != 0)
		{
			ChronicleZoneData chronicleZoneData = zoneDataList[0];
			if (OpenZoneId > 0)
			{
				chronicleZoneData = ChronicleModel.Instance.GetZoneData(OpenZoneId) ?? chronicleZoneData;
			}
			ChangeZoneItem?.UpdateZoneList(new List<ChronicleZoneData>(zoneDataList));
			ChangeZoneItem?.Refresh(chronicleZoneData);
			RefreshByZone(chronicleZoneData);
		}
	}

	private void RefreshByZone(ChronicleZoneData zoneData)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		OpenZoneId = zoneData.ZoneId;
		CurSelectStateIndex = 0;
		WanderingTrailsZone zoneConfig = zoneData.ZoneConfig;
		SetTextureShowUntilLoaded(zoneConfig.ZoneLogo, GetTexture(6));
		StateDataList = ChronicleModel.Instance.GetExploreStateDataListByZone(zoneData.ZoneId);
		RefreshStateTab();
	}

	private void RefreshStateTab()
	{
		int num = 0;
		foreach (ExploreStateData stateData in StateDataList)
		{
			if (!stateData.IsNoneState)
			{
				num++;
			}
		}
		bool flag = num > 1;
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (!flag)
		{
			RefreshAreaList();
			return;
		}
		if (StateTabGroup == null)
		{
			StateTabGroup = new TabComponent<ChronicleExploreStateItem>(GetItem(3), CreateStateTabItem, OnStateTabSelected, GetItem(5));
		}
		StateTabGroup.RefreshTabItemByLength(StateDataList.Count, RefreshStateTabFinish);
	}

	private void RefreshStateTabFinish()
	{
		if (StateTabGroup == null)
		{
			return;
		}
		foreach (KeyValuePair<int, ChronicleExploreStateItem> item in StateTabGroup.GetTabItemMap())
		{
			int key = item.Key;
			if (key >= 0 && key < StateDataList.Count)
			{
				item.Value.UpdateView(StateDataList[key]);
			}
		}
		StateTabGroup.SelectToggleByIndex(0, bIgnored: true);
	}

	private ChronicleExploreStateItem CreateStateTabItem(UUIItem? item, int? index)
	{
		return new ChronicleExploreStateItem();
	}

	private void OnStateTabSelected(int index)
	{
		CurSelectStateIndex = index;
		RefreshAreaList();
	}

	private void RefreshAreaList()
	{
		UUILoopScrollViewComponent loopScrollViewComponent = GetLoopScrollViewComponent(1);
		if (loopScrollViewComponent != null)
		{
			if (AreaScroll == null)
			{
				AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
				AreaScroll = new LoopScrollView<ChronicleExploreAreaItem, ExploreAreaData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateAreaItem, isAsync: true);
			}
			List<ExploreAreaData> data = new List<ExploreAreaData>();
			if (CurSelectStateIndex >= 0 && CurSelectStateIndex < StateDataList.Count)
			{
				data = StateDataList[CurSelectStateIndex].ExploreAreaDataList;
			}
			AreaScroll.RefreshByData(data, keepContentPosition: false, null, playGridAnim: true);
		}
	}

	private ChronicleExploreAreaItem CreateAreaItem()
	{
		return new ChronicleExploreAreaItem
		{
			OnAreaItemClick = OnAreaItemClick
		};
	}

	private void OnAreaItemClick(ExploreAreaData areaData)
	{
		ChronicleController.Instance.OpenExploreDetailView(OpenZoneId, areaData.AreaId);
	}

	private CommonTabItem ProxyCreate(UUIItem? uiItem, int? index)
	{
		return new CommonTabItem();
	}

	private void ToggleCallBack(int index)
	{
	}

	private CommonTabData? GetCommonData(int index)
	{
		return null;
	}

	private void CloseClick()
	{
		CloseMe();
	}

	private void OnChangeZoneClick(ChronicleZoneData zoneData)
	{
		RefreshByZone(zoneData);
	}
}
