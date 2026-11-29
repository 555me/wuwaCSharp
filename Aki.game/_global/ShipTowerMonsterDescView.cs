using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ShipTowerMonsterDescView : UiViewBase
{
	private static class EChildType
	{
		public const int ItemRoot = 0;

		public const int ItemAttr = 1;

		public const int ItemMonster = 2;

		public const int ItemTabComponent = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerMonsterDescView _003C_003E4__this;

		private UUIItem _003CitemRoot_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0338: Unknown result type (might be due to invalid IL or missing references)
			//IL_033d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0345: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0302: Unknown result type (might be due to invalid IL or missing references)
			//IL_0306: Unknown result type (might be due to invalid IL or missing references)
			//IL_030b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0320: Unknown result type (might be due to invalid IL or missing references)
			//IL_0322: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerMonsterDescView shipTowerMonsterDescView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				int length;
				UUIItem item;
				UUIItem item2;
				UUIItem item3;
				switch (num)
				{
				default:
					shipTowerMonsterDescView.InitDataParam();
					val2 = ((UiPanelBase)shipTowerMonsterDescView).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0089;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0089;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0165;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ef;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_027b;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_027b:
					val.GetResult();
					shipTowerMonsterDescView.ItemAttr.SetUIActive(false);
					shipTowerMonsterDescView.ItemMonster.SetUIActive(false);
					length = (shipTowerMonsterDescView.OpenParam as ShipTowerMonsterDescViewParams)?.StageData?.TeamDataList?.Count ?? 2;
					val2 = shipTowerMonsterDescView.TabComponent.RefreshTabItemByLengthAsync(length);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					break;
					IL_0089:
					val.GetResult();
					shipTowerMonsterDescView.TabComponent = new TabComponent<ShipTowerTeamTabItem>(shipTowerMonsterDescView.GetItem(3), shipTowerMonsterDescView.TabItemProxyCreate, shipTowerMonsterDescView.ToggleTwoTabCallBack, null);
					shipTowerMonsterDescView.ItemAttr = shipTowerMonsterDescView.GetItem(1);
					shipTowerMonsterDescView.ItemMonster = shipTowerMonsterDescView.GetItem(2);
					_003CitemRoot_003E5__2 = shipTowerMonsterDescView.GetItem(0);
					item = LguiUtil.Instance.CopyItem(shipTowerMonsterDescView.ItemAttr, (USceneComponent?)(object)_003CitemRoot_003E5__2);
					shipTowerMonsterDescView.InfoWordPanel = new ShipTowerMonsterWordItem();
					val2 = shipTowerMonsterDescView.InfoWordPanel.Init(item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0165;
					IL_01ef:
					val.GetResult();
					item2 = LguiUtil.Instance.CopyItem(shipTowerMonsterDescView.ItemMonster, (USceneComponent?)(object)_003CitemRoot_003E5__2);
					shipTowerMonsterDescView.MonsterListPanel = new ShipTowerMonsterListItem();
					val2 = shipTowerMonsterDescView.MonsterListPanel.Init(item2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_027b;
					IL_0165:
					val.GetResult();
					item3 = LguiUtil.Instance.CopyItem(shipTowerMonsterDescView.ItemAttr, (USceneComponent?)(object)_003CitemRoot_003E5__2);
					shipTowerMonsterDescView.InfoAttrPanel = new ShipTowerMonsterWordItem();
					val2 = shipTowerMonsterDescView.InfoAttrPanel.Init(item3);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_01ef;
				}
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CitemRoot_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CitemRoot_003E5__2 = null;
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

	private TabComponent<ShipTowerTeamTabItem>? TabComponent;

	private int CurSelectTabIndex;

	private ShipTowerMonsterWordItem? InfoAttrPanel;

	private ShipTowerMonsterWordItem? InfoWordPanel;

	private ShipTowerMonsterListItem? MonsterListPanel;

	private UUIItem? ItemAttr;

	private UUIItem? ItemMonster;

	public ShipTowerMonsterDescView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
	}

	private void InitDataParam()
	{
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

	private void TeamTabFinish()
	{
		if (TabComponent == null)
		{
			return;
		}
		Dictionary<int, ShipTowerTeamTabItem> tabItemMap = TabComponent.GetTabItemMap();
		ShipTowerMonsterDescViewParams shipTowerMonsterDescViewParams = OpenParam as ShipTowerMonsterDescViewParams;
		List<ShipTowerTeamData> list = shipTowerMonsterDescViewParams?.StageData?.TeamDataList ?? new List<ShipTowerTeamData>();
		foreach (KeyValuePair<int, ShipTowerTeamTabItem> item in tabItemMap)
		{
			int key = item.Key;
			ShipTowerTeamTabItem value = item.Value;
			if (key < list.Count)
			{
				value.UpdateName(list[key].AreaName);
			}
		}
		int num = -1;
		int? num2 = shipTowerMonsterDescViewParams?.InstId;
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].InstId == num2)
			{
				num = i;
				break;
			}
		}
		int index = ((num >= 0) ? num : 0);
		TabComponent.SelectToggleByIndex(index, bIgnored: true);
	}

	protected override void OnBeforeShow()
	{
		TeamTabFinish();
	}

	private ShipTowerTeamTabItem TabItemProxyCreate(UUIItem? uiItem, int? index)
	{
		return new ShipTowerTeamTabItem();
	}

	private void ToggleTwoTabCallBack(int index)
	{
		CurSelectTabIndex = index;
		List<ShipTowerTeamData> list = (OpenParam as ShipTowerMonsterDescViewParams)?.StageData?.TeamDataList;
		ShipTowerTeamData shipTowerTeamData = null;
		if (list != null && CurSelectTabIndex >= 0 && CurSelectTabIndex < list.Count)
		{
			shipTowerTeamData = list[CurSelectTabIndex];
		}
		if (shipTowerTeamData != null)
		{
			UpdateTeamInfo(shipTowerTeamData);
		}
	}

	private void UpdateTeamInfo(ShipTowerTeamData data)
	{
		InfoAttrPanel?.UpdateData(data.GetInfoAttr());
		ShipTowerMonsterWordItemData infoWord = data.GetInfoWord();
		if (infoWord != null)
		{
			InfoWordPanel?.UpdateData(infoWord);
		}
		InfoWordPanel?.SetActive(infoWord != null);
		MonsterListPanel?.UpdateData(data.GetMonsterListItemData());
	}
}
