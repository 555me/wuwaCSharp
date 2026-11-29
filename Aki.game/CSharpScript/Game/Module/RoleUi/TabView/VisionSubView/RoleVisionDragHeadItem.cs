using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.TabView.VisionSubView;

public class RoleVisionDragHeadItem(UUIItem uiItem, EPhantomItemIndex index, RoleDataBase? roleData, bool needRedDot = false, bool needShowOccupyDetail = false, ERoleViewSource source = ERoleViewSource.Normal) : RoleVisionCommonItem(uiItem, index, roleData, needRedDot, needShowOccupyDetail, source)
{
	private enum EComponent
	{
		ToggleItem,
		CircleItem,
		CircleItemTexture,
		QualitySprite,
		CostItem,
		CostNumText,
		PlusItem,
		SuitElementItem,
		RedItem,
		CircleTextureBlackBg,
		AddIconItem,
		AniLight,
		RemoveItem,
		AddIconItem2,
		LevelItem,
		LevelText,
		ItemOccupyPanel,
		ItemWarningIcon
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleVisionDragHeadItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleVisionDragHeadItem roleVisionDragHeadItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleVisionDragHeadItem.VisionFetterSuitItem = new VisionFetterSuitItem(roleVisionDragHeadItem.GetItem(7));
					roleVisionDragHeadItem.WarningItem = new CommonWarningItem();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						roleVisionDragHeadItem.VisionFetterSuitItem.Init(),
						roleVisionDragHeadItem.WarningItem.CreateByActorAsync(((UActorComponent)roleVisionDragHeadItem.GetItem(16)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val2, ref this);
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

	protected Action<int>? ClickFunction;

	private VisionFetterSuitItem? VisionFetterSuitItem;

	private CommonWarningItem? WarningItem;

	private bool RedDotBindState;

	private int RedDotType;

	private LevelSequencePlayer? LevelSequencePlayer;

	private string CurrentSequence = "";

	private PhantomDataBase? CurrentRedDotBindData;

	private RoleDataBase? CurrentRoleData;

	private bool NeedLevelShowState = true;

	protected override UUIItem? GetPlusItem()
	{
		return GetItem(6);
	}

	protected override UUITexture? GetVisionTextureComponent()
	{
		return GetTexture(2);
	}

	protected override UUISprite? GetVisionQualitySprite()
	{
		return GetSprite(3);
	}

	protected override UUIText? GetVisionCostText()
	{
		return GetText(5);
	}

	protected override UUIItem? GetVisionCostItem()
	{
		return GetItem(4);
	}

	public override UUIDraggableComponent? GetDragComponent()
	{
		return GetDraggable(1);
	}

	protected override UUIExtendToggle? GetSelectToggle()
	{
		return GetExtendToggle(0);
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIDraggableComponent)),
			(2, typeof(UUITexture)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIText)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, OnClickVision) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void SetAniLightState(bool state)
	{
		GetItem(11).SetUIActive(state);
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		GetItem(8).SetUIActive(false);
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
	}

	protected void OnSetClickCallBack(Action<int> onFunction)
	{
		ClickFunction = onFunction;
	}

	protected override void OnDragBegin()
	{
		VisionFetterSuitItem.GetRootItem().SetUIActive(false);
		GetItem(4).SetUIActive(false);
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		RefreshAddItemItem(state: true);
	}

	protected override void OnDragEnd()
	{
		CheckAnimationStateAndDataSetElementActiveState();
		RefreshAddItemItem(CurrentData == null);
	}

