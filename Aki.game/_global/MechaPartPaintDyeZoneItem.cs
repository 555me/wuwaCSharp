using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MechaPartPaintDyeZoneItem : GridProxyAbstract<MechaPartPaintDyeZoneItemData>
{
	private enum EComponent
	{
		DyeZoneText,
		DyeColorLayout,
		DyeColorItem,
		NotSupportButton,
		NavigationItem,
		DyeZoneSprite,
		HoverButton
	}

	private int ZoneId;

	private GenericLayout<MechaPartPaintDyeColorItem, MechaPartPaintDyeColorItemData>? DyeColorLayout;

	private Action<MechaPartPaintDyeColorItemData>? DyeColorClickCallback;

	private Action<MechaPartPaintDyeColorItemData>? BannedClickCallback;

	private Action<int>? ZoneHoverCallback;

	private Action<int>? ZoneUnhoverCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIGridLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIButtonComponent))
		};
	}

	protected override void OnStart()
	{
		UUIGridLayout? gridLayout = GetGridLayout(1);
		Func<MechaPartPaintDyeColorItem> gridProxyCreateFunction = CreateDyeColorItem;
		UUIItem? item = GetItem(2);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		DyeColorLayout = new GenericLayout<MechaPartPaintDyeColorItem, MechaPartPaintDyeColorItemData>((UUILayoutBase)(object)gridLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null));
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			button.OnPointEnterCallBack.Bind((Action)OnPointEnter);
		}
		if (button != null)
		{
			button.OnPointExitCallBack.Bind((Action)OnPointExit);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((FScriptDelegate)button.OnPointEnterCallBack).Unbind();
		}
		if (button != null)
		{
			((FScriptDelegate)button.OnPointExitCallBack).Unbind();
		}
		DyeColorLayout = null;
		DyeColorClickCallback = null;
		BannedClickCallback = null;
		ZoneHoverCallback = null;
		ZoneUnhoverCallback = null;
	}

	public void SetDyeColorClickCallback(Action<MechaPartPaintDyeColorItemData> callback)
	{
		DyeColorClickCallback = callback;
	}

	public void SetBannedClickCallback(Action<MechaPartPaintDyeColorItemData> callback)
	{
		BannedClickCallback = callback;
	}

	public void SetZoneHoverCallback(Action<int> hoverCallback, Action<int> unhoverCallback)
	{
		ZoneHoverCallback = hoverCallback;
		ZoneUnhoverCallback = unhoverCallback;
	}

	public TsUiNavigationBehaviorListener? GetNavigationListener()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		AActor? rootActor = GetRootActor();
		return ((rootActor != null) ? rootActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) : null) as TsUiNavigationBehaviorListener;
	}

	public override void Refresh(MechaPartPaintDyeZoneItemData data, bool isSelected, int gridIndex)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		ZoneId = data.ZoneId;
		Nullable dyeZoneConfig = MechaSystemConfig.Instance.GetDyeZoneConfig(data.ZoneId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		object obj;
		MechaDyeZone valueOrDefault;
		if (!dyeZoneConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = dyeZoneConfig.GetValueOrDefault();
			obj = valueOrDefault.Name;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		instance.SetLocalTextNew(text, (string?)obj);
		object path;
		if (!dyeZoneConfig.HasValue)
		{
			path = null;
		}
		else
		{
			valueOrDefault = dyeZoneConfig.GetValueOrDefault();
			path = valueOrDefault.Icon;
		}
		TrySetSpriteByPath((string?)path, GetSprite(5), setSize: false);
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(!data.SupportDye);
			}
		}
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(data.SupportDye);
		}
		if (DyeColorLayout != null && !DyeColorLayout.IsLock && IsSameColorDataList(DyeColorLayout.GetDatas(), data.Colors))
		{
			DyeColorLayout.RefreshWithoutDataSync();
		}
		else
		{
			DyeColorLayout?.RefreshByData(data.Colors);
		}
	}

	private static bool IsSameColorDataList(IReadOnlyList<MechaPartPaintDyeColorItemData> curColors, List<MechaPartPaintDyeColorItemData> colors)
	{
		if (curColors.Count != colors.Count)
		{
			return false;
		}
		for (int i = 0; i < colors.Count; i++)
		{
			if (curColors[i] != colors[i])
			{
				return false;
			}
		}
		return true;
	}

	private MechaPartPaintDyeColorItem CreateDyeColorItem()
	{
		MechaPartPaintDyeColorItem mechaPartPaintDyeColorItem = new MechaPartPaintDyeColorItem();
		mechaPartPaintDyeColorItem.SetClickCallback(OnClickDyeColor);
		mechaPartPaintDyeColorItem.SetBannedClickCallback(OnBannedClickDyeColor);
		return mechaPartPaintDyeColorItem;
	}

	private void OnClickDyeColor(MechaPartPaintDyeColorItemData data)
	{
		DyeColorClickCallback?.Invoke(data);
	}

	private void OnBannedClickDyeColor(MechaPartPaintDyeColorItemData data)
	{
		BannedClickCallback?.Invoke(data);
	}

	private void OnPointEnter()
	{
		ZoneHoverCallback?.Invoke(ZoneId);
	}

	private void OnPointExit()
	{
		ZoneUnhoverCallback?.Invoke(ZoneId);
	}
}
