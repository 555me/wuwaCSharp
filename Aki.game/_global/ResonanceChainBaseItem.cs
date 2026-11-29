using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ResonanceChainBaseItem : UiPanelBase
{
	public enum EResonanceChainItemCom
	{
		Toggle,
		MaxActivateItem,
		DeActivateItem,
		ActivateItem,
		DeActivateIconTexture,
		RedDot,
		ActivateIconTexture
	}

	protected int ResonanceId;

	protected int RoleId;

	protected bool IsActivate;

	private bool IsSelect;

	private Action<int>? ToggleCallBack;

	private LevelSequencePlayer? SequencePlayer;

	protected Nullable LoadPromise;

	protected virtual string? ActivateSequenceName => null;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUITexture)),
			(5, typeof(UUIItem)),
			(6, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnItemClick)) };
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
	}

	public void Update(int roleId, int resonanceId, bool isActivate)
	{
		ResonanceId = resonanceId;
		RoleId = roleId;
		IsActivate = isActivate;
		Refresh();
	}

	public void Refresh()
	{
		RefreshToggleState();
		RefreshIcon();
		RefreshActivateItem();
		RefreshRedDot();
	}

	public void ShowItem()
	{
		SetUiActive(visibility: true);
		PlayStartSequence();
	}

	public UUIItem GetUiItemForGuide()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		UActorComponent obj = ((extendToggle != null) ? ((UActorComponent)extendToggle).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
		return (UUIItem)(object)((obj is UUIItem) ? obj : null);
	}

	private void OnItemClick(EToggleState toggleState)
	{
		if (ToggleCallBack != null)
		{
			ToggleCallBack(ResonanceId);
		}
	}

	public void BindToggleCallBack(Action<int> callBack)
	{
		ToggleCallBack = callBack;
	}

	public void RefreshToggleState(bool force = false)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(IsSelect ? 1 : 0);
		if (force)
		{
			GetExtendToggle(0).SetToggleStateForce(val, false, false, false);
		}
		else
		{
			GetExtendToggle(0).SetToggleState(val, false, false, false);
		}
	}

	public void SetSelectState(bool isSelect)
	{
		IsSelect = isSelect;
	}

	private void RefreshIcon()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleResonanceById = RoleResonanceConfig.Instance.GetRoleResonanceById(ResonanceId);
		UUITexture texture = GetTexture(6);
		UUITexture texture2 = GetTexture(4);
		if (roleResonanceById.HasValue)
		{
			ResonantChain value = roleResonanceById.Value;
			if (!StringUtils.IsBlank(value.NodeIcon))
			{
				value = roleResonanceById.Value;
				SetTextureByPath(value.NodeIcon, texture2);
				value = roleResonanceById.Value;
				SetTextureByPath(value.NodeIcon, texture);
			}
		}
		((UUIItem)texture2).SetUIActive(!IsActivate);
		((UUIItem)texture).SetUIActive(IsActivate);
	}

	private void RefreshActivateItem()
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(!IsActivate);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(IsActivate);
		}
	}

	public void RefreshMaxActivateItem(bool isAllActive)
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(isAllActive);
		}
	}

	public void RefreshRedDot()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleResonanceById = RoleResonanceConfig.Instance.GetRoleResonanceById(ResonanceId);
		RoleModel instance = RoleModel.Instance;
		int roleId = RoleId;
		ResonantChain value = roleResonanceById.Value;
		bool uIActive = instance.RedDotResonanceTabHoleCondition(roleId, value.GroupIndex);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	public int GetResonanceId()
	{
		return ResonanceId;
	}

	public UUIItem? GetRedDotItem()
	{
		return GetItem(5);
	}

	public void PlayActivateSequence()
	{
		SequencePlayer.PlayLevelSequenceByName("Unlock");
	}

	private void PlayStartSequence()
	{
		if (IsActivate)
		{
			SequencePlayer.PlayOrReplaySequenceByName("ActiveSet");
		}
		else
		{
			SequencePlayer.PlayOrReplaySequenceByName("LockSet");
		}
	}
}
