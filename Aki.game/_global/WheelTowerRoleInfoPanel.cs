using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerRoleInfoPanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerRoleInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerRoleInfoPanel wheelTowerRoleInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					wheelTowerRoleInfoPanel.TagLayout = new GenericLayout<RoleTagMediumIconItem, int>((UUILayoutBase)(object)wheelTowerRoleInfoPanel.GetMultiTemplateLayout(1), () => new RoleTagMediumIconItem());
					wheelTowerRoleInfoPanel.SkillLayout = new GenericLayout<RoleSkillItem, int>((UUILayoutBase)(object)wheelTowerRoleInfoPanel.GetHorizontalLayout(3), wheelTowerRoleInfoPanel.CreateRoleSkillItem);
					wheelTowerRoleInfoPanel.WarningTipsPanel = new WarningTips();
					wheelTowerRoleInfoPanel.SkillBranchSwitchItem = new TeamRoleSelectSkillBranchItem
					{
						SwitchBranchHandler = wheelTowerRoleInfoPanel.SwitchSkillBranchHandler
					};
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						wheelTowerRoleInfoPanel.WarningTipsPanel.CreateByActorAsync(((UActorComponent)wheelTowerRoleInfoPanel.GetItem(19)).GetOwner()),
						wheelTowerRoleInfoPanel.SkillBranchSwitchItem.CreateByActorAsync(((UActorComponent)wheelTowerRoleInfoPanel.GetItem(21)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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

	public Action? OnClickConfirm;

	private GenericLayout<RoleTagMediumIconItem, int>? TagLayout;

	private GenericLayout<RoleSkillItem, int>? SkillLayout;

	private WarningTips? WarningTipsPanel;

	private TeamRoleSelectSkillBranchItem? SkillBranchSwitchItem;

	private int RoleId;

	public bool IsBurnMode { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 24;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIMultiTemplateLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (18, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (17, (Action)(() =>
		{
			OnClickConfirm?.Invoke();
		}));
		num++;
		span2[num] = (18, new Action(OnDetailClick));
		BtnBindInfo = list2;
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
		UUIItem? item = GetItem(16);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public void Refresh(int roleId)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (roleId == 0)
		{
			return;
		}
		RoleId = roleId;
		if (!IsBurnMode)
		{
			WheelTowerModel.Instance.TmpSelectRoleId = roleId;
		}
		int id = WheelTowerModel.Instance.TryGetRealRoleId(roleId);
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(id);
		if (roleConfig.HasValue)
		{
			UUIText? text = GetText(0);
			if (text != null)
			{
				RoleInfo value = roleConfig.Value;
				text.ShowTextNew(value.Name);
			}
			RefreshTag(roleConfig.Value);
			RefreshSkill(roleConfig.Value);
			RefreshTemplate(roleId);
			RefreshSpecialBuffUsed(roleId);
			RefreshConflict(roleId);
			RefreshLeftBtn();
			RefreshSkillBranch();
		}
	}

	public void RefreshLeftBtn()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(18);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(!IsBurnMode && WheelTowerModel.Instance.TmpSelectedRoleMap.Count != 0);
			}
		}
	}

	public void SetConfirmInteractive(bool interactive)
	{
		UUIButtonComponent? button = GetButton(17);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(interactive);
		}
	}

	private RoleSkillItem CreateRoleSkillItem()
	{
		RoleSkillItem roleSkillItem = new RoleSkillItem();
		roleSkillItem.RoleIdGetter = () => RoleId;
		roleSkillItem.SetToggleCallback(OnSkillItemClick);
		return roleSkillItem;
	}

	private void OnSkillItemClick(int skillId)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		SkillLayout?.SelectGridProxyByKey(skillId);
		Nullable skillConfigById = RoleSkillConfig.Instance.GetSkillConfigById(skillId);
		if (!skillConfigById.HasValue)
		{
			return;
		}
		UUIText? text = GetText(5);
		Skill value;
		if (text != null)
		{
			value = skillConfigById.Value;
			text.ShowTextNew(value.SkillName);
		}
		UUIText? text2 = GetText(6);
		if (text2 != null)
		{
			RoleSkillConfig instance = RoleSkillConfig.Instance;
			value = skillConfigById.Value;
			text2.SetText(instance.GetSkillTypeNameLocalText(value.SkillType) ?? string.Empty, true);
		}
		int num = WheelTowerModel.Instance.TryGetRealRoleId(RoleId);
		bool flag = WheelTowerModel.Instance.IsEnhanceSkill(num, skillId);
		UUIText? text3 = GetText(12);
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive(flag);
		}
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		if (flag)
		{
			RoleInfo value2 = RoleConfig.Instance.GetRoleConfig(num).Value;
			string item3 = ConfigMultiTextLang.GetLocalTextNew(value2.Name, (string)null) ?? string.Empty;
			LguiUtil.Instance.SetLocalTextNew(GetText(9), "WheelBattleRoleInfo_StrTips", new _003C_003Ez__ReadOnlySingleElementList<object>(item3));
			WheelTowerModel instance2 = WheelTowerModel.Instance;
			value = skillConfigById.Value;
			(string, string[])? roleSkillEnhanceDescAndParam = instance2.GetRoleSkillEnhanceDescAndParam(num, value.SkillType);
			if (roleSkillEnhanceDescAndParam.HasValue)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(10), roleSkillEnhanceDescAndParam.Value.Item1, roleSkillEnhanceDescAndParam.Value.Item2);
			}
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text4 = GetText(12);
			value = skillConfigById.Value;
			string skillDescribe = value.SkillDescribe;
			value = skillConfigById.Value;
			instance3.SetLocalTextNew(text4, skillDescribe, value.SkillDetailNum());
		}
		else
		{
			LguiUtil instance4 = LguiUtil.Instance;
			UUIText? text5 = GetText(10);
			value = skillConfigById.Value;
			string skillDescribe2 = value.SkillDescribe;
			value = skillConfigById.Value;
			instance4.SetLocalTextNew(text5, skillDescribe2, value.SkillDetailNum());
		}
	}

	private void RefreshTemplate(int roleId)
	{
		bool flag = WheelTowerModel.Instance.IsTemplateRole(roleId);
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			UUIText? text = GetText(14);
			if (text != null)
			{
				text.ShowTextNew(WheelTowerModel.Instance.GetTemplateRoleDesc(roleId));
			}
		}
	}

	private void RefreshSpecialBuffUsed(int roleId)
	{
		bool flag = !IsBurnMode && WheelTowerModel.Instance.IsRoleUsedBySpecialBuff(roleId);
		UUIItem? item = GetItem(22);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			WheelTowerModel instance = WheelTowerModel.Instance;
			int roleBurnedRound = instance.GetRoleBurnedRound(roleId);
			int num = ((roleBurnedRound >= 0) ? roleBurnedRound : instance.SelectedRound) + 1;
			LguiUtil.Instance.SetLocalTextNew(GetText(23), "NewTower_RoleUsedbySP", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
		}
	}

	private void RefreshConflict(int roleId)
	{
		if (IsBurnMode || WheelTowerModel.Instance.IsTemplateRole(roleId) || WheelTowerModel.Instance.SelectedEnergyInfo.GetRoleEnergy(roleId) <= 0)
		{
			WarningTipsPanel?.SetUiActive(visibility: false);
			return;
		}
		IConflictInfo conflictInfo = WheelTowerModel.Instance.CheckConflict(roleId);
		WarningTipsPanel?.SetUiActive(conflictInfo != null);
		if (conflictInfo != null)
		{
			if (conflictInfo.WeaponConflict && conflictInfo.PhantomConflict)
			{
				WarningTipsPanel?.SetTextById("WheelBattleRoleInfo_WeaponAndPhantomConflict");
			}
			else if (conflictInfo.WeaponConflict)
			{
				WarningTipsPanel?.SetTextById("WheelBattleRoleInfo_WeaponConflict");
			}
			else if (conflictInfo.PhantomConflict)
			{
				WarningTipsPanel?.SetTextById("WheelBattleRoleInfo_PhantomConflict");
			}
		}
	}

	private void RefreshTag(RoleInfo roleInfo)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		int[] roleTagByRoleInfo = RoleModel.Instance.GetRoleTagByRoleInfo(roleInfo);
		TagLayout?.RefreshByData((roleTagByRoleInfo == null) ? new List<int>() : new List<int>(roleTagByRoleInfo));
		GenericLayout<RoleTagMediumIconItem, int>? tagLayout = TagLayout;
		if (tagLayout != null)
		{
			UUIItem? rootUiItem = tagLayout.GetRootUiItem();
			if (rootUiItem != null)
			{
				rootUiItem.SetUIActive(roleTagByRoleInfo != null && roleTagByRoleInfo.Length != 0);
			}
		}
	}

	private void RefreshSkill(RoleInfo roleInfo)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<Skill> skillList = RoleSkillConfig.Instance.GetSkillList(roleInfo.SkillId);
		if (skillList == null)
		{
			return;
		}
		List<Skill> list = new List<Skill>(skillList);
		RoleSkillData roleSkillData = RoleModel.Instance.GetRoleDataById(roleInfo.Id)?.GetSkillData();
		if (roleSkillData != null && roleSkillData.HasAnySkillUpgrade())
		{
			for (int i = 0; i < list.Count; i++)
			{
				Skill val = list[i];
				int skillIdAfterUpgrade = roleSkillData.GetSkillIdAfterUpgrade(val.Id);
				if (skillIdAfterUpgrade > 0)
				{
					Nullable skillConfigById = RoleSkillConfig.Instance.GetSkillConfigById(skillIdAfterUpgrade);
					if (skillConfigById.HasValue)
					{
						list[i] = skillConfigById.Value;
					}
				}
			}
		}
		List<int> skillList2 = new List<int>();
		IReadOnlyList<int> obj = ConfigCommonParamById.GetIntArrayConfig("DisplaySkillTypes") ?? Array.Empty<int>();
		int enhancedSkillIndex = -1;
		foreach (int item in obj)
		{
			foreach (Skill item2 in list)
			{
				Skill current2 = item2;
				if (current2.SkillType == item)
				{
					skillList2.Add(current2.Id);
					if (enhancedSkillIndex == -1 && WheelTowerModel.Instance.IsEnhanceSkill(roleInfo.Id, current2.Id))
					{
						enhancedSkillIndex = skillList2.Count - 1;
					}
					break;
				}
			}
		}
		SkillLayout?.RefreshByData(skillList2, () =>
		{
			if (skillList2.Count != 0)
			{
				int index = ((enhancedSkillIndex != -1) ? enhancedSkillIndex : 0);
				SkillLayout.GetLayoutItemByIndex(index)?.SetSelectedState(selected: true, skipAnim: true);
				OnSkillItemClick(skillList2[index]);
			}
		});
	}

	private void OnDetailClick()
	{
		Dictionary<int, int>.ValueCollection values = WheelTowerModel.Instance.TmpSelectedRoleMap.Values;
		if (values.Count > 0)
		{
			List<int> list = new List<int>(values);
			RoleController instance = RoleController.Instance;
			OpenRoleMainViewData openRoleMainViewData = new OpenRoleMainViewData
			{
				AgentType = ERoleAgentType.Normal
			};
			openRoleMainViewData.SelectRoleId = list[list.Count - 1];
			openRoleMainViewData.RoleIdList = list;
			openRoleMainViewData.Source = ERoleViewSource.WheelTower;
			instance.OpenRoleMainViewByParam(openRoleMainViewData);
		}
	}

	private void RefreshSkillBranch()
	{
		bool flag = !IsBurnMode && RoleModel.Instance.IsRoleHasBranch(RoleId);
		SkillBranchSwitchItem?.SetUiActive(flag);
		UUIItem? item = GetItem(20);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (!flag)
		{
			return;
		}
		SkillBranchSwitchItem?.SetActiveBranchIndex(RoleModel.Instance.GetRoleSkillBranchIndexInCurrentGamePlay(RoleId));
		SkillBranchSwitchItem?.RefreshIcon((int index) =>
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			int roleBranchIdByIndex = RoleModel.Instance.GetRoleBranchIdByIndex(RoleId, index);
			Nullable skillBranchConfigById = RoleConfig.Instance.GetSkillBranchConfigById(roleBranchIdByIndex);
			object obj;
			if (!skillBranchConfigById.HasValue)
			{
				obj = null;
			}
			else
			{
				SkillBranch valueOrDefault = skillBranchConfigById.GetValueOrDefault();
				obj = valueOrDefault.Icon;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			return (string)obj;
		});
	}

	private void SwitchSkillBranchHandler(int skillBranch)
	{
		int roleBranchIdByIndex = RoleModel.Instance.GetRoleBranchIdByIndex(RoleId, skillBranch);
		if (RoleModel.Instance.IsInGamePlayRoleEdit)
		{
			RoleController.Instance.ModifyRoleSkillBranchInCurrentGamePlay(RoleId, roleBranchIdByIndex);
		}
		else
		{
			RoleController.Instance.RequestRoleSkillBranchModify(RoleId, roleBranchIdByIndex);
		}
	}
}
