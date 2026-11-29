using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingNormalTechViewLevelUpItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int CubeBgItem = 0;

		public const int CircleBgItem = 1;

		public const int TechTexture = 2;

		public const int TechTitleText = 3;

		public const int TechLevelText = 4;

		public const int TechDesText = 5;

		public const int LevelUpItemLayout = 6;

		public const int LevelUpItem = 7;

		public const int CostItem = 8;

		public const int LevelUpBtn = 9;

		public const int NotEnoughItem = 10;

		public const int MaxLevelItem = 11;

		public const int LevelDesText = 12;

		public const int CostPanelItem = 13;

		public const int CannotLevelUpReasonText = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FishingNormalTechViewLevelUpItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FishingNormalTechViewLevelUpItem fishingNormalTechViewLevelUpItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					fishingNormalTechViewLevelUpItem.ItemLayout = new GenericLayout<FishingTechLevelUpItem, IFishingTechLevelUpItem>((UUILayoutBase)(object)fishingNormalTechViewLevelUpItem.GetHorizontalLayout(6), fishingNormalTechViewLevelUpItem.InitItem);
					fishingNormalTechViewLevelUpItem.CostItem = new FishingTechCostItem();
					UniTask val = fishingNormalTechViewLevelUpItem.CostItem.CreateThenShowByActorAsync(((UActorComponent)fishingNormalTechViewLevelUpItem.GetItem(8)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
				fishingNormalTechViewLevelUpItem.CostItem.RefreshCost(27, 0);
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

	private GenericLayout<FishingTechLevelUpItem, IFishingTechLevelUpItem>? ItemLayout;

	private FishingTechCostItem? CostItem;

	private IFishingTechNode? Node;

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action(OnClickLevelUpBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add<int>(EEventName.OnFishingTechNodeRefresh, OnFishingTechNodeRefresh);
		EventSystem.Instance.Add(EEventName.FishingTechViewComeBack, (Action)FishingTechViewComeBack);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnFishingTechNodeRefresh, (Delegate)new Action<int>(OnFishingTechNodeRefresh));
		EventSystem.Instance.Remove(EEventName.FishingTechViewComeBack, (Action)FishingTechViewComeBack);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnFishingTechNodeRefresh(int nodeId)
	{
		IFishingTechNode? node = Node;
		if (node == null || node.ConfigId != nodeId)
		{
			IFishingTechNode? node2 = Node;
			if (node2 == null || node2.PreNode != nodeId)
			{
				return;
			}
		}
		RefreshView(Node);
	}

	private void FishingTechViewComeBack()
	{
		if (Node != null)
		{
			RefreshView(Node);
		}
	}

	public void RefreshView(IFishingTechNode node)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		FishingTech fishingTechById = FishingConfig.Instance.GetFishingTechById(node.ConfigId);
		Node = node;
		SetTextureByPath(fishingTechById.Icon, GetTexture(2));
		bool flag = Node.NodeType == EFishingTechNodeType.Core;
		GetItem(0).SetUIActive(flag);
		GetItem(1).SetUIActive(!flag);
		LguiUtil.Instance.SetLocalTextNew(GetText(12), FishingDefine.fishingNodeTypeText[(int)node.NodeType]);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), fishingTechById.Name);
		int techNodeCurrentLevel = FishingModel.Instance.GetTechNodeCurrentLevel(node.ConfigId);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "PrefabTextItem_3692737534_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(techNodeCurrentLevel));
		int effectLength = fishingTechById.EffectLength;
		if (techNodeCurrentLevel >= effectLength)
		{
			GetItem(13).SetUIActive(false);
			GetItem(11).SetUIActive(true);
			GetItem(10).SetUIActive(false);
			((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(false);
			int techEffectId = fishingTechById.Effect(effectLength - 1);
			FishingTechEffect fishingTechEffectById = FishingConfig.Instance.GetFishingTechEffectById(techEffectId);
			LguiUtil.Instance.SetLocalTextNew(GetText(5), fishingTechEffectById.Desc, fishingTechEffectById.ShowParams());
			CostItem?.SetUiActive(visibility: false);
			return;
		}
		GetItem(13).SetUIActive(true);
		GetItem(11).SetUIActive(false);
		bool nodePreNodeUnlock = FishingModel.Instance.GetNodePreNodeUnlock(node.ConfigId);
		bool nodeLevelUpItemEnough = FishingModel.Instance.GetNodeLevelUpItemEnough(node.ConfigId);
		GetItem(10).SetUIActive(!nodePreNodeUnlock || !nodeLevelUpItemEnough);
		if (!nodePreNodeUnlock)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(14), "FishingTechLevelUpNotPreNodeLock");
		}
		else if (!nodeLevelUpItemEnough)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(14), "FishingTechLevelUpNotEnough");
		}
		((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(nodePreNodeUnlock & nodeLevelUpItemEnough);
		GetItem(11).SetUIActive(false);
		int techEffectId2 = fishingTechById.Effect(techNodeCurrentLevel);
		FishingTechEffect fishingTechEffectById2 = FishingConfig.Instance.GetFishingTechEffectById(techEffectId2);
		List<IFishingTechLevelUpItem> list = new List<IFishingTechLevelUpItem>();
		Dictionary<int, int> dictionary = fishingTechEffectById2.Consume();
		bool uiActive = false;
		foreach (KeyValuePair<int, int> item3 in dictionary)
		{
			if (item3.Key == 27)
			{
				CostItem?.RefreshCost(item3.Key, item3.Value);
				uiActive = true;
				continue;
			}
			FishingTechLevelUpItemData item = new FishingTechLevelUpItemData
			{
				ItemId = item3.Key,
				ItemNeedNum = item3.Value
			};
			list.Add(item);
		}
		ItemLayout?.RefreshByData(list);
		CostItem?.SetUiActive(uiActive);
		if (techNodeCurrentLevel == 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(5), fishingTechEffectById2.Desc, fishingTechEffectById2.ShowParams());
			return;
		}
		int techEffectId3 = fishingTechById.Effect(techNodeCurrentLevel - 1);
		FishingTechEffect fishingTechEffectById3 = FishingConfig.Instance.GetFishingTechEffectById(techEffectId3);
		List<string> list2 = new List<string>();
		int showParamsLength = fishingTechEffectById3.ShowParamsLength;
		for (int i = 0; i < showParamsLength; i++)
		{
			string item2 = fishingTechEffectById3.ShowParams(i) + "->" + fishingTechEffectById2.ShowParams(i);
			list2.Add(item2);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(5), fishingTechEffectById2.Desc, list2.ToArray());
	}

	private FishingTechLevelUpItem InitItem()
	{
		return new FishingTechLevelUpItem();
	}

	private void OnClickLevelUpBtn()
	{
		if (Node != null)
		{
			FishingController.Instance.RequestFishingTechLevelUp(Node.ConfigId);
		}
	}
}
