using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class PhantomArenaEntranceShopTabItem : CommonTabItemBase
{
	private class ETabItem
	{
		public const int Toggle = 0;

		public const int TxtName = 1;

		public const int Icon = 2;

		public const int RedDot = 3;
	}

	private Action? OnUndeterminedClick;

	protected ERedDotName? RedDotName;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIExtendToggleSpriteTransition)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(ToggleClick)) };
	}

	protected override void OnStart()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
		Action action = () =>
		{
			OnUndeterminedClick?.Invoke();
		};
		GetExtendToggle(0).OnUndeterminedClicked.Add(action);
		GetItem(3).SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		UnBindRedDot();
	}

	protected override void OnRefresh(CommonTabItemData data, bool isSelected, int gridIndex)
	{
		PhantomArenaEntranceShopTabData phantomArenaEntranceShopTabData = data.Data as PhantomArenaEntranceShopTabData;
		UpdateIcon(phantomArenaEntranceShopTabData);
		UpdateTabTitle(phantomArenaEntranceShopTabData.GetRealTitle());
		UnBindRedDot();
		if (data.RedDotName.HasValue)
		{
			BindRedDot(data.RedDotName.Value, data.RedDotUid.Value);
		}
	}

	private void ToggleClick(EToggleState toggleState)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		if ((int)GetExtendToggle(0).GetToggleState() == 1)
		{
			SelectedCallBack(GridIndex);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		SelectedCallBack(GridIndex);
	}

	protected override void OnUpdateTabIcon(string iconPath)
	{
	}

	protected void UpdateIcon(PhantomArenaEntranceShopTabData data)
	{
		EUiTabViewName tabViewName = data.GetTabViewName();
		if (!PhantomArenaDefine.phantomArenaEntranceShopTabIconMap.TryGetValue(tabViewName, out string[] value))
		{
			return;
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(value[0]);
		string resourcePath2 = UiResourceConfig.Instance.GetResourcePath(value[1]);
		ResourceSystem.Instance.LoadAsync<ULGUISpriteData_BaseObject>(resourcePath, (Action<ULGUISpriteData_BaseObject, string>)((ULGUISpriteData_BaseObject? sprite, string _) =>
		{
			if (sprite != null)
			{
				UUIExtendToggleSpriteTransition? uiExtendToggleSpriteTransition = GetUiExtendToggleSpriteTransition(2);
				if (uiExtendToggleSpriteTransition != null)
				{
					uiExtendToggleSpriteTransition.SetStateSprite((EToggleTransitionState)0, sprite, false);
				}
				UUIExtendToggleSpriteTransition? uiExtendToggleSpriteTransition2 = GetUiExtendToggleSpriteTransition(2);
				if (uiExtendToggleSpriteTransition2 != null)
				{
					uiExtendToggleSpriteTransition2.SetStateSprite((EToggleTransitionState)1, sprite, false);
				}
				UUIExtendToggleSpriteTransition? uiExtendToggleSpriteTransition3 = GetUiExtendToggleSpriteTransition(2);
				if (uiExtendToggleSpriteTransition3 != null)
				{
					uiExtendToggleSpriteTransition3.SetStateSprite((EToggleTransitionState)2, sprite, false);
				}
			}
		}), (EResourceLoadPriority)100, MemoryTag);
		ResourceSystem.Instance.LoadAsync<ULGUISpriteData_BaseObject>(resourcePath2, (Action<ULGUISpriteData_BaseObject, string>)((ULGUISpriteData_BaseObject? sprite, string _) =>
		{
			if (sprite != null)
			{
				UUIExtendToggleSpriteTransition? uiExtendToggleSpriteTransition = GetUiExtendToggleSpriteTransition(2);
				if (uiExtendToggleSpriteTransition != null)
				{
					uiExtendToggleSpriteTransition.SetStateSprite((EToggleTransitionState)3, sprite, false);
				}
				UUIExtendToggleSpriteTransition? uiExtendToggleSpriteTransition2 = GetUiExtendToggleSpriteTransition(2);
				if (uiExtendToggleSpriteTransition2 != null)
				{
					uiExtendToggleSpriteTransition2.SetStateSprite((EToggleTransitionState)4, sprite, false);
				}
				UUIExtendToggleSpriteTransition? uiExtendToggleSpriteTransition3 = GetUiExtendToggleSpriteTransition(2);
				if (uiExtendToggleSpriteTransition3 != null)
				{
					uiExtendToggleSpriteTransition3.SetStateSprite((EToggleTransitionState)5, sprite, false);
				}
			}
		}), (EResourceLoadPriority)100, MemoryTag);
	}

	protected void UpdateTabTitle(string titleId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), titleId);
	}

	public void SetToggleStateForce(EToggleState state, bool bFire)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleStateForce(state, bFire, false, false);
	}

	public void SetCanClickWhenDisable(bool state)
	{
		((UUISelectableComponent)GetExtendToggle(0)).SetCanClickWhenDisable(state);
	}

	public void SetOnUndeterminedClick(Action call)
	{
		OnUndeterminedClick = call;
	}

	protected override void OnSetToggleState(EToggleState state, bool bFire)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState(state, bFire, false, false);
	}

	protected override UUIExtendToggle GetTabToggle()
	{
		return GetExtendToggle(0);
	}

	public void BindRedDot(ERedDotName redDotName, int uId = 0)
	{
		RedDotName = redDotName;
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.BindRedDot(redDotName, GetItem(3), null, uId);
		}
	}

	public void UnBindRedDot()
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindRedDot(RedDotName.Value);
			RedDotName = null;
		}
	}

	protected void UnBindGivenUid(int uid = 0)
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(RedDotName.Value, GetItem(3), uid);
			RedDotName = null;
		}
	}

	public void SetRedDotState(bool bVisible)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(bVisible);
		}
	}

	public UUISprite GetIconSprite()
	{
		return GetSprite(2);
	}

	protected override void OnClear()
	{
		UnBindRedDot();
	}
}
