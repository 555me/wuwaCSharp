using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.RoleDev;
using CSharpScript.Game.Module.RoleUi.RoleDevelop.Data;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopProjectSkillPanel : RoleDevelopProjectBasePanel
{
	private enum EComponentType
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
	private struct _003CInitButtons_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopProjectSkillPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevelopProjectSkillPanel roleDevelopProjectSkillPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0120;
					}
					roleDevelopProjectSkillPanel.NormalButtonItem = new ButtonItem();
					val2 = roleDevelopProjectSkillPanel.NormalButtonItem.CreateThenShowByActorAsync(((UActorComponent)roleDevelopProjectSkillPanel.GetItem(8)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitButtons_003Ed__9>(ref val, ref this);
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
				roleDevelopProjectSkillPanel.NormalButtonItem.SetFunction(roleDevelopProjectSkillPanel.OnClickBtnJump);
				roleDevelopProjectSkillPanel.HighLightButtonItem = new ButtonItem();
				val2 = roleDevelopProjectSkillPanel.HighLightButtonItem.CreateThenShowByActorAsync(((UActorComponent)roleDevelopProjectSkillPanel.GetItem(10)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitButtons_003Ed__9>(ref val, ref this);
					return;
				}
				goto IL_0120;
				IL_0120:
				val.GetResult();
				roleDevelopProjectSkillPanel.HighLightButtonItem.SetFunction(roleDevelopProjectSkillPanel.OnClickBtnJump);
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
	private struct _003CInitSkillSlotItems_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopProjectSkillPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevelopProjectSkillPanel roleDevelopProjectSkillPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					for (int i = 2; i <= 6; i++)
					{
						RoleDevelopProjectSkillSlotItem roleDevelopProjectSkillSlotItem = new RoleDevelopProjectSkillSlotItem();
						list.Add(roleDevelopProjectSkillSlotItem.CreateThenShowByActorAsync(((UActorComponent)roleDevelopProjectSkillPanel.GetItem(i)).GetOwner()));
						roleDevelopProjectSkillPanel.SkillSlotItems.Add(roleDevelopProjectSkillSlotItem);
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSkillSlotItems_003Ed__8>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopProjectSkillPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevelopProjectSkillPanel roleDevelopProjectSkillPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00ec;
					}
					roleDevelopProjectSkillPanel.ItemLayout = new GenericLayout<RoleDevelopProjectMaterialItem, RoleDevelopProjectMaterialItemData>((UUILayoutBase)(object)roleDevelopProjectSkillPanel.GetVerticalLayout(12), roleDevelopProjectSkillPanel.CreateMaterialItem);
					val2 = roleDevelopProjectSkillPanel.InitButtons();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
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
				val2 = roleDevelopProjectSkillPanel.InitSkillSlotItems();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
					return;
				}
				goto IL_00ec;
				IL_00ec:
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

	private readonly Dictionary<EItemMaterialType, ERoleDevelopLogSubPage> SkillDevelopMaterialTypeToLogSubPageMap = new Dictionary<EItemMaterialType, ERoleDevelopLogSubPage>
	{
		{
			EItemMaterialType.Weekly,
			ERoleDevelopLogSubPage.SkillDevelopSkillMaterial
		},
		{
			EItemMaterialType.WeaponSkill,
			ERoleDevelopLogSubPage.SkillDevelopWeaponAndSkillMaterial1
		},
		{
			EItemMaterialType.Drop,
			ERoleDevelopLogSubPage.SkillDevelopWeaponAndSkillMaterial2
		}
	};

	private List<RoleDevelopProjectSkillSlotItem> SkillSlotItems = new List<RoleDevelopProjectSkillSlotItem>();

	private ButtonItem NormalButtonItem;

	private ButtonItem HighLightButtonItem;

	private GenericLayout<RoleDevelopProjectMaterialItem, RoleDevelopProjectMaterialItemData> ItemLayout;

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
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
		num2++;
		span[num2] = (12, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickSwitchState));
		BtnBindInfo = list2;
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

	[AsyncStateMachine(typeof(_003CInitSkillSlotItems_003Ed__8))]
	private UniTask InitSkillSlotItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSkillSlotItems_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSkillSlotItems_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitButtons_003Ed__9))]
	private UniTask InitButtons()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitButtons_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitButtons_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshSkillSlotItems()
	{
		List<RoleDevelopSkillData> skillDevelopData = Data.GetProjectData().GetSkillDevelopData();
		for (int i = 0; i < SkillSlotItems.Count; i++)
		{
			SkillSlotItems[i].Refresh(skillDevelopData[i]);
		}
	}

	private void RefreshItemLayout()
	{
		List<RoleDevelopProjectMaterialItemData> skillDevelopProjectViewItems = Data.GetProjectData().GetSkillDevelopProjectViewItems();
		foreach (RoleDevelopProjectMaterialItemData item in skillDevelopProjectViewItems)
		{
			if (SkillDevelopMaterialTypeToLogSubPageMap.TryGetValue(item.GroupItem.Type, out var value))
			{
				item.LogSubPage = value;
				item.LogRoleId = Data.GetId();
				item.LogMainPage = ERoleDevelopCategoryType.Skill;
			}
		}
		ItemLayout.RefreshByData(skillDevelopProjectViewItems);
		GetItem(16).SetUIActive(skillDevelopProjectViewItems.Count > 0);
	}

	private void RefreshTitle()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.SetLocalTextNew(GetText(15), "RoleProject_SkillUpgradePrefect");
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(false);
		((UUIItem)GetText(0)).SetUIActive(false);
	}

	private void RefreshButtons()
	{
		int id = Data.GetId();
		bool flag = RoleDevelopUtil.IsProspectRole(id);
		bool flag2 = RoleModel.Instance.IsRoleOwned(id);
		bool flag3 = flag2 && !flag;
		GetItem(7).SetUIActive(flag3);
		GetItem(11).SetUIActive(!flag3);
		UUIItem item = GetItem(9);
		if (!flag2)
		{
			NormalButtonItem.SetUiActive(visibility: false);
			HighLightButtonItem.SetUiActive(visibility: false);
			item.SetUIActive(false);
			return;
		}
		RoleDevelopProjectBaseData projectData = Data.GetProjectData();
		bool flag4 = projectData.IsSkillPlanFinished();
		bool flag5 = false;
		bool flag6 = false;
		string text = "";
		bool flag7 = false;
		if (flag4)
		{
			List<RoleDevelopSkillData> skillDevelopData = projectData.GetSkillDevelopData();
			int breachLevel = RoleModel.Instance.GetRoleDataById(id).GetLevelData().GetBreachLevel();
			bool flag8 = skillDevelopData.TrueForAll((RoleDevelopSkillData skill) => skill.CurrentLevel >= skill.TargetLevel);
			flag5 = true;
			flag6 = false;
			text = "RoleProject_Button02";
			flag7 = flag8 && breachLevel < 6;
		}
		else
		{
			bool flag9 = RoleDevelopUtil.CheckIsAllNeedItemsEnoughOrCanBeFilled(projectData.GetSkillPlanNeedItems());
			flag5 = !flag9;
			flag6 = flag9;
			text = "RoleProject_Button01";
			flag7 = false;
		}
		NormalButtonItem.SetLocalTextNew(text);
		HighLightButtonItem.SetLocalTextNew(text);
		NormalButtonItem.SetUiActive(flag5);
		HighLightButtonItem.SetUiActive(flag6);
		item.SetUIActive(flag7);
	}

	public override void OnCommonItemCountAnyChange(int configId)
	{
		RefreshButtons();
		ItemLayout.RefreshWithoutDataSync();
	}

	protected override void OnRefreshView(bool forceRefresh)
	{
		RefreshSkillSlotItems();
		RefreshItemLayout();
		RefreshTitle();
		RefreshButtons();
	}

	private void OnClickSwitchState()
	{
		StopSequenceByName("Switch", needEvent: false, toLastFrame: true);
		PlaySequenceByName("Switch");
		RoleController.Instance.LogRoleDevelopClick(Data.GetId(), ERoleDevelopCategoryType.Skill, ERoleDevelopLogSubPage.SkillDevelopSwitchPlan);
	}

	private void OnClickBtnJump(int value)
	{
		int id = Data.GetId();
		if (RoleModel.Instance.IsRoleOwned(id))
		{
			RoleDevSkillMergeViewParams param = new RoleDevSkillMergeViewParams
			{
				RoleId = id,
				SkillNodeIndex = RoleDevConfig.Instance.GetDefaultSkillNodeIndex()
			};
			UiManager.Instance.OpenView(EUiViewName.RoleSkillMergeView, param);
			ERoleDevelopLogSubPage subPage = (Data.GetProjectData().IsSkillPlanFinished() ? ERoleDevelopLogSubPage.SkillDevelopPerfectJump : ERoleDevelopLogSubPage.SkillDevelopJump);
			RoleController.Instance.LogRoleDevelopClick(id, ERoleDevelopCategoryType.Skill, subPage);
		}
	}

	private RoleDevelopProjectMaterialItem CreateMaterialItem()
	{
		return new RoleDevelopProjectMaterialItem();
	}
}
