using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Coop;

public class CoopEntryRoleItem : UiPanelBase
{
	private CoopRoleData? Data;

	public Action<CoopRoleData>? SelectCallback;

	public Action<CoopRoleData>? PointerEnterCallback;

	public Action? PointerExitCallback;

	private readonly CoopActivityData? ActivityData;

	public CoopEntryRoleItem(CoopActivityData activityData)
	{
		ActivityData = activityData;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText)),
			(8, typeof(UUISprite)),
			(9, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickBtn)) };
	}

	protected override void OnStart()
	{
		UUIButtonComponent? button = GetButton(0);
		button.OnPointEnterCallBack.Bind((Action)OnPointerEnter);
		button.OnPointExitCallBack.Bind((Action)OnPointerExit);
	}

	protected override void OnBeforeDestroy()
	{
		UUIButtonComponent? button = GetButton(0);
		((FScriptDelegate)button.OnPointEnterCallBack).Unbind();
		((FScriptDelegate)button.OnPointExitCallBack).Unbind();
	}

	public void Refresh(CoopRoleData data, bool isSelected, int gridIndex)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Nullable coopRoleConfigByRoleId = CoopConfig.Instance.GetCoopRoleConfigByRoleId(data.RoleId);
		SetTextureByPath(data.IconPath, GetTexture(2));
		object obj;
		CoopRole val;
		if (!coopRoleConfigByRoleId.HasValue)
		{
			obj = null;
		}
		else
		{
			val = coopRoleConfigByRoleId.GetValueOrDefault();
			obj = val.RoleName;
		}
		if (obj != null)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(6);
			val = coopRoleConfigByRoleId.Value;
			instance.SetLocalTextNew(text, val.RoleName);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(7), "Coop_Role_Number", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { data.CurRoleLevel, data.MaxCoopLevel }));
		GetItem(1).SetUIActive(data.IsUnLock);
		GetItem(5).SetUIActive(data.IsUnLock);
		GetItem(4).SetUIActive(!data.IsUnLock);
		GetItem(3).SetUIActive(data.IsMaxLevel);
		bool flag = ActivityData.IsRoleHasRedDot(data.RoleId);
		((UUIItem)GetSprite(8)).SetUIActive(data.IsMaxLevel && !flag);
		GetItem(9).SetUIActive(flag);
	}

	private void OnClickBtn()
	{
		SelectCallback?.Invoke(Data);
	}

	private void OnPointerEnter()
	{
		CoopRoleData? data = Data;
		if (data != null && data.IsUnLock)
		{
			PointerEnterCallback?.Invoke(Data);
		}
	}

	private void OnPointerExit()
	{
		PointerExitCallback?.Invoke();
	}
}
