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

public class FishingRoleTechView : UiTabViewBase
{
	private class EComponentDefine
	{
		public const int RoleTexture = 0;

		public const int LeftToggleItem = 1;

		public const int RightToggleItem = 2;

		public const int RoleTechNodeItemLayout = 3;

		public const int RoleTechNodeItem = 4;

		public const int CostItem = 5;

		public const int NeedItemLayout = 6;

		public const int NeedItem = 7;

		public const int LevelUpBtn = 8;

		public const int NotEnoughItem = 9;

		public const int MaxLevelItem = 10;

		public const int LeftToggleRedDotItem = 11;

		public const int RightToggleRedDotItem = 12;

		public const int RoleTypeRootItem = 13;

		public const int CostDesItem = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FishingRoleTechView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FishingRoleTechView fishingRoleTechView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					fishingRoleTechView.RightToggle = new RoleTechToggle();
					val2 = fishingRoleTechView.RightToggle.CreateThenShowByActorAsync(((UActorComponent)fishingRoleTechView.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_0095;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0095;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0111;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0111:
					val.GetResult();
					fishingRoleTechView.RightToggle.OnClickToggleBack = fishingRoleTechView.OnClickRightToggle;
					fishingRoleTechView.LeftToggle.OnClickToggleBack = fishingRoleTechView.OnClickLeftToggle;
					RedDotController.Instance.BindRedDot(ERedDotName.FishingRoleToggleTech, fishingRoleTechView.GetItem(12), null, 5);
					RedDotController.Instance.BindRedDot(ERedDotName.FishingRoleToggleTech, fishingRoleTechView.GetItem(11), null, 4);
					fishingRoleTechView.RoleTechNodeLayout = new GenericLayout<FishingRoleTechItem, IFishingTechNode>((UUILayoutBase)(object)fishingRoleTechView.GetVerticalLayout(3), fishingRoleTechView.InitRoleTech);
					fishingRoleTechView.ItemLayout = new GenericLayout<FishingTechLevelUpItem, IFishingTechLevelUpItem>((UUILayoutBase)(object)fishingRoleTechView.GetHorizontalLayout(6), fishingRoleTechView.InitItem);
					fishingRoleTechView.CostItem = new FishingTechCostItem();
					val2 = fishingRoleTechView.CostItem.CreateThenShowByActorAsync(((UActorComponent)fishingRoleTechView.GetItem(5)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					break;
					IL_0095:
					val.GetResult();
					fishingRoleTechView.LeftToggle = new RoleTechToggle();
					val2 = fishingRoleTechView.LeftToggle.CreateThenShowByActorAsync(((UActorComponent)fishingRoleTechView.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_0111;
				}
				val.GetResult();
				fishingRoleTechView.CostItem.RefreshCost(27, 0, setColor: false);
				fishingRoleTechView.LevelSequencePlayer = new LevelSequencePlayer(fishingRoleTechView.RootItem);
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

	private int CurrentRole;

	private IFishingTechNode? CurrentNode;

	private RoleTechToggle? RightToggle;

	private RoleTechToggle? LeftToggle;

	private GenericLayout<FishingRoleTechItem, IFishingTechNode>? RoleTechNodeLayout;

	private GenericLayout<FishingTechLevelUpItem, IFishingTechLevelUpItem>? ItemLayout;

	private UUIExtendToggle? CurrentSelectToggle;

	private UUIExtendToggle? CurrentSelectRoleToggle;

	private FishingTechCostItem? CostItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private int TargetNodeId;

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnClickLevelUpBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RightToggle?.RefreshItem(5);
		LeftToggle?.RefreshItem(4);
		int? num = ExtraParams as int?;
		if (num.HasValue)
		{
			TargetNodeId = num.Value;
			List<IFishingTechNode> list = FishingModel.Instance.RoleTechNodeMap[5];
			bool flag = false;
			foreach (IFishingTechNode item in list)
			{
				if (item.ConfigId == num)
				{
					RightToggle?.SelectToggle();
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				LeftToggle?.SelectToggle();
			}
		}
		else
		{
			LeftToggle?.SelectToggle();
		}
		EventSystem.Instance.Emit(EEventName.FishingRoleTechViewOpened);
		if (!FunctionModel.Instance.IsOpen(100781))
		{
			GetItem(13).SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.FishingRoleToggleTech, GetItem(12), 5);
		RedDotController.Instance.UnBindGivenUi(ERedDotName.FishingRoleToggleTech, GetItem(11), 4);
	}

	protected override void OnBeforeShow()
	{
		LevelSequencePlayer?.PlayLevelSequenceByName("Switch");
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.OnFishingTechNodeRefresh, OnFishingTechNodeRefresh);
		EventSystem.Instance.Add(EEventName.FishingTechViewComeBack, (Action)FishingTechViewComeBack);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnFishingTechNodeRefresh, (Delegate)new Action<int>(OnFishingTechNodeRefresh));
		EventSystem.Instance.Remove(EEventName.FishingTechViewComeBack, (Action)FishingTechViewComeBack);
	}

	private void OnFishingTechNodeRefresh(int nodeId)
	{
		CurrentSelectToggle = null;
		RefreshView(CurrentRole);
		EventSystem.Instance.Emit(EEventName.OnFishingTechNodeRedDotRefresh, nodeId);
		EventSystem.Instance.Emit(EEventName.OnFishingRoleTechRefresh, (EFishingTechNodeType)CurrentRole);
	}

	private void FishingTechViewComeBack()
	{
		if (CurrentRole != 0)
		{
			RefreshView(CurrentRole);
		}
	}

	private void RefreshView(int roleType)
	{
		CurrentRole = roleType;
		string text = "";
		text = CurrentRole switch
		{
			4 => (PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female) ? "T_NavigationRoleFemale" : "T_NavigationRoleMale", 
			5 => "T_NavigationRoleFeibi", 
			_ => "T_NavigationRoleFeibi", 
		};
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(text);
		SetTextureByPath(resourcePath, GetTexture(0));
		List<IFishingTechNode> data = (FishingModel.Instance.RoleTechNodeMap.TryGetValue(roleType, out List<IFishingTechNode> value) ? value : new List<IFishingTechNode>());
		RoleTechNodeLayout?.RefreshByData(data, () =>
		{
			GenericLayout<FishingRoleTechItem, IFishingTechNode>? roleTechNodeLayout = RoleTechNodeLayout;
			if (roleTechNodeLayout != null)
			{
				UUIInturnAnimController? uiAnimController = roleTechNodeLayout.GetUiAnimController();
				if (uiAnimController != null)
				{
					uiAnimController.Play("", -1, false);
				}
			}
			RefreshRoleTechSelect();
		});
	}

	private void RefreshRoleTechSelect()
	{
		List<FishingRoleTechItem> list = RoleTechNodeLayout?.GetLayoutItemList();
		if (list == null || list.Count == 0)
		{
			return;
		}
		FishingRoleTechItem fishingRoleTechItem = null;
		foreach (FishingRoleTechItem item in list)
		{
			item.SetSelectState(isSelect: false);
			if (fishingRoleTechItem == null && item.Node != null && (item.Node == CurrentNode || (TargetNodeId != 0 && item.Node.ConfigId == TargetNodeId)))
			{
				fishingRoleTechItem = item;
				TargetNodeId = 0;
			}
		}
		(fishingRoleTechItem ?? list[0]).SelectToggle();
	}

	private void OnClickRightToggle(UUIExtendToggle toggle)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentRole != 5)
		{
			RefreshView(5);
			UUIExtendToggle? currentSelectRoleToggle = CurrentSelectRoleToggle;
			if (currentSelectRoleToggle != null)
			{
				currentSelectRoleToggle.SetToggleState((EToggleState)0, false, false, false);
			}
			CurrentSelectRoleToggle = toggle;
		}
	}

	private void OnClickLeftToggle(UUIExtendToggle toggle)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentRole != 4)
		{
			RefreshView(4);
			UUIExtendToggle? currentSelectRoleToggle = CurrentSelectRoleToggle;
			if (currentSelectRoleToggle != null)
			{
				currentSelectRoleToggle.SetToggleState((EToggleState)0, false, false, false);
			}
			CurrentSelectRoleToggle = toggle;
		}
	}

