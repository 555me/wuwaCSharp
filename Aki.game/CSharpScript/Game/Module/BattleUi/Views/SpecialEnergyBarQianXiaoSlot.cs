using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarQianXiaoSlot : SpecialEnergyBarSlot
{
	public enum ESlotState
	{
		Normal,
		Special,
		CoolDown
	}

	private const int START_LOCATION_X = -181;

	private const int END_LOCATION_X = 187;

	private const int GEAR_ROLLBACK_DURATION = 300;

	private const double GLOW_EFFECT_DURATION = 1000.0;

	public UUIItem? PointItem;

	public UUIItem? GearItem;

	public UUIItem? GlowItem;

	public UUISliderComponent? GlowSlider;

	public UCurveFloat? GearRollbackCurve;

	public bool FullEffectEnable;

	private ESlotState State;

	private int GearRollbackTime;

	private double GlowEffectFinishTime;

	private bool CanPlayChangeEffect = true;

	private bool MarkEmpty;

	private bool MarkFull;

	private FVector PointItemLocation;

	private FVector GearItemLocation;

	private float GearItemStartX;

	private float BarPercent;

	protected override void RefreshBarPercent(bool isStart = false)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		float curPercent = PercentMachine.GetCurPercent();
		bool flag = State == ESlotState.Normal && FullEffectEnable && GetKeyEnable();
		SpecialEnergyBarSlotItem specialEnergyBarSlotItem = SlotItemList[0];
		KeyItem?.RefreshKeyEnable(flag, isStart);
		float x = curPercent * 187f + (1f - curPercent) * -181f;
		PointItemLocation.X = x;
		UUIItem? pointItem = PointItem;
		if (pointItem != null)
		{
			pointItem.SetUIRelativeLocation(PointItemLocation);
		}
		bool flag2 = MarkEmpty || MarkFull;
		if (MarkEmpty)
		{
			MarkEmpty = false;
			specialEnergyBarSlotItem.UpdatePercent(0f, fullEffectEnable: false, ignoreUseEffect: true);
		}
		else if (MarkFull)
		{
			MarkFull = false;
			specialEnergyBarSlotItem.UpdatePercent(1f, fullEffectEnable: false, ignoreUseEffect: true);
			specialEnergyBarSlotItem.SetFullEffectVisible(visible: false);
		}
		if (((State != ESlotState.Special) & flag) && CanPlayChangeEffect)
		{
			CanPlayChangeEffect = false;
			specialEnergyBarSlotItem.PlayChangeEffectWithPercent(1f);
		}
		if (State == ESlotState.Special)
		{
			specialEnergyBarSlotItem.UpdatePercentWithFullEffect(curPercent, (curPercent > 0f) ? 1 : 0, isStart);
			GearItemLocation.X = x;
			UUIItem? gearItem = GearItem;
			if (gearItem != null)
			{
				gearItem.SetUIRelativeLocation(GearItemLocation);
			}
		}
		else if (flag)
		{
			specialEnergyBarSlotItem.UpdatePercentWithFullEffect(curPercent, (curPercent > 0f) ? 1 : 0, isStart);
		}
		else if (!flag2)
		{
			specialEnergyBarSlotItem.UpdatePercent(curPercent, fullEffectEnable: false, isStart);
		}
		if (State == ESlotState.Normal && BarPercent == 1f && curPercent == 0f)
		{
			specialEnergyBarSlotItem.PlayUseEffectWithPercent(BarPercent);
		}
		BarPercent = curPercent;
	}

	public override void Tick(float delta)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		base.Tick(delta);
		if (State == ESlotState.CoolDown)
		{
			GearRollbackTime += (int)delta;
			if (GearRollbackTime >= 300)
			{
				GearItemLocation.X = 187f;
				UUIItem? gearItem = GearItem;
				if (gearItem != null)
				{
					gearItem.SetUIRelativeLocation(GearItemLocation);
				}
				SetState(ESlotState.Normal);
			}
			else if (GearRollbackCurve != null)
			{
				float floatValue = GearRollbackCurve.GetFloatValue((float)GearRollbackTime * (float)TimeUtil.Instance.Millisecond);
				GearItemLocation.X = floatValue * 187f + (1f - floatValue) * GearItemStartX;
				UUIItem? gearItem2 = GearItem;
				if (gearItem2 != null)
				{
					gearItem2.SetUIRelativeLocation(GearItemLocation);
				}
			}
		}
		if (GlowEffectFinishTime > 0.0 && GlowEffectFinishTime <= Time.Instance.Now)
		{
			UUIItem? glowItem = GlowItem;
			if (glowItem != null)
			{
				glowItem.SetUIActive(false);
			}
			GlowEffectFinishTime = 0.0;
		}
	}

	public void SetState(ESlotState state)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (State == state)
		{
			return;
		}
		State = state;
		switch (state)
		{
		case ESlotState.Normal:
			CanPlayChangeEffect = true;
			return;
		case ESlotState.Special:
		{
			GearItemLocation.X = 187f;
			UUIItem? gearItem = GearItem;
			if (gearItem != null)
			{
				gearItem.SetUIRelativeLocation(GearItemLocation);
			}
			UUIItem? glowItem = GlowItem;
			if (glowItem != null)
			{
				glowItem.SetUIActive(false);
			}
			MarkEmpty = true;
			RefreshBarPercent();
			return;
		}
		}
		float curPercent = PercentMachine.GetCurPercent();
		if (curPercent > 0f)
		{
			UUISliderComponent? glowSlider = GlowSlider;
			if (glowSlider != null)
			{
				glowSlider.SetValue(curPercent, true);
			}
			UUIItem? glowItem2 = GlowItem;
			if (glowItem2 != null)
			{
				glowItem2.SetUIActive(true);
			}
		}
		GearRollbackTime = 0;
		GearItemStartX = ((USceneComponent)GearItem).RelativeLocation.X;
		GlowEffectFinishTime = 1000.0 + Time.Instance.Now;
		CanPlayChangeEffect = true;
	}

	public void SetFullEffectEnable(bool enable)
	{
		if (FullEffectEnable != enable)
		{
			FullEffectEnable = enable;
			if (!enable && State != ESlotState.CoolDown && GetKeyEnable())
			{
				MarkFull = true;
			}
			RefreshBarPercent();
		}
	}

	public void SetPointItem(UUIItem pointItem)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		PointItem = pointItem;
		PointItemLocation = ((USceneComponent)pointItem).RelativeLocation;
	}

	public void SetGearItem(UUIItem gearItem)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		GearItem = gearItem;
		GearItemLocation = ((USceneComponent)gearItem).RelativeLocation;
	}

	public void SetGearRollbackCurve(UCurveFloat curve)
	{
		GearRollbackCurve = curve;
	}

	public void StopCoolDownState()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (State == ESlotState.CoolDown)
		{
			GearItemLocation.X = 187f;
			UUIItem? gearItem = GearItem;
			if (gearItem != null)
			{
				gearItem.SetUIRelativeLocation(GearItemLocation);
			}
			SetState(ESlotState.Normal);
		}
		if (GlowEffectFinishTime > 0.0)
		{
			GlowEffectFinishTime = 0.0;
			UUIItem? glowItem = GlowItem;
			if (glowItem != null)
			{
				glowItem.SetUIActive(false);
			}
		}
	}

	public bool IsInSlotState(ESlotState state)
	{
		return State == state;
	}
}
