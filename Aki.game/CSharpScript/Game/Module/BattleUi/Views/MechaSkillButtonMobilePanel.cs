using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MechaSkillButtonMobilePanel : UiPanelBase
{
	private enum EPadChildType
	{
		SkillItem1,
		SkillItem2,
		SkillItem3,
		SkillItem4,
		SkillItem5,
		SkillItem6,
		SkillItem7,
		SkillItem8,
		SkillItem9,
		SkillItem10,
		SkillItem11,
		SkillItem12
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewAllBattleSkillItems_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSkillButtonMobilePanel _003C_003E4__this;

		private Awaiter<BattleSkillItem[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSkillButtonMobilePanel CS_0024_003C_003E8__locals3 = _003C_003E4__this;
			try
			{
				Awaiter<BattleSkillItem[]> val;
				if (num != 0)
				{
					for (int i = 0; i < SkillItemChildTypeList.Length; i++)
					{
						CS_0024_003C_003E8__locals3.BattleSkillItemList.Add(null);
					}
					val = UniTask.WhenAll<BattleSkillItem>(EnumerableAsyncExtensions.Select<EPadChildType, BattleSkillItem>((IEnumerable<EPadChildType>)SkillItemChildTypeList, (Func<EPadChildType, int, UniTask<BattleSkillItem>>)((EPadChildType childType, int index) =>
					{
						//IL_000e: Unknown result type (might be due to invalid IL or missing references)
						return CS_0024_003C_003E8__locals3.NewBattleSkillItem(((UActorComponent)CS_0024_003C_003E8__locals3.GetItem((int)childType)).GetOwner(), index);
					}))).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleSkillItem[]>, _003CNewAllBattleSkillItems_003Ed__26>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewAllBehaviorButton_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSkillButtonMobilePanel _003C_003E4__this;

		private Awaiter<(BehaviorButton, BehaviorButton)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSkillButtonMobilePanel mechaSkillButtonMobilePanel = _003C_003E4__this;
			try
			{
				Awaiter<(BehaviorButton, BehaviorButton)> val;
				if (num != 0)
				{
					val = UniTask.WhenAll<BehaviorButton, BehaviorButton>(mechaSkillButtonMobilePanel.NewBehaviorButton(((UActorComponent)mechaSkillButtonMobilePanel.GetItem(6)).GetOwner(), EBehaviorType.LockTarget), mechaSkillButtonMobilePanel.NewBehaviorButton(((UActorComponent)mechaSkillButtonMobilePanel.GetItem(8)).GetOwner(), EBehaviorType.MechaStunt, new MechaStuntButtonExtension())).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(BehaviorButton, BehaviorButton)>, _003CNewAllBehaviorButton_003Ed__36>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewBattleSkillItem_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<BattleSkillItem> _003C_003Et__builder;

		public int inputIndex;

		public AActor rootActor;

		public MechaSkillButtonMobilePanel _003C_003E4__this;

		private BattleSkillItem _003CbattleSkillItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSkillButtonMobilePanel mechaSkillButtonMobilePanel = _003C_003E4__this;
			BattleSkillItem result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (inputIndex == 3)
					{
						_003CbattleSkillItem_003E5__2 = new BattleSkillExploreItem();
					}
					else
					{
						_003CbattleSkillItem_003E5__2 = new BattleSkillItem();
					}
					UniTask val = _003CbattleSkillItem_003E5__2.NewByRootActorAsync(rootActor, inputIndex);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewBattleSkillItem_003Ed__27>(ref val2, ref this);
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
				mechaSkillButtonMobilePanel.BattleSkillItemList[inputIndex] = _003CbattleSkillItem_003E5__2;
				result = _003CbattleSkillItem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbattleSkillItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbattleSkillItem_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewBehaviorButton_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<BehaviorButton> _003C_003Et__builder;

		public AActor rootActor;

		public EBehaviorType inputActionType;

		public MechaSkillButtonMobilePanel _003C_003E4__this;

		public IBehaviorButtonExtension extension;

		private BehaviorButton _003CbehaviorButton_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSkillButtonMobilePanel mechaSkillButtonMobilePanel = _003C_003E4__this;
			BehaviorButton result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CbehaviorButton_003E5__2 = new BehaviorButton();
					UniTask val = _003CbehaviorButton_003E5__2.NewByRootActorAsync(rootActor, inputActionType);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewBehaviorButton_003Ed__37>(ref val2, ref this);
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
				if (mechaSkillButtonMobilePanel.IsDestroyOrDestroying)
				{
					_003CbehaviorButton_003E5__2.Destroy();
					result = _003CbehaviorButton_003E5__2;
				}
				else
				{
					_003CbehaviorButton_003E5__2.RegisterExtension(extension);
					mechaSkillButtonMobilePanel.BehaviorButtonMap[inputActionType] = _003CbehaviorButton_003E5__2;
					result = _003CbehaviorButton_003E5__2;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbehaviorButton_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbehaviorButton_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSkillButtonMobilePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSkillButtonMobilePanel mechaSkillButtonMobilePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						mechaSkillButtonMobilePanel.NewAllBattleSkillItems(),
						mechaSkillButtonMobilePanel.NewAllBehaviorButton()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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
				mechaSkillButtonMobilePanel.GetExecutionItem().SetUIActive(false);
				mechaSkillButtonMobilePanel.BaseVisible = BattleUiModel.Instance.ChildViewData.GetChildVisible(EBattleUiChild.MechaMobileSkillButton);
				BattleUiModel.Instance.ChildViewData.AddCallback(EBattleUiChild.MechaMobileSkillButton, mechaSkillButtonMobilePanel.OnSkillButtonVisibleChanged);
				mechaSkillButtonMobilePanel.RefreshBreakWeaknessOnStart();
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

	private const int MOBILE_INDEX_EXPLORE_ITEM = 3;

	[StaticVariableRuleIgnore]
	private static readonly ESkillButtonType[] SkillButtonTypeList = new ESkillButtonType[9]
	{
		ESkillButtonType.攻击,
		ESkillButtonType.技能1,
		ESkillButtonType.幻象2,
		ESkillButtonType.幻象1,
		ESkillButtonType.闪避,
		ESkillButtonType.跳跃,
		ESkillButtonType.大招,
		ESkillButtonType.副闪避,
		ESkillButtonType.副开火
	};

	[StaticVariableRuleIgnore]
	private static readonly EPadChildType[] SkillItemChildTypeList = new EPadChildType[9]
	{
		EPadChildType.SkillItem1,
		EPadChildType.SkillItem2,
		EPadChildType.SkillItem3,
		EPadChildType.SkillItem4,
		EPadChildType.SkillItem5,
		EPadChildType.SkillItem6,
		EPadChildType.SkillItem8,
		EPadChildType.SkillItem10,
		EPadChildType.SkillItem11
	};

	[StaticVariableRuleIgnore]
	private static readonly Stat RefreshAllBattleSkillItemObject = Stat.Create("[SkillButton]MechaRefreshAllBattleSkillItem", "", "");

	private readonly List<BattleSkillItem> BattleSkillItemList = new List<BattleSkillItem>();

	private readonly Dictionary<EBehaviorType, BehaviorButton> BehaviorButtonMap = new Dictionary<EBehaviorType, BehaviorButton>();

	private BreakWeaknessPanel? BreakWeaknessPanel;

	private int LastBreakWeaknessEntityId;

	private bool BaseVisible;

	private int InnerVisibleState = 1;

	private bool DataDirty;

	private bool HasRefreshedButtons;

	private const string MECHA_TOUCH_UI_EDIT_RES_ID = "UiItem_MechaMobileKeyEdit";

	protected override void OnRegisterComponent()
	{
		int num = 12;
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
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	private UUIItem? GetExecutionItem()
	{
		return GetItem(11);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		BattleSkillItemList.Clear();
		foreach (BehaviorButton value in BehaviorButtonMap.Values)
		{
			value.Destroy();
		}
		BehaviorButtonMap.Clear();
		BreakWeaknessPanel?.Destroy();
		BreakWeaknessPanel = null;
		LastBreakWeaknessEntityId = 0;
		DataDirty = false;
		HasRefreshedButtons = false;
		BattleUiModel.Instance.ChildViewData.RemoveCallback(EBattleUiChild.MechaMobileSkillButton, OnSkillButtonVisibleChanged);
	}

	protected override void OnAfterShow()
	{
		AddEvents();
		RefreshBreakWeaknessOnShow();
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.RefreshEnable(bForce: true);
		}
		foreach (BehaviorButton value in BehaviorButtonMap.Values)
		{
			value.UpdateAlpha();
		}
		if (HasRefreshedButtons)
		{
			DataDirty = true;
			return;
		}
		HasRefreshedButtons = true;
		DataDirty = false;
		RefreshAllBattleSkillItems();
		RefreshAllBehaviorButton();
	}

	protected override void OnBeforeShow()
	{
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.RefreshSkillCoolDownOnShow();
		}
		ApplyTouchUiEditData();
	}

	protected override void OnBeforeHide()
	{
		RemoveEvents();
		CancelBehaviorButtonInteractions();
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			if (battleSkillItem.IsShowOrShowing)
			{
				battleSkillItem.TryReleaseButton();
			}
		}
	}

	public void Tick(float delta)
	{
		if (!IsShowOrShowing)
		{
			return;
		}
		if (DataDirty)
		{
			DataDirty = false;
			RefreshAllBattleSkillItems();
			RefreshAllBehaviorButton();
		}
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.Tick(delta);
		}
		BreakWeaknessPanel?.Tick(delta);
	}

	private void ApplyTouchUiEditData()
	{
		TouchUiEditApplyHelper.CacheTouchUiEditInitData(ECommonTouchUiEditGroup.Mecha, this, "UiItem_MechaMobileKeyEdit");
		TouchUiEditApplyHelper.ApplyCommonTouchUiEditData(ECommonTouchUiEditGroup.Mecha, this, "UiItem_MechaMobileKeyEdit");
	}

	private void OnTouchUiEditSave(ECommonTouchUiEditGroup group)
	{
		if (group == ECommonTouchUiEditGroup.Mecha)
		{
			ApplyTouchUiEditData();
		}
	}

	private void RefreshAllBattleSkillItems()
	{
		SkillButtonUiModel instance = SkillButtonUiModel.Instance;
		for (int i = 0; i < BattleSkillItemList.Count; i++)
		{
			BattleSkillItem battleSkillItem = BattleSkillItemList[i];
			if (battleSkillItem != null)
			{
				ESkillButtonType buttonType = SkillButtonTypeList[i];
				SkillButtonData skillButtonDataByButton = instance.GetSkillButtonDataByButton(buttonType);
				if (skillButtonDataByButton == null || skillButtonDataByButton.GetSkillId() == 0)
				{
					battleSkillItem.Deactivate();
				}
				else
				{
					battleSkillItem.Refresh(skillButtonDataByButton);
				}
			}
		}
	}

	private void DeactivateAllBattleSkillItems()
	{
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem?.Deactivate();
		}
	}

	[AsyncStateMachine(typeof(_003CNewAllBattleSkillItems_003Ed__26))]
	private UniTask NewAllBattleSkillItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewAllBattleSkillItems_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewAllBattleSkillItems_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewBattleSkillItem_003Ed__27))]
	private UniTask<BattleSkillItem> NewBattleSkillItem(AActor rootActor, int inputIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CNewBattleSkillItem_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<BattleSkillItem>.Create();
		obj._003C_003E4__this = this;
		obj.rootActor = rootActor;
		obj.inputIndex = inputIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewBattleSkillItem_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private BattleSkillItem? GetBattleSkillItem(int inputIndex)
	{
		if (inputIndex < 0 || inputIndex >= BattleSkillItemList.Count)
		{
			return null;
		}
		return BattleSkillItemList[inputIndex];
	}

	private BattleSkillItem? GetBattleSkillItemByButtonType(ESkillButtonType buttonType)
	{
		return GetBattleSkillItem(Array.IndexOf(SkillButtonTypeList, buttonType));
	}

	private void ForEachBattleSkillItemByButtonType(ESkillButtonType buttonType, Action<BattleSkillItem> action)
	{
		for (int i = 0; i < BattleSkillItemList.Count; i++)
		{
			if (SkillButtonTypeList[i] == buttonType)
			{
				BattleSkillItem battleSkillItem = BattleSkillItemList[i];
				if (battleSkillItem != null)
				{
					action(battleSkillItem);
				}
			}
		}
	}

	private void OnEnterOrExitExecutionRange(bool isEnter, int entityId, ECustomOptionType? optionType)
	{
		if (!isEnter)
		{
			BreakWeaknessPanel?.HideByEntity(entityId);
			if (LastBreakWeaknessEntityId == entityId)
			{
				LastBreakWeaknessEntityId = 0;
			}
		}
		else if (optionType == ECustomOptionType.BreakWeakness)
		{
			ShowBreakWeakness(entityId);
		}
	}

	private void ShowBreakWeakness(int entityId)
	{
		if (BreakWeaknessPanel == null)
		{
			BreakWeaknessPanel = new BreakWeaknessPanel();
			BreakWeaknessPanel.Init(RootItem, GetExecutionItem());
		}
		LastBreakWeaknessEntityId = entityId;
		BreakWeaknessPanel.ShowByEntity(entityId, ECustomOptionType.BreakWeakness);
	}

	private void RefreshBreakWeaknessOnStart()
	{
		WorldEntity? worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		int valueOrDefault = ((worldEntity == null) ? ((int?)null) : ((Entity)worldEntity).GetComponent<RoleBreakWeaknessComponent>()?.GetBreakWeaknessTargetEntityId()).GetValueOrDefault();
		if (valueOrDefault != 0)
		{
			ShowBreakWeakness(valueOrDefault);
		}
	}

	private void RefreshBreakWeaknessOnShow()
	{
		WorldEntity? worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		int valueOrDefault = ((worldEntity == null) ? ((int?)null) : ((Entity)worldEntity).GetComponent<RoleBreakWeaknessComponent>()?.GetBreakWeaknessTargetEntityId()).GetValueOrDefault();
		if (valueOrDefault == 0)
		{
			if (LastBreakWeaknessEntityId != 0)
			{
				BreakWeaknessPanel?.HideByEntity(LastBreakWeaknessEntityId);
				LastBreakWeaknessEntityId = 0;
			}
		}
		else
		{
			ShowBreakWeakness(valueOrDefault);
			BreakWeaknessPanel?.ChangeRole();
		}
	}

	private void OnChangeRoleCompleted(int newRoleId, int oldRoleId)
	{
		BreakWeaknessPanel?.ChangeRole();
	}

	[AsyncStateMachine(typeof(_003CNewAllBehaviorButton_003Ed__36))]
	private UniTask NewAllBehaviorButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewAllBehaviorButton_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewAllBehaviorButton_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewBehaviorButton_003Ed__37))]
	private UniTask<BehaviorButton> NewBehaviorButton(AActor rootActor, EBehaviorType inputActionType, IBehaviorButtonExtension? extension = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CNewBehaviorButton_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<BehaviorButton>.Create();
		obj._003C_003E4__this = this;
		obj.rootActor = rootActor;
		obj.inputActionType = inputActionType;
		obj.extension = extension;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewBehaviorButton_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshAllBehaviorButton()
	{
		SkillButtonUiModel instance = SkillButtonUiModel.Instance;
		foreach (BehaviorButton value in BehaviorButtonMap.Values)
		{
			BehaviorButtonData behaviorButtonDataByButton = instance.GetBehaviorButtonDataByButton(value.BehaviorType);
			value.Refresh(behaviorButtonDataByButton);
		}
	}

	private void CancelBehaviorButtonInteractions()
	{
		foreach (BehaviorButton value in BehaviorButtonMap.Values)
		{
			value.CancelInteraction();
		}
	}

	private BehaviorButton? GetBehaviorButton(EBehaviorType inputActionType)
	{
		return BehaviorButtonMap.GetValueOrDefault(inputActionType);
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add<bool>(EEventName.OnUiScreenRootVisibleChange, OnSetUiVisible);
		EventSystem.Instance.Add<ESkillButtonRefreshReason>(EEventName.OnSkillButtonDataRefresh, OnSkillButtonDataRefresh);
		EventSystem.Instance.Add(EEventName.OnSkillButtonDataClear, (Action)OnSkillButtonDataClear);
		EventSystem.Instance.Add(EEventName.OnSkillButtonIndexRefresh, (Action)OnSkillButtonIndexRefresh);
		EventSystem.Instance.Add<ESkillButtonType, int>(EEventName.OnSkillButtonEnableRefresh, OnSkillButtonEnableRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonVisibleRefresh, OnSkillButtonVisibleRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonDynamicEffectRefresh, OnSkillButtonDynamicEffectRefresh);
		EventSystem.Instance.Add<ESkillButtonType, int, int>(EEventName.OnSkillButtonCustomRefresh, OnSkillButtonCustomRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonSkillIdRefresh, OnSkillButtonSkillIdRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonAttributeRefresh, OnSkillButtonAttributeRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonIconPathRefresh, OnSkillButtonIconPathRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonCdRefresh, OnSkillButtonCdRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonLongPressRefresh, OnSkillButtonLongPressRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonExtraEffectRefresh, OnSkillButtonExtraEffectRefresh);
		EventSystem.Instance.Add<EBehaviorType>(EEventName.OnBehaviorButtonEnableRefresh, OnBehaviorButtonEnableRefresh);
		EventSystem.Instance.Add<EBehaviorType>(EEventName.OnBehaviorButtonVisibleRefresh, OnBehaviorButtonVisibleRefresh);
		EventSystem.Instance.Add<EBehaviorType>(EEventName.OnBehaviorButtonSkillIdRefresh, OnBehaviorButtonSkillIdRefresh);
		EventSystem.Instance.Add<EBehaviorType>(EEventName.OnBehaviorButtonIconPathRefresh, OnBehaviorButtonIconPathRefresh);
		EventSystem.Instance.Add<EBehaviorType>(EEventName.OnBehaviorButtonDynamicEffectRefresh, OnBehaviorButtonDynamicEffectRefresh);
		EventSystem.Instance.Add<int>(EEventName.PauseGame, OnPauseGame);
		EventSystem.Instance.Add(EEventName.TriggerUiTimeDilation, (Action)OnChangedTimeScale);
		EventSystem.Instance.Add<bool>(EEventName.CharSkillCdPauseStateChanged, OnCharSkillCdPauseStateChanged);
		EventSystem.Instance.Add<ECommonTouchUiEditGroup>(EEventName.OnTouchUiEditSave, OnTouchUiEditSave);
		EventSystem.Instance.Add<bool, int, ECustomOptionType?>(EEventName.OnEnterOrExitExecutionRange, OnEnterOrExitExecutionRange);
		EventSystem.Instance.Add<int, int>(EEventName.BattleUiCurRoleDataChanged, OnChangeRoleCompleted);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnUiScreenRootVisibleChange, (Delegate)new Action<bool>(OnSetUiVisible));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonDataRefresh, (Delegate)new Action<ESkillButtonRefreshReason>(OnSkillButtonDataRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonDataClear, (Action)OnSkillButtonDataClear);
		EventSystem.Instance.Remove(EEventName.OnSkillButtonIndexRefresh, (Action)OnSkillButtonIndexRefresh);
		EventSystem.Instance.Remove(EEventName.OnSkillButtonEnableRefresh, (Delegate)new Action<ESkillButtonType, int>(OnSkillButtonEnableRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonVisibleRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonVisibleRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonDynamicEffectRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonDynamicEffectRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonCustomRefresh, (Delegate)new Action<ESkillButtonType, int, int>(OnSkillButtonCustomRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonSkillIdRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonSkillIdRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonAttributeRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonAttributeRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonIconPathRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonIconPathRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonCdRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonCdRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonLongPressRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonLongPressRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonExtraEffectRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonExtraEffectRefresh));
		EventSystem.Instance.Remove(EEventName.OnBehaviorButtonEnableRefresh, (Delegate)new Action<EBehaviorType>(OnBehaviorButtonEnableRefresh));
		EventSystem.Instance.Remove(EEventName.OnBehaviorButtonVisibleRefresh, (Delegate)new Action<EBehaviorType>(OnBehaviorButtonVisibleRefresh));
		EventSystem.Instance.Remove(EEventName.OnBehaviorButtonSkillIdRefresh, (Delegate)new Action<EBehaviorType>(OnBehaviorButtonSkillIdRefresh));
		EventSystem.Instance.Remove(EEventName.OnBehaviorButtonIconPathRefresh, (Delegate)new Action<EBehaviorType>(OnBehaviorButtonIconPathRefresh));
		EventSystem.Instance.Remove(EEventName.OnBehaviorButtonDynamicEffectRefresh, (Delegate)new Action<EBehaviorType>(OnBehaviorButtonDynamicEffectRefresh));
		EventSystem.Instance.Remove(EEventName.PauseGame, (Delegate)new Action<int>(OnPauseGame));
		EventSystem.Instance.Remove(EEventName.TriggerUiTimeDilation, (Action)OnChangedTimeScale);
		EventSystem.Instance.Remove(EEventName.CharSkillCdPauseStateChanged, (Delegate)new Action<bool>(OnCharSkillCdPauseStateChanged));
		EventSystem.Instance.Remove(EEventName.OnTouchUiEditSave, (Delegate)new Action<ECommonTouchUiEditGroup>(OnTouchUiEditSave));
		EventSystem.Instance.Remove(EEventName.OnEnterOrExitExecutionRange, (Delegate)new Action<bool, int, ECustomOptionType?>(OnEnterOrExitExecutionRange));
		EventSystem.Instance.Remove(EEventName.BattleUiCurRoleDataChanged, (Delegate)new Action<int, int>(OnChangeRoleCompleted));
	}

	private void OnSetUiVisible(bool bVisible)
	{
		if (!bVisible)
		{
			CancelBehaviorButtonInteractions();
			return;
		}
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem?.RefreshEnable(bForce: true);
		}
	}

	private void OnSkillButtonDataRefresh(ESkillButtonRefreshReason refreshReason)
	{
		if (refreshReason != ESkillButtonRefreshReason.GamepadRefreshAimState && refreshReason != ESkillButtonRefreshReason.GamepadRefreshKeyAction)
		{
			DataDirty = true;
		}
	}

	private void OnSkillButtonDataClear()
	{
		DeactivateAllBattleSkillItems();
		foreach (BehaviorButton value in BehaviorButtonMap.Values)
		{
			value.Refresh(null);
		}
	}

	private void OnSkillButtonIndexRefresh()
	{
		DataDirty = true;
	}

	private void OnSkillButtonEnableRefresh(ESkillButtonType buttonType, int extendCoolDown)
	{
		ForEachBattleSkillItemByButtonType(buttonType, (BattleSkillItem item) =>
		{
			if (item.GetSkillButtonData() != null)
			{
				item.RefreshEnable();
			}
		});
	}

	private void OnSkillButtonVisibleRefresh(ESkillButtonType buttonType)
	{
		ForEachBattleSkillItemByButtonType(buttonType, (BattleSkillItem item) =>
		{
			if (item.GetSkillButtonData() != null)
			{
				item.RefreshVisible();
				item.RefreshKey();
			}
		});
	}

	private void OnSkillButtonDynamicEffectRefresh(ESkillButtonType buttonType)
	{
		ForEachBattleSkillItemByButtonType(buttonType, (BattleSkillItem item) =>
		{
			if (item.GetSkillButtonData() != null)
			{
				item.RefreshDynamicEffect();
			}
		});
	}

	private void OnSkillButtonCustomRefresh(ESkillButtonType buttonType, int from, int param)
	{
		ForEachBattleSkillItemByButtonType(buttonType, (BattleSkillItem item) =>
		{
			if (item.GetSkillButtonData() != null)
			{
				item.RefreshCustomHdData(from, param);
			}
		});
	}

	private void OnSkillButtonSkillIdRefresh(ESkillButtonType buttonType)
	{
		SkillButtonData skillButtonData = SkillButtonUiModel.Instance.GetSkillButtonDataByButton(buttonType);
		if (skillButtonData == null)
		{
			return;
		}
		ForEachBattleSkillItemByButtonType(buttonType, (BattleSkillItem item) =>
		{
			if (skillButtonData.GetSkillId() == 0)
			{
				item.Deactivate();
			}
			else
			{
				item.Refresh(skillButtonData);
			}
		});
	}

	private void OnSkillButtonAttributeRefresh(ESkillButtonType buttonType)
	{
		ForEachBattleSkillItemByButtonType(buttonType, (BattleSkillItem item) =>
		{
			item.RefreshAttribute();
		});
	}

	private void OnSkillButtonIconPathRefresh(ESkillButtonType buttonType)
	{
		ForEachBattleSkillItemByButtonType(buttonType, (BattleSkillItem item) =>
		{
			item.RefreshSkillIcon();
			item.RefreshSkillName();
		});
	}

	private void OnSkillButtonCdRefresh(ESkillButtonType buttonType)
	{
		ForEachBattleSkillItemByButtonType(buttonType, (BattleSkillItem item) =>
		{
			item.RefreshSkillCoolDown();
		});
	}

	private void OnSkillButtonLongPressRefresh(ESkillButtonType buttonType)
	{
		ForEachBattleSkillItemByButtonType(buttonType, (BattleSkillItem item) =>
		{
			item.RefreshSkillButtonLongPress();
			item.RefreshConfigLongPress();
		});
	}

	private void OnSkillButtonExtraEffectRefresh(ESkillButtonType buttonType)
	{
		ForEachBattleSkillItemByButtonType(buttonType, (BattleSkillItem item) =>
		{
			item.RefreshExtraEffect();
		});
	}

	private void OnBehaviorButtonEnableRefresh(EBehaviorType buttonType)
	{
		GetBehaviorButton(buttonType)?.RefreshEnable(bForce: false);
	}

	private void OnBehaviorButtonVisibleRefresh(EBehaviorType buttonType)
	{
		GetBehaviorButton(buttonType)?.RefreshVisible();
	}

	private void OnBehaviorButtonSkillIdRefresh(EBehaviorType buttonType)
	{
		GetBehaviorButton(buttonType)?.RefreshAll();
	}

	private void OnBehaviorButtonIconPathRefresh(EBehaviorType buttonType)
	{
		GetBehaviorButton(buttonType)?.RefreshSkillIcon();
	}

	private void OnBehaviorButtonDynamicEffectRefresh(EBehaviorType buttonType)
	{
		GetBehaviorButton(buttonType)?.RefreshDynamicEffect();
	}

	private void OnPauseGame(int flag)
	{
		if (flag == 1)
		{
			CancelBehaviorButtonInteractions();
		}
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem?.PauseGame(flag);
		}
	}

	private void OnChangedTimeScale()
	{
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem?.RefreshTimeDilation();
		}
	}

	private void OnCharSkillCdPauseStateChanged(bool _)
	{
		OnChangedTimeScale();
	}

	private void OnSkillButtonVisibleChanged()
	{
		bool visible = GetVisible();
		BaseVisible = BattleUiModel.Instance.ChildViewData.GetChildVisible(EBattleUiChild.MechaMobileSkillButton);
		CheckVisibleChange(visible);
	}

	public override void SetActive(bool visibility)
	{
		if (GetVisible() != visibility)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)114, "战斗子界面不要直接调用SetActive, 请调用SetVisible", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			base.SetActive(visibility);
		}
	}

	public void SetVisible(int visibleReason, bool bVisible)
	{
		bool visible = GetVisible();
		SetVisibleInner(visibleReason, bVisible);
		CheckVisibleChange(visible);
	}

	private void SetVisibleInner(int visibleReason, bool bVisible)
	{
		InnerVisibleState = VisibleStateUtil.SetVisible(InnerVisibleState, bVisible, visibleReason);
	}

	public bool GetVisible()
	{
		if (BaseVisible)
		{
			return InnerVisibleState == 0;
		}
		return false;
	}

	private void CheckVisibleChange(bool oldVisible)
	{
		bool visible = GetVisible();
		if (oldVisible != visible)
		{
			SetActive(visible);
		}
	}
}
