using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.GameMainView.TrapDefense;
using CSharpScript.Game.Module.TowerDefenseEvent;
using CSharpScript.Game.Module.TowerDefenseEvent.Model;
using CSharpScript.Game.Module.TrapDefense;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TrapDefenseBuildTipsPanel : BattleChildViewPanel
{
	private static class EComponentDefine
	{
		public const int SettingItem = 0;

		public const int RotateItem = 1;

		public const int RecycleItem = 2;

		public const int DisableItem = 3;

		public const int PolluteItem = 4;

		public const int CostNum = 5;

		public const int CostIcon = 6;

		public const int EnoughItem = 7;

		public const int NotEnoughItem = 8;

		public const int CannotPlaceItem = 9;

		public const int CannotPlaceText = 10;
	}

	private static class ECannotMode
	{
		public const int None = 0;

		public const int IsInDisable = 1;

		public const int GroundLimit = 2;

		public const int WallLimit = 3;

		public const int RoofLimit = 4;

		public const int NumLimit = 5;

		public const int GoldLimit = 6;

		public const int IsNotInSelectBuild = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseBuildTipsPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseBuildTipsPanel trapDefenseBuildTipsPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (Info.Instance.IsInTouch())
					{
						goto IL_0098;
					}
					UUIItem item = trapDefenseBuildTipsPanel.GetItem(2);
					trapDefenseBuildTipsPanel.RecyclePriceItem = new TrapDefenseRecyclePriceItem();
					UniTask val = trapDefenseBuildTipsPanel.RecyclePriceItem.CreateThenShowByResourceIdAsync("UiItem_CoinItem", item);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__26>(ref val2, ref this);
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
				goto IL_0098;
				IL_0098:
				trapDefenseBuildTipsPanel.CostNumText = trapDefenseBuildTipsPanel.GetText(5);
				trapDefenseBuildTipsPanel.EnoughItem = trapDefenseBuildTipsPanel.GetItem(7);
				trapDefenseBuildTipsPanel.NotEnoughItem = trapDefenseBuildTipsPanel.GetItem(8);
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

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<ETowerDefenseEventTrapPlacementType, string> cannotPlaceTextMap = new Dictionary<ETowerDefenseEventTrapPlacementType, string>
	{
		[ETowerDefenseEventTrapPlacementType.Ground] = "TowerDefense_Battle_Groundonly",
		[ETowerDefenseEventTrapPlacementType.Wall] = "TowerDefense_Battle_Wallonly",
		[ETowerDefenseEventTrapPlacementType.Roof] = "TowerDefense_Battle_Toponly"
	};

	protected bool IsInSelectBuild;

	protected bool NeedShowBtnSequence;

	private ETrapDefenseBuildTipsType Type;

	private bool IsBindAction;

	private UUIItem? CannotPlaceItem;

	private UUIText? CannotPlaceText;

	private int CannotMode;

	private TrapDefenseRecyclePriceItem? RecyclePriceItem;

	protected UiSequencePlayer Sequence;

	protected UUIText CostNumText;

	protected UUIItem EnoughItem;

	protected UUIItem NotEnoughItem;

	private bool IsInBuild
	{
		get
		{
			if ((Type & ETrapDefenseBuildTipsType.Build) > ETrapDefenseBuildTipsType.None)
			{
				return IsInSelectBuild;
			}
			return false;
		}
	}

	private bool IsInRecycle => (Type & ETrapDefenseBuildTipsType.Recycle) > ETrapDefenseBuildTipsType.None;

	private bool IsInPollute
	{
		get
		{
			if ((Type & ETrapDefenseBuildTipsType.Pollute) > ETrapDefenseBuildTipsType.None)
			{
				return IsInSelectBuild;
			}
			return false;
		}
	}

	private bool IsInRotate
	{
		get
		{
			if ((Type & ETrapDefenseBuildTipsType.Rotate) > ETrapDefenseBuildTipsType.None)
			{
				return IsInBuild;
			}
			return false;
		}
	}

	private bool IsInDisable
	{
		get
		{
			if ((Type & ETrapDefenseBuildTipsType.Disable) > ETrapDefenseBuildTipsType.None)
			{
				return IsInSelectBuild;
			}
			return false;
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUITexture)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIText))
		};
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__26))]
	public override UniTask InitializeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void InitializeTemp()
	{
		Sequence = new UiSequencePlayer(GetRootItem());
		Sequence.BindOnEndSequenceEvent(OnEndSequenceEvent);
		Type = TowerDefenseEventController.Instance.BuildTipsType;
		CannotPlaceItem = GetItem(9);
		CannotPlaceText = GetText(10);
		RefreshState();
		RefreshCannotPlaceText();
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void OnEndSequenceEvent(string sequenceName)
	{
		switch (sequenceName)
		{
		case "CloseTip":
		{
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			break;
		}
		case "CloseDisable":
		{
			UUIItem? item2 = GetItem(3);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			break;
		}
		case "CloseWarn":
		{
			UUIItem? cannotPlaceItem = CannotPlaceItem;
			if (cannotPlaceItem != null)
			{
				cannotPlaceItem.SetUIActive(false);
			}
			break;
		}
		}
	}

	protected override void OnShowBattleChildViewPanel(bool isFirst)
	{
		BindAction();
	}

	protected override void OnHideBattleChildViewPanel()
	{
		UnbindAction();
	}

	public override void OnTickBattleChildViewPanel(float delta)
	{
		if (UpdateCannotMode())
		{
			RefreshCannotPlaceText();
		}
		UpdatePolluteCostNum();
	}

	protected override void OnBeforeDestroy()
	{
		Sequence.Clear();
	}

	private void BindAction()
	{
		if (!IsBindAction)
		{
			InputDistributeController.Instance.BindAction("塔防旋转", OnRotateMachineCallback);
			InputDistributeController.Instance.BindAction("塔防回收机关", OnRecycleMachineCallback);
			IsBindAction = true;
		}
	}

	private void UnbindAction()
	{
		if (IsBindAction)
		{
			InputDistributeController.Instance.UnBindAction("塔防旋转", OnRotateMachineCallback);
			InputDistributeController.Instance.UnBindAction("塔防回收机关", OnRecycleMachineCallback);
			IsBindAction = false;
		}
	}

	private void RefreshState()
	{
		RefreshDisableItemActive();
		RefreshPolluteItemActive();
		if (Info.Instance.IsInTouch())
		{
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(2);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			UUIItem? item3 = GetItem(0);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			NeedShowBtnSequence = false;
			return;
		}
		bool flag = CheckSettingItemActive();
		UUIItem? item4 = GetItem(1);
		if (item4 != null)
		{
			item4.SetUIActive(IsInRotate);
		}
		UUIItem? item5 = GetItem(2);
		if (item5 != null)
		{
			item5.SetUIActive(IsInRecycle);
		}
		UUIItem? item6 = GetItem(0);
		if (item6 != null)
		{
			item6.SetUIActive(flag);
		}
		bool flag2 = (IsInRotate || IsInRecycle) | flag;
		if (flag2 != NeedShowBtnSequence)
		{
			NeedShowBtnSequence = flag2;
			PlayBtnSequence(flag2);
		}
	}

	private void RefreshTipsItem(ETrapDefenseBuildTipsType type)
	{
		if (Type != type)
		{
			Type = type;
			RefreshState();
		}
	}

	private bool CheckSettingItemActive()
	{
		if (Info.Instance.IsInTouch())
		{
			return false;
		}
		if (!IsInBuild)
		{
			return false;
		}
		if (IsInPollute)
		{
			return TrapDefenseModel.Instance.BattleData.IsPurificationItemEnough;
		}
		return true;
	}

	private void PlayBtnSequence(bool isActive)
	{
		if (isActive)
		{
			Sequence.StopSequenceByKey("CloseBtn", needEvent: false, toLastFrame: true);
			Sequence.PlaySequencePurely("StartBtn");
		}
		else
		{
			Sequence.StopSequenceByKey("StartBtn", needEvent: false, toLastFrame: true);
			Sequence.PlaySequencePurely("CloseBtn");
		}
	}

	private void RefreshPolluteItemActive()
	{
		UUIItem item = GetItem(4);
		UUITexture texture = GetTexture(6);
		if (IsInPollute)
		{
			UpdatePolluteCostNum();
			TrapDefenseBattleItemData itemData = TrapDefenseModel.Instance.BattleInventoryData.GetItemData(1);
			if (itemData != null && !string.IsNullOrEmpty(itemData.Icon))
			{
				SetTextureByPath(itemData.Icon, texture);
			}
			Sequence.StopSequenceByKey("CloseTip", needEvent: false, toLastFrame: true);
			Sequence.PlayOrReplaySequenceByName("StartTip");
			if (item != null)
			{
				item.SetUIActive(true);
			}
		}
		else
		{
			Sequence.StopSequenceByKey("StartTip", needEvent: false, toLastFrame: true);
			Sequence.PlayOrReplaySequenceByName("CloseTip");
		}
	}

	private void UpdatePolluteCostNum()
	{
		if (IsInPollute)
		{
			TrapDefenseBattleData battleData = TrapDefenseModel.Instance.BattleData;
			bool isPurificationItemEnough = battleData.IsPurificationItemEnough;
			int currentPurificationItemCount = battleData.GetCurrentPurificationItemCount();
			int purificationItemConsume = battleData.GetPurificationItemConsume();
			EnoughItem.SetUIActive(isPurificationItemEnough);
			NotEnoughItem.SetUIActive(!isPurificationItemEnough);
			if (isPurificationItemEnough)
			{
				LguiUtil.Instance.SetLocalTextNew(CostNumText, "TowerDefense_Main_BdCostGreen_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { currentPurificationItemCount, purificationItemConsume }));
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(CostNumText, "TowerDefense_Main_BdCostRed_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { currentPurificationItemCount, purificationItemConsume }));
			}
		}
	}

	private void RefreshDisableItemActive()
	{
		UUIItem item = GetItem(3);
		if (IsInDisable)
		{
			if (item != null)
			{
				item.SetUIActive(true);
			}
			Sequence.StopSequenceByKey("CloseDisable", needEvent: false, toLastFrame: true);
			Sequence.PlaySequencePurely("StartDisable");
		}
		else
		{
			Sequence.StopSequenceByKey("StartDisable", needEvent: false, toLastFrame: true);
			Sequence.PlaySequencePurely("CloseDisable");
		}
	}

	private void RefreshCannotPlaceText()
	{
		if (CannotMode == 1 || CannotMode == 0 || CannotMode == 7)
		{
			Sequence.StopSequenceByKey("StartWarn", needEvent: false, toLastFrame: true);
			Sequence.PlaySequencePurely("CloseWarn");
			return;
		}
		if (CannotMode == 2 || CannotMode == 3 || CannotMode == 4)
		{
			TowerDefenseEventRaycastResult raycastResult = TowerDefenseEventController.Instance.RaycastResult;
			LguiUtil.Instance.SetLocalTextNew(CannotPlaceText, cannotPlaceTextMap[raycastResult.PlacementType]);
		}
		else if (CannotMode == 5)
		{
			LguiUtil.Instance.SetLocalTextNew(CannotPlaceText, "TowerDefense_Battle_Numlimit");
		}
		else if (CannotMode == 6)
		{
			LguiUtil.Instance.SetLocalTextNew(CannotPlaceText, "TowerDefense_Battle_Coinlimit");
		}
		UUIItem? cannotPlaceItem = CannotPlaceItem;
		if (cannotPlaceItem != null)
		{
			cannotPlaceItem.SetUIActive(true);
		}
		Sequence.StopSequenceByKey("CloseWarn", needEvent: false, toLastFrame: true);
		Sequence.PlaySequencePurely("StartWarn");
	}

	private bool UpdateCannotMode()
	{
		int num = 0;
		if (IsInDisable)
		{
			TowerDefenseEventRaycastResult raycastResult = TowerDefenseEventController.Instance.RaycastResult;
			if (!raycastResult.IsInvalidPlacement)
			{
				num = ((!TowerDefenseEventModel.Instance.HasPlaceToBuildTrap()) ? 5 : (TowerDefenseEventController.Instance.IsEnoughGoldToBuildTrap() ? 1 : 6));
			}
			else if (raycastResult.PlacementType == ETowerDefenseEventTrapPlacementType.Ground)
			{
				num = 2;
			}
			else if (raycastResult.PlacementType == ETowerDefenseEventTrapPlacementType.Wall)
			{
				num = 3;
			}
			else if (raycastResult.PlacementType == ETowerDefenseEventTrapPlacementType.Roof)
			{
				num = 4;
			}
		}
		else if (!IsInSelectBuild)
		{
			num = 7;
		}
		if (num == CannotMode)
		{
			return false;
		}
		CannotMode = num;
		return true;
	}

	private void OnRotateMachineCallback(string name, InputDistributeDefine.EActionType actionType, InputIdentification identification)
	{
		if (IsInRotate && actionType == InputDistributeDefine.EActionType.Press)
		{
			TowerDefenseEventController.Instance.ExecuteRotateTrap();
		}
	}

	private void OnRecycleMachineCallback(string name, InputDistributeDefine.EActionType actionType, InputIdentification identification)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (IsInRecycle && actionType == InputDistributeDefine.EActionType.Press)
		{
			TowerDefenseEventController.Instance.ExecuteUnOccupyTrap();
		}
	}

	public void SetRecyclePrice(int recyclePrice)
	{
		if (RecyclePriceItem != null)
		{
			RecyclePriceItem.UpdatePrice(recyclePrice);
		}
	}

	public void SetTipsType(ETrapDefenseBuildTipsType type)
	{
		RefreshTipsItem(type);
	}

	public void ResetCannotMode()
	{
		CannotMode = 0;
	}

	public void SetIsInSelectBuild(bool isInSelectBuild)
	{
		IsInSelectBuild = isInSelectBuild;
		RefreshState();
	}
}
