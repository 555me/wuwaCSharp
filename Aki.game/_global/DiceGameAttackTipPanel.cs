using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameAttackTipPanel : UiPanelBase
{
	private const float ScreenHeightOffset = 20f;

	private UUIText? DamageText;

	private DiceGameDiceViewComponent? DiceView;

	private DiceGameDiceDataComponent? DiceData;

	protected override void OnStart()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? val = DiceGameUtil.FindUIItem(RootItem, "TxtNum");
		object obj;
		if (val == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)val).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIText.StaticClass())) : null);
		}
		DamageText = (UUIText?)((obj is UUIText) ? obj : null);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAnchorAlign((UIAnchorHorizontalAlign)2, (UIAnchorVerticalAlign)2);
		}
		UUIItem? rootItem2 = RootItem;
		if (rootItem2 != null)
		{
			rootItem2.SetPivot(new FVector2D(0.5f, 0.5f));
		}
	}

	internal DiceGameDiceDataComponent? GetDiceData()
	{
		return DiceData;
	}

	internal void Bind(DiceGameDiceViewComponent diceView, DiceGameDiceDataComponent diceData)
	{
		if (DiceView != diceView || DiceData != diceData)
		{
			Unbind();
			DiceView = diceView;
			DiceData = diceData;
			diceView.BindAttackTip(this);
		}
	}

	internal void Unbind()
	{
		DiceView?.UnbindAttackTip(this);
		DiceView = null;
		DiceData = null;
		UUIText? damageText = DamageText;
		if (damageText != null)
		{
			damageText.SetText(string.Empty, true);
		}
		SetUiActive(visibility: false);
	}

	internal void Refresh(bool selected)
	{
		if (!selected || DiceData == null || DiceData.PreviewDamage <= 0)
		{
			SetUiActive(visibility: false);
			return;
		}
		UUIText? damageText = DamageText;
		if (damageText != null)
		{
			damageText.SetText(DiceData.PreviewDamage.ToString(), true);
		}
		SetUiActive(visibility: true);
	}

	internal void SetScreenPosition(FVector2D screenPosition, UUIItem canvasRoot)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		DiceGameDieLabel.PlaceAtScreenPosition(GetRootItem(), screenPosition, canvasRoot, 20f);
	}

	protected override void OnBeforeDestroy()
	{
		DamageText = null;
		Unbind();
	}
}
