using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FurnitureScrollItem : GridProxyAbstract<FurnitureScrollItemData>
{
	private FurnitureScrollItemData? Data;

	public Action<int>? OnItemSelectedDelegate;

	public Action<int>? OnItemUnSelectedDelegate;

	public Func<int, bool>? CanToggleChangedDelegate;

	public Action<int>? OnPointUpCallBackDelegate;

	public Action<int>? OnPointerEnterDelegate;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUITexture)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleStateChange)) };
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		extendToggle.CanExecuteChange.Bind((Func<bool>)CanExecuteChangeInternal);
		extendToggle.OnPointUpCallBack.Bind((Action<EToggleState>)OnPointUpCallBackInternal);
		extendToggle.OnPointEnterCallBack.Bind((Action<EToggleState>)OnPointerEnterInternal);
	}

	public override void Refresh(FurnitureScrollItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		RefreshItemToggle(bToEndFrame: true);
		RefreshCheckItem();
		RefreshFurnitureIcon();
		RefreshCount();
		RefreshAtmosphere();
		RefreshLock();
		RefreshBan();
		RefreshRoleIcon();
		RefreshRedDot();
		RefreshQuality();
	}

	public void RefreshItemToggle(bool bToEndFrame = false)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		FurnitureScrollItemData? data = Data;
		EToggleState val = (EToggleState)((data != null && data.IsSelected) ? 1 : 0);
		GetExtendToggle(0).SetToggleStateForce(val, false, false, bToEndFrame);
	}

	public void RefreshCheckItem()
	{
		bool uIActive = Data?.IsCheck ?? false;
		GetItem(4).SetUIActive(uIActive);
	}

	public void RefreshFurnitureIcon()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = Data?.FurnitureConfig;
		object obj;
		if (!val.HasValue)
		{
			obj = null;
		}
		else
		{
			Furniture valueOrDefault = val.GetValueOrDefault();
			obj = valueOrDefault.Icon;
		}
		if (obj == null)
		{
			obj = "";
		}
		SetTextureByPath((string)obj, GetTexture(2));
	}

	public void RefreshCount()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Data?.IsLock ?? false;
		int value = Data?.LeftCount ?? 0;
		FurnitureScrollItemData? data = Data;
		int num;
		if (data == null)
		{
			num = 0;
		}
		else
		{
			Furniture furnitureConfig = data.FurnitureConfig;
			num = furnitureConfig.LimitCount;
		}
		int num2 = num;
		GetItem(6).SetUIActive(!flag && num2 > 0);
		if (!flag)
		{
			GetText(7).SetText($"{value}/{num2}", true);
		}
	}

	public void RefreshBan()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		FurnitureScrollItemData? data = Data;
		int num;
		if (data == null)
		{
			num = 0;
		}
		else
		{
			Furniture furnitureConfig = data.FurnitureConfig;
			num = furnitureConfig.LimitCount;
		}
		int num2 = num;
		int num3 = Data?.LeftCount ?? 0;
		bool flag = Data?.IsLock ?? false;
		bool flag2 = Data?.IsSelected ?? false;
		GetItem(3).SetUIActive(!flag && !flag2 && num2 > 0 && num3 <= 0);
	}

	public void RefreshRoleIcon()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = Data?.FurnitureConfig;
		int num;
		Furniture valueOrDefault;
		if (!val.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = val.GetValueOrDefault();
			num = ((valueOrDefault.SourceType == 2) ? 1 : 0);
		}
		bool flag = (byte)num != 0;
		GetItem(12).SetUIActive(flag);
		if (flag)
		{
			object obj;
			if (!val.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = val.GetValueOrDefault();
				obj = valueOrDefault.RoleIconPath;
			}
			if (obj == null)
			{
				obj = "";
			}
			SetTextureShowUntilLoaded((string)obj, GetTexture(5));
		}
	}

	public void RefreshAtmosphere()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = Data?.FurnitureConfig;
		UUIText? text = GetText(9);
		object obj;
		if (!val.HasValue)
		{
			obj = null;
		}
		else
		{
			Furniture valueOrDefault = val.GetValueOrDefault();
			obj = valueOrDefault.Atmosphere.ToString();
		}
		if (obj == null)
		{
			obj = "";
		}
		text.SetText((string)obj, true);
	}

	public void RefreshLock()
	{
		GetItem(10).SetUIActive(Data?.IsLock ?? false);
	}

	public void RefreshRedDot()
	{
		GetItem(11).SetUIActive(Data?.RedDotShowState ?? false);
	}

	public void RefreshQuality()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		FurnitureScrollItemData? data = Data;
		int num;
		if (data == null)
		{
			num = 0;
		}
		else
		{
			Furniture furnitureConfig = data.FurnitureConfig;
			num = furnitureConfig.QualityId;
		}
		int qualityId = num;
		Nullable furnitureQualityConfig = FurnitureConfig.Instance.GetFurnitureQualityConfig(qualityId);
		object obj;
		if (!furnitureQualityConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			FurnitureQualityConfig valueOrDefault = furnitureQualityConfig.GetValueOrDefault();
			obj = valueOrDefault.ScrollItemColor;
		}
		if (obj == null)
		{
			obj = "";
		}
		FColor color = FColor.FromHex((string)obj);
		((UUIItem)GetSprite(1)).SetColor(color);
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnItemSelectedDelegate?.Invoke(GridIndex);
		}
		else
		{
			OnItemUnSelectedDelegate?.Invoke(GridIndex);
		}
	}

	private bool CanExecuteChangeInternal()
	{
		if (CanToggleChangedDelegate != null)
		{
			return CanToggleChangedDelegate(GridIndex);
		}
		return true;
	}

	private void OnPointUpCallBackInternal(EToggleState _)
	{
		OnPointUpCallBackDelegate?.Invoke(GridIndex);
	}

	private void OnPointerEnterInternal(EToggleState _)
	{
		OnPointerEnterDelegate?.Invoke(GridIndex);
	}
}
