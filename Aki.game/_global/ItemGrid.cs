using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ItemGrid(AActor? commonItemActor = null, ItemGridAbstract? source = null, EUiViewName? belongView = null) : ItemGridAbstract(commonItemActor, source, belongView), IItemGrid
{
	private enum EComponent
	{
		SpriteQuality,
		TextureIcon,
		TextDown,
		TextPanel,
		ToggleClick,
		NewItem,
		RedPointItem,
		CdPanel,
		CdBar,
		CdText,
		DarkSprite,
		LockSprite
	}

	private Action<int, CSharpScript.Game.Module.Inventory.ItemConfig>? ToggleClickCall;

	private Action<EToggleState>? ToggleClickStateCall;

	private ERedDotName? CurrentRedDotEventName;

	private int CurrentRedDotUid;

	public bool IsItemGrid { get; } = true;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIExtendToggle)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUISprite)),
			(9, typeof(UUIText)),
			(10, typeof(UUISprite)),
			(11, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (4, new Action<EToggleState>(ClickToggle)) };
	}

	private void ClickToggle(EToggleState toggleState)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (ToggleClickCall != null || ToggleClickStateCall != null)
		{
			EToggleState toggleState2 = GetClickToggle().ToggleState;
			ToggleClickCall?.Invoke(GetItemId(), GetItemConfig());
			ToggleClickStateCall?.Invoke(toggleState2);
		}
		else
		{
			ItemController.Instance.OpenItemTipsByItemId(GetItemId());
		}
	}

	public UUIExtendToggle? GetClickToggle()
	{
		return GetExtendToggle(4);
	}

	public UUIText? GetDownText()
	{
		return GetText(2);
	}

	public void RefreshQualitySprite()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		QualityInfo value = ConfigQualityInfoById.GetConfig(GetItemConfig().QualityId, true).Value;
		string backgroundSprite = value.BackgroundSprite;
		SetSpriteByPath(backgroundSprite, GetSprite(0), setSize: false, GetBelongView());
	}

	public void RefreshTextureByPath(string path)
	{
		SetTextureByPath(path, GetTexture(1), GetBelongView());
	}

	public void RefreshTextureIcon()
	{
		SetTextureByPath(GetItemConfig().Icon, GetTexture(1), GetBelongView());
	}

	public void RefreshTextDown(bool showState, string text)
	{
		GetItem(3).SetUIActive(showState);
		if (showState)
		{
			GetText(2).SetText(text, true);
		}
	}

	public void RefreshTextDownByTextId(bool showState, string textId, params object[] args)
	{
		GetItem(3).SetUIActive(showState);
		if (showState)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), textId, args);
		}
	}

	public void SetToggleClickEvent(Action<int, CSharpScript.Game.Module.Inventory.ItemConfig> call)
	{
		ToggleClickCall = call;
	}

	public void RefreshNewItem(bool state)
	{
		GetItem(5).SetUIActive(state);
	}

	public void SetToggleClickStateEvent(Action<EToggleState> call)
	{
		ToggleClickStateCall = call;
	}

	public void BindRedPointWithKeyAndId(ERedDotName name, int uid)
	{
		ClearCurrentRedDot();
		CurrentRedDotEventName = name;
		CurrentRedDotUid = uid;
		RedDotController.Instance.BindRedDot(name, GetItem(6), null, uid);
	}

	private void ClearCurrentRedDot()
	{
		if (CurrentRedDotEventName.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(CurrentRedDotEventName.Value, GetItem(6), CurrentRedDotUid);
		}
	}

	public void RefreshCdPanel(bool showState, float cdFillAmount, string cdText)
	{
		GetItem(7).SetUIActive(showState);
		if (showState)
		{
			GetSprite(8).SetFillAmount(cdFillAmount);
			GetText(9).SetText(cdText, true);
		}
	}

	public void RefreshDarkSprite(bool showState)
	{
		((UUIItem)GetSprite(10)).SetUIActive(showState);
	}

	public void RefreshLockSprite(bool showState)
	{
		((UUIItem)GetSprite(11)).SetUIActive(showState);
	}

	protected override void OnBeforeDestroy()
	{
		ClearCurrentRedDot();
	}
}
