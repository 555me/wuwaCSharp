using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleSkillTreeSkillItemBase : UiPanelBase
{
	private RoleSkillIconItem? SkillIconItem;

	private ESkillTreeNodeState? State;

	private LevelSequencePlayer? LeftBranchSequencePlayer;

	private LevelSequencePlayer? RightBranchSequencePlayer;

	private bool IsSkillBranchEnable;

	protected override void OnStart()
	{
		SkillIconItem = new RoleSkillIconItem(GetSkillIconItem(), IsIconTexture());
		InitBranchSequencePlayer();
		SetToggleCallBack(OnToggleClick);
	}

	protected void InitBranchSequencePlayer()
	{
		UUIItem leftBranchItem = GetLeftBranchItem();
		if (leftBranchItem != null)
		{
			LeftBranchSequencePlayer = new LevelSequencePlayer(leftBranchItem);
		}
		UUIItem rightBranchItem = GetRightBranchItem();
		if (rightBranchItem != null)
		{
			RightBranchSequencePlayer = new LevelSequencePlayer(rightBranchItem);
		}
	}

	public void Update(int roleId, int skillNodeId)
	{
		SkillIconItem.SetId(roleId, skillNodeId);
		Refresh();
	}

	public int GetRoleId()
	{
		return SkillIconItem.GetRoleId();
	}

	public int GetSkillNodeId()
	{
		return SkillIconItem.GetSkillNodeId();
	}

	public int GetSkillId()
	{
		return SkillIconItem.GetSkillId();
	}

	public int GetUpgradeSkillId()
	{
		return SkillIconItem.GetUpgradeSkillId();
	}

	public Nullable GetSkillTreeNodeConfig()
	{
		return SkillIconItem.GetSkillTreeNodeConfig();
	}

	public Nullable GetSkillConfig()
	{
		return SkillIconItem.GetSkillConfig();
	}

	public Nullable GetUpgradeSkillConfig()
	{
		return SkillIconItem.GetUpgradeSkillConfig();
	}

	protected virtual UUIItem? GetSkillIconItem()
	{
		return null;
	}

	protected virtual UUIText? GetLevelText()
	{
		return null;
	}

	protected virtual UUIText? GetNameText()
	{
		return null;
	}

	protected virtual UUIItem? GetLockItem()
	{
		return null;
	}

	protected virtual UUIItem? GetLeftBranchItem()
	{
		return null;
	}

	protected virtual UUISprite? GetLeftBranchIcon()
	{
		return null;
	}

	protected virtual UUIItem? GetRightBranchItem()
	{
		return null;
	}

	protected virtual UUISprite? GetRightBranchIcon()
	{
		return null;
	}

	protected virtual UUIItem? GetStrongArrowUpItem()
	{
		return null;
	}

	protected virtual UUIItem? GetShowTagItem()
	{
		return null;
	}

	protected virtual UUITexture? GetShowTagTex()
	{
		return null;
	}

	public bool HasActiveBranchItem()
	{
		UUIItem? leftBranchItem = GetLeftBranchItem();
		if (leftBranchItem == null || !leftBranchItem.IsUIActiveSelf())
		{
			UUIItem? rightBranchItem = GetRightBranchItem();
			if (rightBranchItem == null)
			{
				return false;
			}
			return rightBranchItem.IsUIActiveSelf();
		}
		return true;
	}

	public void Refresh()
	{
		SkillIconItem.Refresh();
		RefreshName();
		RefreshLevel();
		RefreshState();
		RefreshSkillBranch();
		RefreshShowTag();
	}

	public void RefreshName()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		UUIText nameText = GetNameText();
		if (nameText != null)
		{
			Nullable upgradeSkillConfig = GetUpgradeSkillConfig();
			Nullable skillConfig = GetSkillConfig();
			Nullable val = upgradeSkillConfig ?? skillConfig;
			RoleSkillConfig instance = RoleSkillConfig.Instance;
			Skill value = val.Value;
			string skillTypeNameLocalText = instance.GetSkillTypeNameLocalText(value.SkillType);
			if (!string.IsNullOrEmpty(skillTypeNameLocalText))
			{
				nameText.SetText(skillTypeNameLocalText, true);
			}
		}
	}

	public void RefreshLevel()
	{
		int roleId = GetRoleId();
		int skillNodeId = GetSkillNodeId();
		int roleSkillTreeNodeLevel = RoleModel.Instance.GetRoleSkillTreeNodeLevel(roleId, skillNodeId);
		UUIText levelText = GetLevelText();
		if (levelText != null)
		{
			int? roleSkillMaxLevelBySkillNodeId = RoleSkillConfig.Instance.GetRoleSkillMaxLevelBySkillNodeId(skillNodeId);
			LguiUtil.Instance.SetLocalTextNew(levelText, "RoleSkillTreeLevelText", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { roleSkillTreeNodeLevel, roleSkillMaxLevelBySkillNodeId }));
		}
	}

	private void OnToggleClick()
	{
		EventSystem.Instance.Emit(EEventName.OnSkillTreeNodeToggleClick, this);
	}

	public void SetToggleCallBack(Action callBack)
	{
		SkillIconItem.SetToggleCallBack(callBack);
	}

	public void SetToggleState(EToggleState state, bool bFireEvent = false)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SkillIconItem.SetToggleState(state, bFireEvent);
	}

	public UUIItem GetSkillIconToggleItem()
	{
		return SkillIconItem.GetToggleItem();
	}

	public void RefreshState()
	{
		UUIItem lockItem = GetLockItem();
		UUIItem strongArrowUpItem = GetStrongArrowUpItem();
		State = RoleModel.Instance.GetRoleSkillTreeNodeState(GetRoleId(), GetSkillNodeId());
		if (State == ESkillTreeNodeState.Lock)
		{
			if (lockItem != null)
			{
				lockItem.SetUIActive(true);
			}
			if (strongArrowUpItem != null)
			{
				strongArrowUpItem.SetUIActive(false);
			}
		}
		else if (State == ESkillTreeNodeState.Active)
		{
			if (lockItem != null)
			{
				lockItem.SetUIActive(false);
			}
			if (strongArrowUpItem != null)
			{
				strongArrowUpItem.SetUIActive(false);
			}
		}
		else if (State == ESkillTreeNodeState.Inactive)
		{
			bool roleSkillTreeNodeConsumeSatisfied = RoleModel.Instance.GetRoleSkillTreeNodeConsumeSatisfied(GetRoleId(), GetSkillNodeId());
			if (lockItem != null)
			{
				lockItem.SetUIActive(false);
			}
			if (strongArrowUpItem != null)
			{
				strongArrowUpItem.SetUIActive(roleSkillTreeNodeConsumeSatisfied);
			}
		}
	}

	public void OnOtherNodeLevelChange()
	{
		if (State != ESkillTreeNodeState.Active)
		{
			SkillIconItem.RefreshState();
			RefreshState();
		}
	}

	public void OnSelfNodeLevelChange()
	{
		SkillIconItem.RefreshState();
		RefreshLevel();
		RefreshState();
	}

	public void OnNodeLevelChange(int nodeId)
	{
		if (nodeId == GetSkillNodeId())
		{
			OnSelfNodeLevelChange();
		}
		else
		{
			OnOtherNodeLevelChange();
		}
	}

	public new virtual ESkillTreeNodeType? GetType()
	{
		return null;
	}

	public virtual bool IsIconTexture()
	{
		return false;
	}

	public ESkillTreeNodeState? GetState()
	{
		return State;
	}

	public void TriggerToggle()
	{
		OnToggleClick();
	}

	public void RefreshSkillBranch(bool playAnim = false)
	{
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		UUIItem leftBranchItem = GetLeftBranchItem();
		UUIItem rightBranchItem = GetRightBranchItem();
		if (!CheckSkillBranchEnabled())
		{
			if (leftBranchItem != null)
			{
				leftBranchItem.SetUIActive(false);
			}
			if (rightBranchItem != null)
			{
				rightBranchItem.SetUIActive(false);
			}
			return;
		}
		int roleId = GetRoleId();
		int skillNodeId = GetSkillNodeId();
		int roleCurrentBranchIndex = RoleModel.Instance.GetRoleCurrentBranchIndex(roleId);
		if (playAnim && LeftBranchSequencePlayer != null && RightBranchSequencePlayer != null)
		{
			if (leftBranchItem != null)
			{
				leftBranchItem.SetUIActive(true);
			}
			if (rightBranchItem != null)
			{
				rightBranchItem.SetUIActive(true);
			}
			LeftBranchSequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
			RightBranchSequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
			LeftBranchSequencePlayer.PlayLevelSequenceByName((roleCurrentBranchIndex == 0) ? "Start" : "Close", blockClick: true);
			RightBranchSequencePlayer.PlayLevelSequenceByName((roleCurrentBranchIndex != 0) ? "Start" : "Close", blockClick: true);
		}
		else
		{
			ResetSkillBranchAnim();
			if (leftBranchItem != null)
			{
				leftBranchItem.SetUIActive(roleCurrentBranchIndex == 0);
			}
			if (rightBranchItem != null)
			{
				rightBranchItem.SetUIActive(roleCurrentBranchIndex != 0);
			}
		}
		UUISprite val = ((roleCurrentBranchIndex == 0) ? GetLeftBranchIcon() : GetRightBranchIcon());
		if (val != null)
		{
			int skillNodeCurrentBranchId = RoleModel.Instance.GetSkillNodeCurrentBranchId(roleId, skillNodeId);
			Nullable skillBranchConfigById = RoleConfig.Instance.GetSkillBranchConfigById(skillNodeCurrentBranchId);
			SkillBranch value = skillBranchConfigById.Value;
			SetSpriteByPath(value.Icon, val, setSize: false);
		}
	}

	private void ResetSkillBranchAnim()
	{
		LeftBranchSequencePlayer?.PlayLevelSequenceByName("Start");
		LeftBranchSequencePlayer?.EndSequenceLastFrame("Start");
		RightBranchSequencePlayer?.PlayLevelSequenceByName("Start");
		RightBranchSequencePlayer?.EndSequenceLastFrame("Start");
	}

	private bool CheckSkillBranchEnabled()
	{
		int roleId = GetRoleId();
		int skillNodeId = GetSkillNodeId();
		if (roleId == 0 || skillNodeId == 0)
		{
			return false;
		}
		if (IsSkillBranchEnable && RoleModel.Instance.IsRoleHasBranch(roleId))
		{
			return RoleModel.Instance.IsSkillNodeHasBranch(skillNodeId);
		}
		return false;
	}

	public void OnSkillBranchChanged()
	{
		if (CheckSkillBranchEnabled())
		{
			RefreshSkillBranch(playAnim: true);
		}
	}

	public void SetSkillBranchEnable(bool isEnable)
	{
		IsSkillBranchEnable = isEnable;
	}

	public void RefreshShowTag()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		UUIItem showTagItem = GetShowTagItem();
		UUITexture showTagTex = GetShowTagTex();
		if (showTagItem == null || showTagTex == null)
		{
			return;
		}
		if (!RoleModel.Instance.IsShowSkillShowTag)
		{
			showTagItem.SetUIActive(false);
			return;
		}
		Nullable skillConfig = GetSkillConfig();
		int num;
		if (!skillConfig.HasValue)
		{
			num = 0;
		}
		else
		{
			Skill valueOrDefault = skillConfig.GetValueOrDefault();
			num = valueOrDefault.SkillShowTagType;
		}
		switch (num)
		{
		case 1:
		{
			showTagItem.SetUIActive(true);
			string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("T_RoleDevelopRecommendA");
			SetTextureByPath(resourcePath2, showTagTex);
			break;
		}
		case 2:
		{
			showTagItem.SetUIActive(true);
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_RoleDevelopRecommendB");
			SetTextureByPath(resourcePath, showTagTex);
			break;
		}
		default:
			showTagItem.SetUIActive(false);
			break;
		}
	}
}
