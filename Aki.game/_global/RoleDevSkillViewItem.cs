using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleDev;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleDevSkillViewItem : UiPanelBase
{
	private enum EComponent
	{
		TxtSwitchState,
		BtnSwitchState,
		PanelSkillSlot0,
		PanelSkillSlot1,
		PanelSkillSlot2,
		PanelSkillSlot3,
		PanelSkillSlot4,
		PanelItemRight,
		BtnItemJump,
		PanelTxtOffset,
		BtnItemPerfectJump,
		PanelItemRightLine,
		PanelItemDetailLayout,
		PanelItemList,
		PanelSwitch,
		TxtTitle,
		PanelItemDescription
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeButtons_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevSkillViewItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevSkillViewItem roleDevSkillViewItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleDevSkillViewItem.NormalButtonItem = new ButtonItem();
					roleDevSkillViewItem.HighLightButtonItem = new ButtonItem();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						roleDevSkillViewItem.NormalButtonItem.CreateThenShowByActorAsync(((UActorComponent)roleDevSkillViewItem.GetItem(8)).GetOwner()),
						roleDevSkillViewItem.HighLightButtonItem.CreateThenShowByActorAsync(((UActorComponent)roleDevSkillViewItem.GetItem(10)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeButtons_003Ed__19>(ref val2, ref this);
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
				roleDevSkillViewItem.NormalButtonItem.SetFunction(roleDevSkillViewItem.OnClickBtnJump);
				roleDevSkillViewItem.HighLightButtonItem.SetFunction(roleDevSkillViewItem.OnClickBtnJump);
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
	private struct _003CInitializeSkillSlots_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevSkillViewItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevSkillViewItem roleDevSkillViewItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					RoleDevSkillViewItem roleDevSkillViewItem2 = _003C_003E4__this;
					int[] array = new int[5] { 2, 3, 4, 5, 6 };
					List<UniTask> list = new List<UniTask>();
					int i;
					for (i = 0; i < array.Length; i++)
					{
						int name = array[i];
						RoleDevSkillSlotItem roleDevSkillSlotItem = new RoleDevSkillSlotItem();
						UniTask item = roleDevSkillSlotItem.CreateThenShowByActorAsync(((UActorComponent)roleDevSkillViewItem.GetItem(name)).GetOwner());
						list.Add(item);
						roleDevSkillSlotItem.SetClickCallback(() =>
						{
							roleDevSkillViewItem2.OnSkillSlotClick(i);
						});
						roleDevSkillViewItem.SkillSlotItems.Add(roleDevSkillSlotItem);
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeSkillSlots_003Ed__18>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevSkillViewItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevSkillViewItem roleDevSkillViewItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleDevSkillViewItem.DetailVerticalLayout = new GenericLayout<RoleDevDetailItem, IRoleDevDetailItemData>((UUILayoutBase)(object)roleDevSkillViewItem.GetVerticalLayout(12), roleDevSkillViewItem.CreateDetailItem);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						roleDevSkillViewItem.InitializeSkillSlots(),
						roleDevSkillViewItem.InitializeButtons()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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

	private readonly List<RoleDevSkillSlotItem> SkillSlotItems = new List<RoleDevSkillSlotItem>();

	private GenericLayout<RoleDevDetailItem, IRoleDevDetailItemData>? DetailVerticalLayout;

	private RoleDevSkillViewItemDataBase? Data;

	private ButtonItem? NormalButtonItem;

	private ButtonItem? HighLightButtonItem;

	public Action<int>? OnClickToggleCallBack;

	public Func<int, bool>? CanClickCallBack;

	public Action<RoleDevSkillViewItemDataBase>? OnConfirmCallback;

	public Action<RoleDevSkillViewItemDataBase>? OnPlanChangeCallback;

	public UiBehaviorLevelSequence? UiViewSequence;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIVerticalLayout)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIText)),
			(16, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickSwitchState)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeCreateImplement()
	{
		UiViewSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(UiViewSequence);
	}

	public void Refresh(RoleDevSkillViewItemDataBase data)
	{
		Data = data;
		RefreshSkillSlots(data);
		HandlePerfectPlan(data);
		RefreshDetailItems(data);
		RefreshButtonStates(data);
	}

	private void HandlePerfectPlan(RoleDevSkillViewItemDataBase data)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		bool flag = RoleDevUtils.GetRoleTypeTagByRoleId(data.RoleId) == ERoleTypeTag.Forecast;
		string textStringId = ((data.IsPerfectPlan || data.ShouldForcePerfectPlan) ? "RoleProject_SkillUpgradePrefect" : "RoleProject_SkillUpgradeBasic");
		LguiUtil.Instance.SetLocalTextNew(GetText(15), textStringId);
		if (flag)
		{
			UUIButtonComponent button = GetButton(1);
			UUIText text = GetText(0);
			if (button != null && text != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
				((UUIItem)text).SetUIActive(false);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(15), "RoleProject_SkillUpgradePrefect");
			return;
		}
		Nullable cultivateProject = RoleDevUtils.GetCultivateProject(data.RoleId);
		int num;
		if (cultivateProject.HasValue)
		{
			RoleDevCultivateProject value = cultivateProject.Value;
			if (value.PrefectSkillLevel() != null)
			{
				value = cultivateProject.Value;
				num = ((value.PrefectSkillLevel().Length != 0) ? 1 : 0);
				goto IL_00d8;
			}
		}
		num = 0;
		goto IL_00d8;
		IL_00d8:
		bool flag2 = (byte)num != 0;
		UUIButtonComponent button2 = GetButton(1);
		UUIText text2 = GetText(0);
		if (button2 != null && text2 != null)
		{
			bool flag3 = flag2 && !data.ShouldForcePerfectPlan;
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(flag3);
			((UUIItem)text2).SetUIActive(flag3);
			if (flag3)
			{
				string textStringId2 = (data.IsPerfectPlan ? "RoleProject_Button_SkillUpgradeBasic" : "RoleProject_Button_SkillUpgradePrefect");
				LguiUtil.Instance.SetLocalTextNew(text2, textStringId2);
			}
		}
	}

	private void RefreshDetailItems(RoleDevSkillViewItemDataBase data)
	{
		List<IRoleDevDetailItemData> list = ((RoleDevUtils.GetRoleTypeTagByRoleId(data.RoleId) == ERoleTypeTag.Forecast || data.IsPerfectPlan || data.ShouldForcePerfectPlan) ? data.PerfectDetailItems : data.NormalDetailItems);
		DetailVerticalLayout?.RefreshByData(list);
		GetItem(16).SetUIActive(list.Count != 0);
	}

	private void RefreshButtonStates(RoleDevSkillViewItemDataBase data)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetVerticalLayout(12)).RootUIComp.Get().SetUIActive(true);
		bool flag = RoleDevUtils.GetRoleTypeTagByRoleId(data.RoleId) == ERoleTypeTag.Forecast;
		bool isRoleOwned = data.IsRoleOwned;
		bool flag2 = !flag & isRoleOwned;
		GetItem(7).SetUIActive(flag2);
		GetItem(11).SetUIActive(!flag2);
		if (!isRoleOwned)
		{
			NormalButtonItem?.SetUiActive(visibility: false);
			HighLightButtonItem?.SetUiActive(visibility: false);
			GetItem(9).SetUIActive(false);
			return;
		}
		bool currentPlanFinished = data.CurrentPlanFinished;
		bool flag3 = false;
		bool flag4 = false;
		string text = "";
		bool flag5 = false;
		if (currentPlanFinished)
		{
			bool isBreakthroughLevelLow = data.IsBreakthroughLevelLow;
			flag3 = true;
			flag4 = false;
			text = "RoleProject_Button02";
			flag5 = isBreakthroughLevelLow;
		}
		else
		{
			bool currentPlanMaterialEnough = data.CurrentPlanMaterialEnough;
			flag3 = !currentPlanMaterialEnough;
			flag4 = currentPlanMaterialEnough;
			text = "RoleProject_Button01";
			flag5 = false;
		}
		NormalButtonItem?.SetLocalTextNew(text);
		HighLightButtonItem?.SetLocalTextNew(text);
		NormalButtonItem?.SetUiActive(flag3);
		HighLightButtonItem?.SetUiActive(flag4);
		GetItem(9).SetUIActive(flag5);
		if (flag5)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(9), "RoleProject_Tips05");
		}
	}

	[AsyncStateMachine(typeof(_003CInitializeSkillSlots_003Ed__18))]
	private UniTask InitializeSkillSlots()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeSkillSlots_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeSkillSlots_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitializeButtons_003Ed__19))]
	private UniTask InitializeButtons()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeButtons_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeButtons_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshSkillSlots(RoleDevSkillViewItemDataBase data)
	{
		List<ISkillSlotExtendData> skillSlots = data.SkillSlots;
		for (int i = 0; i < SkillSlotItems.Count; i++)
		{
			RoleDevSkillSlotItem roleDevSkillSlotItem = SkillSlotItems[i];
			ISkillSlotExtendData data2 = ((i < skillSlots.Count) ? skillSlots[i] : null);
			roleDevSkillSlotItem.SetIsPerfectPlan(data.IsPerfectPlan || data.ShouldForcePerfectPlan);
			roleDevSkillSlotItem.Refresh(data2);
		}
	}

	private RoleDevDetailItem CreateDetailItem()
	{
		return new RoleDevDetailItem();
	}

	private void OnClickSwitchState()
	{
		if (Data != null)
		{
			UiViewSequence?.StopSequenceByKey("Switch", needEvent: false, toLastFrame: true);
			UiViewSequence?.PlaySequence("Switch");
			Data.SwitchPlan();
			OnPlanChangeCallback?.Invoke(Data);
			RoleDevController.Instance.LogRoleDevSubPageClick(Data.RoleId, ERoleDevMainPage.Skill, ERoleDevSubPageButton.SkillSwitchToPlan);
			Refresh(Data);
		}
	}

	private void OnClickBtnJump(int _)
	{
		RoleDevSkillViewItemDataBase? data = Data;
		if (data != null && data.IsRoleOwned)
		{
			RoleDevSkillMergeViewParams param = new RoleDevSkillMergeViewParams
			{
				RoleId = (Data?.RoleId ?? 0),
				SkillNodeIndex = RoleDevConfig.Instance.GetDefaultSkillNodeIndex()
			};
			bool currentPlanFinished = Data.CurrentPlanFinished;
			RoleDevController.Instance.LogRoleDevSubPageClick(Data.RoleId, ERoleDevMainPage.Skill, currentPlanFinished ? ERoleDevSubPageButton.SkillGoToView : ERoleDevSubPageButton.SkillGoToCultivation);
			UiManager.Instance.OpenView(EUiViewName.RoleSkillMergeView, param);
		}
	}

	private void OnSkillSlotClick(int index)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		List<ISkillSlotExtendData> list = Data?.SkillSlots ?? new List<ISkillSlotExtendData>();
		ISkillSlotExtendData skillSlotExtendData = ((index < list.Count) ? list[index] : null);
		if (skillSlotExtendData != null)
		{
			Nullable skillTreeNode = RoleSkillConfig.Instance.GetSkillTreeNode(skillSlotExtendData.SkillNodeId);
			RoleDevSkillMergeViewParams roleDevSkillMergeViewParams = new RoleDevSkillMergeViewParams
			{
				RoleId = (Data?.RoleId ?? 0)
			};
			int skillNodeIndex;
			if (!skillTreeNode.HasValue)
			{
				skillNodeIndex = RoleDevConfig.Instance.GetDefaultSkillNodeIndex();
			}
			else
			{
				SkillTree valueOrDefault = skillTreeNode.GetValueOrDefault();
				skillNodeIndex = valueOrDefault.NodeIndex;
			}
			roleDevSkillMergeViewParams.SkillNodeIndex = skillNodeIndex;
			RoleDevSkillMergeViewParams param = roleDevSkillMergeViewParams;
			UiManager.Instance.OpenView(EUiViewName.RoleSkillMergeView, param);
		}
	}
}
