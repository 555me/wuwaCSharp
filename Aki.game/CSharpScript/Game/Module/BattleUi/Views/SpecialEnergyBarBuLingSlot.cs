using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarBuLingSlot : SpecialEnergyBarSlot
{
	private bool LeftState;

	private bool RightState;

	protected override void OnStart()
	{
		OverrideColor = false;
		if (!string.IsNullOrEmpty(Config?.EffectColor))
		{
			SetColor(0, Config.EffectColor, Config.PointColor);
			SetColor(1, Config.OtherEffectColorList[0], Config.PointColorList[1]);
		}
		base.OnStart();
	}

	private void SetColor(int index, string effectColorStr, string pointColorStr)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		FColor color = FColor.FromHex(effectColorStr);
		FLinearColor color2 = new FLinearColor(ref color);
		FColor color3 = FColor.FromHex(pointColorStr);
		SlotItemList[index].SetBarColor(in color);
		SlotItemList[index].SetPointColor(in color3);
		SlotItemList[index].SetFullEffectColor(in color2);
	}

	public void SetState(bool leftState, bool rightState)
	{
		LeftState = leftState;
		RightState = rightState;
		RefreshBarPercent();
	}

	protected override void RefreshBarPercent(bool isStart = false)
	{
		bool enable = LeftState && RightState;
		SlotItemList[0].UpdatePercent(LeftState ? 1f : 0f, fullEffectEnable: false);
		SlotItemList[1].UpdatePercent(RightState ? 1f : 0f, fullEffectEnable: false);
		KeyItem?.RefreshKeyEnable(enable, isStart);
	}
}
