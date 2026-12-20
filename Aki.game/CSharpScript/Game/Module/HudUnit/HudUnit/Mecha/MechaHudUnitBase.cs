using System;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;

namespace CSharpScript.Game.Module.HudUnit.HudUnit.Mecha;

public class MechaHudUnitBase : HudUnitBase
{
	protected bool TargetVisible;

	protected NormalMechaHudUnitData? Data;

	protected bool DataDirty;

	public void InitData(NormalMechaHudUnitData data, MechaHudUnitDataBase? customData)
	{
		Data = data;
		OnInitData(customData);
		RefreshAll(force: true);
	}

	protected virtual void OnInitData(MechaHudUnitDataBase? customData)
	{
	}

	protected void RefreshAll(bool force = false)
	{
		OnRefreshAll(force);
		DataDirty = false;
		RefreshVisible();
	}

	protected virtual void OnRefreshAll(bool force = false)
	{
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		if (DataDirty)
		{
			RefreshAll();
		}
	}

	public void MarkDataDirty()
	{
		DataDirty = true;
	}

	public void RefreshVisible()
	{
		OnRefreshVisible();
		SetVisible(TargetVisible);
	}

	public virtual void OnRefreshVisible()
	{
		TargetVisible = false;
	}

	public override void SetActive(bool visibility)
	{
		if (!visibility || TargetVisible)
		{
			base.SetActive(visibility);
		}
	}

	protected Nullable GetConfig()
	{
		NormalMechaHudUnitData? data = Data;
		if (data != null)
		{
			_ = data.RoleId;
			if (0 == 0 && Data.RoleId != 0)
			{
				return ConfigMechaHudConfigById.GetConfig(RoleConfig.Instance.GetBaseRoleId(Data.RoleId), true);
			}
		}
		return null;
	}
}