	private void OnClickLevelUpBtn()
	{
		if (CurrentNode != null)
		{
			FishingController.Instance.RequestFishingTechLevelUp(CurrentNode.ConfigId);
		}
	}

	private FishingTechLevelUpItem InitItem()
	{
		return new FishingTechLevelUpItem();
	}

	private FishingRoleTechItem InitRoleTech()
	{
		return new FishingRoleTechItem
		{
			OnClickToggleBack = OnClickFishingRoleTechItem
		};
	}

	private void OnClickFishingRoleTechItem(IFishingTechNode node, UUIExtendToggle toggle)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? currentSelectToggle = CurrentSelectToggle;
		if (currentSelectToggle != null)
		{
			currentSelectToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentSelectToggle = toggle;
		CurrentNode = node;
		FishingTech fishingTechById = FishingConfig.Instance.GetFishingTechById(node.ConfigId);
		int techNodeCurrentLevel = FishingModel.Instance.GetTechNodeCurrentLevel(node.ConfigId);
		int effectLength = fishingTechById.EffectLength;
		if (techNodeCurrentLevel >= effectLength)
		{
			((ULGUIBehaviour)GetHorizontalLayout(6)).RootUIComp.Get().SetUIActive(false);
			GetItem(10).SetUIActive(true);
			((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(false);
			CostItem?.SetUiActive(visibility: false);
			GetItem(14).SetUIActive(false);
			return;
		}
		GetItem(14).SetUIActive(true);
		((ULGUIBehaviour)GetHorizontalLayout(6)).RootUIComp.Get().SetUIActive(true);
		GetItem(10).SetUIActive(false);
		int techEffectId = fishingTechById.Effect(techNodeCurrentLevel);
		FishingTechEffect fishingTechEffectById = FishingConfig.Instance.GetFishingTechEffectById(techEffectId);
		List<IFishingTechLevelUpItem> list = new List<IFishingTechLevelUpItem>();
		Dictionary<int, int> dictionary = fishingTechEffectById.Consume();
		bool uiActive = false;
		bool flag = true;
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(item2.Key);
			flag = flag && itemCountByConfigId >= item2.Value;
			uiActive = true;
			if (item2.Key == 27)
			{
				CostItem?.RefreshCost(item2.Key, item2.Value, setColor: false);
				continue;
			}
			FishingTechLevelUpItemData item = new FishingTechLevelUpItemData
			{
				ItemId = item2.Key,
				ItemNeedNum = item2.Value
			};
			list.Add(item);
		}
		((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(flag);
		GetItem(9).SetUIActive(!flag);
		ItemLayout?.RefreshByData(list);
		CostItem?.SetUiActive(uiActive);
	}
}
