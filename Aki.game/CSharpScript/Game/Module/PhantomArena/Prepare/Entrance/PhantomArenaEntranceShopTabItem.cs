using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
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
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		EUiTabViewName tabViewName = data.GetTabViewName();
		if (PhantomArenaDefine.phantomArenaEntranceShopTabIconMap.TryGetValue(tabViewName, out string[] value))
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(value[0]);
			string resourcePath2 = UiResourceConfig.Instance.GetResourcePath(value[1]);
			UUIExtendToggleSpriteTransition uiExtendToggleSpriteTransition = GetUiExtendToggleSpriteTransition(2);
			if (uiExtendToggleSpriteTransition != null)
			{
				SetExtendToggleSpriteTransitionByStateList(resourcePath, uiExtendToggleSpriteTransition, new EToggleTransitionState[3]
				{
					default,
					(EToggleTransitionState)1,
					(EToggleTransitionState)2
				});
				EToggleTransitionState[] array = new EToggleTransitionState[3];
				RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E._2848698AA4B3431E3DB06C343CA2CB0455F8AAF16C85CDD828C92DDF7DC134F8));
				SetExtendToggleSpriteTransitionByStateList(resourcePath2, uiExtendToggleSpriteTransition, array);
			}
		}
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
