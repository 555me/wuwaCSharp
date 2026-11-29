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

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingNormalTechView : UiTabViewBase
{
	private class EComponentDefine
	{
		public const int FirstNodeItem = 0;

		public const int NodeAreaOneItem = 1;

		public const int NodeAreaTwoItem = 2;

		public const int NodeAreaThreeItem = 3;

		public const int LastNodeItem = 4;

		public const int CostListLayout = 5;

		public const int CostItem = 6;

		public const int NodeLevelUpItem = 7;

		public const int ScrollView = 8;

		public const int ScrollViewContentItem = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FishingNormalTechView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FishingNormalTechView fishingNormalTechView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					fishingNormalTechView.NodeAreaOneItem = new FishingTechAreaItem();
					list.Add(fishingNormalTechView.NodeAreaOneItem.CreateThenShowByActorAsync(((UActorComponent)fishingNormalTechView.GetItem(1)).GetOwner()));
					fishingNormalTechView.NodeAreaTwoItem = new FishingTechAreaItem();
					list.Add(fishingNormalTechView.NodeAreaTwoItem.CreateThenShowByActorAsync(((UActorComponent)fishingNormalTechView.GetItem(2)).GetOwner()));
					fishingNormalTechView.NodeAreaThreeItem = new FishingTechAreaItem();
					list.Add(fishingNormalTechView.NodeAreaThreeItem.CreateThenShowByActorAsync(((UActorComponent)fishingNormalTechView.GetItem(3)).GetOwner()));
					fishingNormalTechView.FirstNodeItem = new FishingTechNodeItem();
					list.Add(fishingNormalTechView.FirstNodeItem.CreateThenShowByActorAsync(((UActorComponent)fishingNormalTechView.GetItem(0)).GetOwner()));
					fishingNormalTechView.LastNodeItem = new FishingTechNodeItem();
					list.Add(fishingNormalTechView.LastNodeItem.CreateThenShowByActorAsync(((UActorComponent)fishingNormalTechView.GetItem(4)).GetOwner()));
					fishingNormalTechView.LevelUpItem = new FishingNormalTechViewLevelUpItem();
					list.Add(fishingNormalTechView.LevelUpItem.CreateThenShowByActorAsync(((UActorComponent)fishingNormalTechView.GetItem(7)).GetOwner()));
					fishingNormalTechView.CostLayout = new GenericLayout<FishingNormalTechCostItem, int>((UUILayoutBase)(object)fishingNormalTechView.GetHorizontalLayout(5), fishingNormalTechView.InitItem);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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
				fishingNormalTechView.LastNodeItem.OnClickToggleBack = fishingNormalTechView.OnClickItem;
				fishingNormalTechView.FirstNodeItem.OnClickToggleBack = fishingNormalTechView.OnClickItem;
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

	public const int TECH_NODE_AREA_ONE = 1;

	public const int TECH_NODE_AREA_TWO = 2;

	public const int TECH_NODE_AREA_THREE = 3;

	private FishingTechNodeItem FirstNodeItem;

	private FishingTechAreaItem NodeAreaOneItem;

	private FishingTechAreaItem NodeAreaTwoItem;

	private FishingTechAreaItem NodeAreaThreeItem;

	private FishingTechNodeItem LastNodeItem;

	private FishingNormalTechViewLevelUpItem LevelUpItem;

	private GenericLayout<FishingNormalTechCostItem, int> CostLayout;

	private UUIExtendToggle CurrentSelectToggle;

	private int LastSelectNodeId;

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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		NodeAreaOneItem.OnClickToggleBack = OnClickItem;
		NodeAreaTwoItem.OnClickToggleBack = OnClickItem;
		NodeAreaThreeItem.OnClickToggleBack = OnClickItem;
		foreach (var (num2, list2) in FishingModel.Instance.NormalTechNodeMap)
		{
			switch (num2)
			{
			case 1:
				NodeAreaOneItem?.RefreshNodeList(list2.ToArray());
				break;
			case 2:
				NodeAreaTwoItem?.RefreshNodeList(list2.ToArray());
				break;
			case 3:
				NodeAreaThreeItem?.RefreshNodeList(list2.ToArray());
				break;
			}
		}
		IFishingTechNode firstNode = FishingModel.Instance.GetFirstNode();
		FirstNodeItem?.RefreshNode(firstNode);
		IFishingTechNode lastNode = FishingModel.Instance.GetLastNode();
		LastNodeItem?.RefreshNode(lastNode);
		IFishingTechNode fishingTechNode = null;
		fishingTechNode = ((ExtraParams == null) ? FishingModel.Instance.GetFirstUnlockNode() : FishingModel.Instance.GetNormalTechNodeById((int)ExtraParams));
		if (fishingTechNode == null)
		{
			return;
		}
		if (fishingTechNode.Area == 0)
		{
			FirstNodeItem.SelectNode();
		}
		else if (fishingTechNode.Area == 4)
		{
			LastNodeItem.SelectNode();
		}
		else
		{
			NodeAreaOneItem?.FindAndSelectNode(fishingTechNode);
			NodeAreaTwoItem?.FindAndSelectNode(fishingTechNode);
			NodeAreaThreeItem?.FindAndSelectNode(fishingTechNode);
		}
		if (fishingTechNode.Area < 3)
		{
			return;
		}
		((ULGUIBehaviour)GetScrollViewWithScrollbar(8)).OnLateUpdate.Bind((Action<float>)((float _) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Expected Obj, but got Unknown
			TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float num3) =>
			{
				GetScrollViewWithScrollbar(8).ScrollTo(LastNodeItem.GetRootItem(), false);
			}), (Stat)null, (string)null);
			((FScriptDelegate)((ULGUIBehaviour)GetScrollViewWithScrollbar(8)).OnLateUpdate).Unbind();
		}));
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
	}

	private void RefreshView()
	{
		CostLayout?.RefreshByData(new _003C_003Ez__ReadOnlyArray<int>(new int[5] { 38, 37, 29, 30, 31 }));
	}

	private void OnClickItem(IFishingTechNode node, UUIExtendToggle toggle)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (LastSelectNodeId != 0)
		{
			if (!FishingModel.Instance.GetFishingTechUnlock(LastSelectNodeId))
			{
				UUIExtendToggle currentSelectToggle = CurrentSelectToggle;
				if (currentSelectToggle != null)
				{
					currentSelectToggle.SetToggleState((EToggleState)2, false, false, false);
				}
			}
			else
			{
				UUIExtendToggle currentSelectToggle2 = CurrentSelectToggle;
				if (currentSelectToggle2 != null)
				{
					currentSelectToggle2.SetToggleState((EToggleState)0, false, false, false);
				}
			}
		}
		else
		{
			UUIExtendToggle currentSelectToggle3 = CurrentSelectToggle;
			if (currentSelectToggle3 != null)
			{
				currentSelectToggle3.SetToggleState((EToggleState)0, false, false, false);
			}
		}
		CurrentSelectToggle = toggle;
		LastSelectNodeId = node.ConfigId;
		LevelUpItem?.SetUiActive(visibility: true);
		LevelUpItem?.RefreshView(node);
	}

	private FishingNormalTechCostItem InitItem()
	{
		return new FishingNormalTechCostItem();
	}
}
