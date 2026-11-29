using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleSkillIconItem : UiPanelBase
{
	private enum EComponents
	{
		Toggle,
		Icon,
		ActivatedItem,
		InactiveItem,
		LockItem,
		ExIcon1,
		ExIcon2,
		ExtendToggleTransition
	}

	private int RoleId;

	private int SkillNodeId;

	private int SkillId;

	private int UpgradeSkillId;

	private Nullable SkillTreeNodeConfig;

	private Nullable SkillConfig;

	private Nullable UpgradeSkillConfig;

	private Action? ToggleCallBack;

	private readonly bool UseTexture;

	public RoleSkillIconItem(UUIItem uiItem, bool useTexture = false)
	{
		UseTexture = useTexture;
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		if (UseTexture)
		{
			ComponentRegisterInfos.Add((1, typeof(UUITexture)));
			ComponentRegisterInfos.Add((5, typeof(UUITexture)));
			ComponentRegisterInfos.Add((6, typeof(UUITexture)));
			ComponentRegisterInfos.Add((7, typeof(UUIExtendToggleTextureTransition)));
		}
		else
		{
			ComponentRegisterInfos.Add((1, typeof(UUISprite)));
			ComponentRegisterInfos.Add((5, typeof(UUISprite)));
			ComponentRegisterInfos.Add((6, typeof(UUISprite)));
			ComponentRegisterInfos.Add((7, typeof(UUIExtendToggleSpriteTransition)));
		}
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(ToggleCallBackInternal));
		BtnBindInfo = list2;
	}

	private void ToggleCallBackInternal(EToggleState toggleState)
	{
		ToggleCallBack?.Invoke();
	}

	public void Update(int roleId, int skillNodeId)
	{
		SetId(roleId, skillNodeId);
		Refresh();
	}

	public void SetId(int roleId, int skillNodeId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		RoleId = roleId;
		SkillNodeId = skillNodeId;
		SkillTreeNodeConfig = RoleSkillConfig.Instance.GetSkillTreeNode(SkillNodeId).Value;
		SkillTree value = SkillTreeNodeConfig.Value;
		int num = (SkillId = value.SkillId);
		SkillConfig = ((SkillId > 0) ? RoleSkillConfig.Instance.GetSkillConfigById(num) : ((Nullable)null));
		UpgradeSkillId = ((num > 0) ? RoleModel.Instance.GetUpgradeSkillIdIfUpgraded(num, roleId) : 0);
		UpgradeSkillConfig = ((UpgradeSkillId > 0) ? RoleSkillConfig.Instance.GetSkillConfigById(UpgradeSkillId) : ((Nullable)null));
	}

	public void Refresh()
	{
		RefreshSkillIcon();
		RefreshState();
	}

	public void RefreshState()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		int roleSkillTreeNodeLevel = RoleModel.Instance.GetRoleSkillTreeNodeLevel(RoleId, SkillNodeId);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(roleSkillTreeNodeLevel > 0);
		}
		UUIItem val = (UUIItem)(UseTexture ? ((object)GetTexture(5)) : ((object)GetSprite(5)));
		if (val != null)
		{
			UUIItem val2 = val;
			bool flag = roleSkillTreeNodeLevel > 0;
			Nullable val3 = val.changeColor;
			val2.SetChangeColor(flag, ref val3);
		}
		val = (UUIItem)(UseTexture ? ((object)GetTexture(6)) : ((object)GetSprite(6)));
		if (val != null)
		{
			UUIItem val4 = val;
			bool flag2 = roleSkillTreeNodeLevel > 0;
			Nullable val3 = val.changeColor;
			val4.SetChangeColor(flag2, ref val3);
		}
		ESkillTreeNodeState? roleSkillTreeNodeState = RoleModel.Instance.GetRoleSkillTreeNodeState(RoleId, SkillNodeId);
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(roleSkillTreeNodeState == ESkillTreeNodeState.Lock);
		}
		UUIItem? item3 = GetItem(3);
		if (item3 != null)
		{
			item3.SetUIActive(roleSkillTreeNodeState != ESkillTreeNodeState.Lock && roleSkillTreeNodeLevel == 0);
		}
	}

	public void RefreshSkillIcon()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		int skillId = SkillId;
		string text = null;
		if (skillId > 0 && SkillConfig.HasValue)
		{
			Skill value = SkillConfig.Value;
			text = value.Icon;
		}
		else
		{
			SkillTree value2 = SkillTreeNodeConfig.Value;
			text = value2.PropertyNodeIcon;
		}
		if (!string.IsNullOrEmpty(text))
		{
			SetSkillIconByPath(text);
		}
	}

	private void SetSkillIconByPath(string iconPath)
	{
		if (UseTexture)
		{
			SetIconByTexture(1, iconPath);
			SetIconByTexture(5, iconPath);
			SetIconByTexture(6, iconPath);
		}
		else
		{
			SetIconBySprite(1, iconPath);
			SetIconBySprite(5, iconPath);
			SetIconBySprite(6, iconPath);
		}
	}

	private void SetIconByTexture(int name, string iconPath)
	{
		UUITexture iconTexture = GetTexture(name);
		if (iconTexture == null)
		{
			return;
		}
		UUIExtendToggleTextureTransition transition = GetUiExtendToggleTextureTransition(7);
		Action<bool> callback = null;
		if (transition != null)
		{
			callback = (bool _) =>
			{
				UUIExtendToggleTextureTransition val = transition;
				if (val != null)
				{
					val.SetAllTransitionStateTexture(((UUITextureBase)iconTexture).GetTexture());
				}
			};
		}
		SetTextureByPath(iconPath, iconTexture, null, callback);
	}

	private void SetIconBySprite(int name, string iconPath)
	{
		UUISprite iconSprite = GetSprite(name);
		if (iconSprite == null)
		{
			return;
		}
		UUIExtendToggleSpriteTransition transition = GetUiExtendToggleSpriteTransition(7);
		Action<bool> callback = null;
		if (transition != null)
		{
			callback = (bool _) =>
			{
				UUIExtendToggleSpriteTransition val = transition;
				if (val != null)
				{
					val.SetAllStateSprite(((UUISpriteBase)iconSprite).GetSprite());
				}
			};
		}
		SetSpriteByPath(iconPath, iconSprite, setSize: false, null, callback);
	}

	public int GetRoleId()
	{
		return RoleId;
	}

	public int GetSkillNodeId()
	{
		return SkillNodeId;
	}

	public int GetSkillId()
	{
		return SkillId;
	}

	public int GetUpgradeSkillId()
	{
		return UpgradeSkillId;
	}

	public Nullable GetSkillTreeNodeConfig()
	{
		return SkillTreeNodeConfig;
	}

	public Nullable GetSkillConfig()
	{
		return SkillConfig;
	}

	public Nullable GetUpgradeSkillConfig()
	{
		return UpgradeSkillConfig;
	}

	public void SetToggleCallBack(Action callBack)
	{
		ToggleCallBack = callBack;
	}

	public void SetToggleState(EToggleState state, bool bFireEvent = false)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState(state, bFireEvent, false, false);
	}

	public UUIItem GetToggleItem()
	{
		return ((ULGUIBehaviour)GetExtendToggle(0)).GetRootComponent();
	}
}
