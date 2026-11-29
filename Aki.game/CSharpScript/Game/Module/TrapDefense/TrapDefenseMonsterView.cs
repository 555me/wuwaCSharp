using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseMonsterView(UiViewInfo info) : UiViewBase(info)
{
	private class EChildType
	{
		public const int ItemCaption = 0;

		public const int ItemTabComponent = 1;

		public const int ItemRootMonsterType = 2;

		public const int ScrollMonsterType = 3;

		public const int ItemMonsterType = 4;

		public const int ItemRootMonsterWave = 5;

		public const int ScrollMonsterWave = 6;

		public const int ItemMonsterWave = 7;

		public const int ItemEmptyInfo = 8;

		public const int ItemMonsterDesc = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMonsterView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0290: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseMonsterView trapDefenseMonsterView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar;
				AActor owner;
				AUIBaseActor gridActor;
				UUIDynScrollViewComponent uIDynScrollViewComponent;
				UUIItem item;
				UUIItem item2;
				switch (num)
				{
				default:
					val2 = ((UiPanelBase)trapDefenseMonsterView).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_007f;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007f;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0179;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0247;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0179:
					val.GetResult();
					scrollViewWithScrollbar = trapDefenseMonsterView.GetScrollViewWithScrollbar(3);
					owner = ((UActorComponent)trapDefenseMonsterView.GetItem(4)).GetOwner();
					gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
					trapDefenseMonsterView.ScrollMonsterType = new GenericScrollViewNew<TrapDefenseMonsterTypeItem, TrapDefenseMonsterTypeData>(scrollViewWithScrollbar, trapDefenseMonsterView.CreateItemMonsterType, gridActor, isRefreshAsync: true);
					uIDynScrollViewComponent = trapDefenseMonsterView.GetUIDynScrollViewComponent(6);
					item = trapDefenseMonsterView.GetItem(7);
					trapDefenseMonsterView.ScrollMonsterWaveDynamic = new DynamicScrollView<TrapDefenseMonsterWaveItem, TrapDefenseMonsterWaveDynamicItem, TrapDefenseMonsterWaveData>(uIDynScrollViewComponent, item, new TrapDefenseMonsterWaveDynamicItem(), trapDefenseMonsterView.CreateItemMonsterWave);
					val2 = trapDefenseMonsterView.ScrollMonsterWaveDynamic.Init();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0247;
					IL_007f:
					val.GetResult();
					trapDefenseMonsterView.PopupCaption = new PopupCaptionItem(trapDefenseMonsterView.GetItem(0));
					trapDefenseMonsterView.PopupCaption.SetCloseCallBack(trapDefenseMonsterView.OnBtnClose);
					trapDefenseMonsterView.PopupCaption.SetHelpBtnActive(state: true);
					trapDefenseMonsterView.PopupCaption.SetHelpCallBack(trapDefenseMonsterView.OnBtnHelp);
					trapDefenseMonsterView.TabComponent = new TabComponent<ShipTowerTeamTabItem>(trapDefenseMonsterView.GetItem(1), trapDefenseMonsterView.CreateTabItem, trapDefenseMonsterView.OnClickTabItem, null);
					trapDefenseMonsterView.TabDataList = trapDefenseMonsterView.ViewModel.GetTabList();
					val2 = trapDefenseMonsterView.TabComponent.RefreshTabItemByLengthAsync(trapDefenseMonsterView.TabDataList.Count);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0179;
					IL_0247:
					val.GetResult();
					item2 = trapDefenseMonsterView.GetItem(9);
					trapDefenseMonsterView.PanelMonsterDesc = new TrapDefenseMonsterDescPanel();
					val2 = trapDefenseMonsterView.PanelMonsterDesc.Init(item2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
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

	private bool FirstInitWave = true;

	public PopupCaptionItem PopupCaption;

	public TabComponent<ShipTowerTeamTabItem> TabComponent;

	public List<ITrapDefenseTab<ETrapDefenseMonsterTabType>> TabDataList;

	public GenericScrollViewNew<TrapDefenseMonsterTypeItem, TrapDefenseMonsterTypeData> ScrollMonsterType;

	public DynamicScrollView<TrapDefenseMonsterWaveItem, TrapDefenseMonsterWaveDynamicItem, TrapDefenseMonsterWaveData> ScrollMonsterWaveDynamic;

	public TrapDefenseMonsterDescPanel PanelMonsterDesc;

	public TrapDefenseMonsterViewModel ViewModel = TrapDefenseModel.Instance.ViewModelMonster;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIDynScrollViewComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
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

	protected override void OnStart()
	{
		InitTab();
	}

	public void InitTab()
	{
		foreach (var (index, shipTowerTeamTabItem2) in TabComponent.GetTabItemMap())
		{
			shipTowerTeamTabItem2.UpdateName(TabDataList[index].TabNameKey);
			shipTowerTeamTabItem2.UpdateRedDotVisible(visible: false);
		}
		TabComponent.SelectToggleByIndex(GetJumpTabIndex(), bIgnored: true);
	}

	public int GetJumpTabIndex()
	{
		ETrapDefenseMonsterTabType? jumpTabType = ViewModel.JumpTabType;
		if (!jumpTabType.HasValue || jumpTabType == ETrapDefenseMonsterTabType.MonsterType)
		{
			return 0;
		}
		return TabDataList.FindIndex((ITrapDefenseTab<ETrapDefenseMonsterTabType> tab) => tab.TabType == jumpTabType);
	}

	protected override void OnAddEventListener()
	{
	}

	protected override void OnRemoveEventListener()
	{
	}

	protected override void OnBeforeShow()
	{
	}

	protected override void OnBeforeDestroy()
	{
		ViewModel.OnViewClose();
	}

	protected override void OnAfterDestroy()
	{
	}

	public void OnBtnHelp()
	{
		int helpIdMonster = TrapDefenseConfig.Instance.GetHelpIdMonster();
		HelpController.Instance.OpenHelpById(helpIdMonster);
	}

	public void OnBtnClose()
	{
		CloseMe();
	}

	public ShipTowerTeamTabItem CreateTabItem(UUIItem? item, int? index)
	{
		return new ShipTowerTeamTabItem();
	}

	public void OnClickTabItem(int index)
	{
		switch (TabDataList[index].TabType)
		{
		case ETrapDefenseMonsterTabType.MonsterType:
			ShowMonsterType();
			break;
		case ETrapDefenseMonsterTabType.MonsterWave:
			ShowMonsterWaveDynamic();
			break;
		}
	}

	public void SetTabItemContentShow(int childType)
	{
		foreach (int item2 in new List<int> { 2, 5 })
		{
			UUIItem? item = GetItem(item2);
			if (item != null)
			{
				item.SetUIActive(childType == item2);
			}
		}
	}

	public void ShowMonsterType()
	{
		SetTabItemContentShow(2);
		int lastSelectIndex = ScrollMonsterType.GetSelectedIndex();
		List<TrapDefenseMonsterTypeData> monsterTypeDataList = ViewModel.GetMonsterTypeDataList();
		ScrollMonsterType.RefreshByData(monsterTypeDataList, () =>
		{
			ScrollMonsterType.SelectGridProxy(Math.Max(lastSelectIndex, 0));
		}, playGridAnim: true);
		bool flag = monsterTypeDataList.Count > 0;
		SetEmptyInfoVisible(!flag);
		PanelMonsterDesc.SetActive(flag);
	}

	public void ShowMonsterWaveDynamic()
	{
		ViewModel.GetMonsterTypeDataList(showInInstance: false);
		SetTabItemContentShow(5);
		List<TrapDefenseMonsterWaveData> monsterWaveDataList = ViewModel.GetMonsterWaveDataList();
		ScrollMonsterWaveDynamic.RefreshByData(monsterWaveDataList.ToArray(), keepContentPosition: true);
		ScrollToCheckDynamic(monsterWaveDataList);
		bool flag = monsterWaveDataList.Count > 0;
		SetEmptyInfoVisible(!flag);
		PanelMonsterDesc.SetActive(flag);
	}

	public void ScrollToCheckDynamic(List<TrapDefenseMonsterWaveData> dataList)
	{
		if (FirstInitWave)
		{
			FirstInitWave = false;
			TrapDefenseMonsterWaveData curWave = dataList.Find((TrapDefenseMonsterWaveData wave) => wave.IsInTheCurrentWave());
			if (curWave != null)
			{
				int index = dataList.FindIndex((TrapDefenseMonsterWaveData wave) => wave == curWave);
				LateScrollToDynamic(index);
				SetWaveSelectMonsterData(curWave, curWave.GetMonsterDataList()[0]);
				return;
			}
		}
		if (ViewModel.IsSameLevel() && ViewModel.Model.BattleData.GetBatch() > dataList.Count)
		{
			int index2 = dataList.Count - 1;
			LateScrollToDynamic(index2);
			SetWaveSelectMonsterData(dataList[index2], dataList[index2].GetMonsterDataList()[0]);
		}
		if (ViewModel.WaveSelectMonsterData != null)
		{
			PanelMonsterDesc.UpdateData(ViewModel.WaveSelectMonsterData);
		}
		else
		{
			SetWaveSelectMonsterData(dataList[0], dataList[0].GetMonsterDataList()[0]);
		}
	}

	public void LateScrollToDynamic(int index)
	{
		ScrollMonsterWaveDynamic?.BindLateUpdate((float _) =>
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			ScrollMonsterWaveDynamic?.ScrollToItemIndex(index);
			ScrollMonsterWaveDynamic?.UnBindLateUpdate();
		});
	}

	public void SetEmptyInfoVisible(bool visible)
	{
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
	}

	public TrapDefenseMonsterTypeItem CreateItemMonsterType()
	{
		return new TrapDefenseMonsterTypeItem
		{
			OnSelectMonsterCallBack = OnSelectMonsterTypeMonster
		};
	}

	public TrapDefenseMonsterWaveItem CreateItemMonsterWave(TrapDefenseMonsterWaveData data, UUIItem uiItem, int index)
	{
		return new TrapDefenseMonsterWaveItem
		{
			OnSelectMonsterCallBack = OnSelectMonsterWaveMonster
		};
	}

	public void OnSelectMonsterTypeMonster(TrapDefenseMonsterData data)
	{
		PanelMonsterDesc.UpdateData(data);
	}

	public void OnSelectMonsterWaveMonster(TrapDefenseMonsterData data, TrapDefenseMonsterWaveData waveData)
	{
		SetWaveSelectMonsterData(waveData, data);
		UpdateWaveSelectState();
	}

	public void SetWaveSelectMonsterData(TrapDefenseMonsterWaveData waveData, TrapDefenseMonsterData data)
	{
		ViewModel.SetWaveSelectMonsterData(waveData, data);
		PanelMonsterDesc.UpdateData(data);
	}

	public void UpdateWaveSelectState()
	{
		TrapDefenseMonsterWaveItem[] scrollItemItems = ScrollMonsterWaveDynamic.GetScrollItemItems();
		for (int i = 0; i < scrollItemItems.Length; i++)
		{
			scrollItemItems[i].UpdateSelectState();
		}
	}
}