	protected override void OnUpdateItem(PhantomDataBase? data)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (data != null)
		{
			GetText(5).SetText(data.GetCost().ToString(), true);
			PhantomFetterGroup fetterGroupConfig = data.GetFetterGroupConfig();
			VisionFetterSuitItem.Update(fetterGroupConfig);
		}
		CheckAnimationStateAndDataSetElementActiveState();
		RefreshCircleBgSprite(data);
		RefreshCircleBlackBg(data);
		UnBindRedDot();
		BindRedDot(data);
		RefreshAddItemItem(data == null);
		RefreshLevelText(data);
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		RefreshWarning(data);
	}

	private void RefreshLevelText(PhantomDataBase? data)
	{
		if (data != null && NeedLevelShowState)
		{
			int phantomLevel = data.GetPhantomLevel();
			UUIItem? item = GetItem(14);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUIText? text = GetText(15);
			if (text != null)
			{
				text.SetText("+" + phantomLevel, true);
			}
		}
	}

	private void RefreshAddItemItem(bool state)
	{
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(state);
		}
		UUIItem? item2 = GetItem(13);
		if (item2 != null)
		{
			item2.SetUIActive(state);
		}
	}

	private void RefreshCircleBlackBg(PhantomDataBase? data)
	{
		GetItem(9).SetUIActive(data != null);
	}

	private void CheckAnimationStateAndDataSetElementActiveState()
	{
		if (!AnimationState && CurrentData != null)
		{
			GetItem(4).SetUIActive(true);
			VisionFetterSuitItem.GetRootItem().SetUIActive(true);
			if (NeedLevelShowState)
			{
				UUIItem? item = GetItem(14);
				if (item != null)
				{
					item.SetUIActive(true);
				}
			}
		}
		else
		{
			VisionFetterSuitItem.GetRootItem().SetUIActive(false);
			GetItem(4).SetUIActive(false);
			UUIItem? item2 = GetItem(14);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
	}

	protected override void OnScrollToScrollViewEvent()
	{
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		RefreshAddItemItem(state: false);
	}

	protected override void OnRemoveFromScrollViewEvent()
	{
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		RefreshAddItemItem(state: true);
	}

	protected override void OnChangeAnimationState()
	{
		CheckAnimationStateAndDataSetElementActiveState();
	}

	protected override void OnItemOverlay()
	{
		PlaySequence("HighLight");
	}

	protected override void OnItemUnOverlay()
	{
		PlaySequence("Normal");
	}

	protected override void OnPlaySequence(string sequence)
	{
		if (CurrentSequence != sequence)
		{
			CurrentSequence = sequence;
			LevelSequencePlayer.PlaySequencePurely(sequence);
		}
	}

	private void BindRedDot(PhantomDataBase? data)
	{
		if (RoleData == null)
		{
			UUIItem? item = GetItem(8);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
		else if (RoleData.IsTrialRole())
		{
			UUIItem? item2 = GetItem(8);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
		else if (!RedDotBindState && NeedRedDot && data == null)
		{
			RedDotBindState = true;
			RedDotController.Instance.BindRedDot(ERedDotName.VisionGridRedDot, GetItem(8), null, RoleData.GetRoleId());
			RedDotType = 0;
			CurrentRoleData = RoleData;
		}
		else if (!RedDotBindState && NeedRedDot && data != null)
		{
			RedDotBindState = true;
			int incrId = data.GetIncrId();
			RedDotController.Instance.BindRedDot(ERedDotName.VisionIdentifyTab, GetItem(8), null, incrId);
			RedDotType = 1;
			CurrentRedDotBindData = data;
		}
	}

	private void UnBindRedDot()
	{
		if (RedDotBindState)
		{
			RedDotBindState = false;
			if (RedDotType == 0)
			{
				RedDotController.Instance.UnBindGivenUi(ERedDotName.VisionGridRedDot, GetItem(8), CurrentRoleData.GetRoleId());
			}
			else
			{
				RedDotController.Instance.UnBindGivenUi(ERedDotName.VisionIdentifyTab, GetItem(8), CurrentRedDotBindData?.GetIncrId() ?? 0);
			}
		}
	}

	private void RefreshCircleBgSprite(PhantomDataBase? data)
	{
		if (data != null)
		{
			int quality = data.GetQuality();
			string phantomQualityBgSprite = PhantomBattleConfig.Instance.GetPhantomQualityBgSprite(quality);
			SetSpriteByPath(phantomQualityBgSprite, GetSprite(3), setSize: false);
		}
		else
		{
			string phantomQualityBgSprite2 = PhantomBattleConfig.Instance.GetPhantomQualityBgSprite(0);
			SetSpriteByPath(phantomQualityBgSprite2, GetSprite(3), setSize: false);
		}
	}

	private void RefreshWarning(PhantomDataBase? data)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		int? num = RoleData?.GetRoleId();
		if (data != null && num.HasValue && Source == ERoleViewSource.WheelTower)
		{
			int incrId = data.GetIncrId();
			EnergyInfo selectedEnergyInfo = WheelTowerModel.Instance.SelectedEnergyInfo;
			bool flag = !selectedEnergyInfo.GetPhantomCanUse(incrId, num.Value);
			if (flag)
			{
				int phantomOccupyRoleId = selectedEnergyInfo.GetPhantomOccupyRoleId(incrId, num.Value);
				Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(phantomOccupyRoleId);
				CommonWarningItem? warningItem = WarningItem;
				if (warningItem != null)
				{
					RoleInfo value = roleConfig.Value;
					warningItem.SetWarningIcon(value.Card);
				}
				WarningItem?.SetLocalTextNew("WheelTower_Occupy_Tip");
			}
			WarningItem?.SetUiActive(flag && NeedShowOccupyDetail);
			UUIItem? item = GetItem(17);
			if (item != null)
			{
				item.SetUIActive(flag && !NeedShowOccupyDetail);
			}
		}
		else
		{
			WarningItem?.SetUiActive(visibility: false);
			UUIItem? item2 = GetItem(17);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
	}

	protected override void OnResetPosition()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIDraggableComponent? dragComponent = GetDragComponent();
		if (dragComponent != null)
		{
			((ULGUIBehaviour)dragComponent).RootUIComp.Get().SetAsLastHierarchy();
		}
		if (CurrentSequence == "HighLight")
		{
			PlaySequence("Normal");
			LevelSequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
		}
		else
		{
			CurrentSequence = "Normal";
		}
		AnimationState = false;
		CheckAnimationStateAndDataSetElementActiveState();
	}

	protected override void OnBeforeClearComponent()
	{
		UnBindRedDot();
	}

	private bool CanExecuteChange()
	{
		return false;
	}

	public void SetLevelItemShowState(bool state)
	{
		NeedLevelShowState = state;
	}
}
