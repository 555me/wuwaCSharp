using System;
using Aki.Protocol;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarJiaBeiLiNaSlot : SpecialEnergyBarSlot
{
	protected SpecialEnergyBarPercentMachine RedPercentMachine = new SpecialEnergyBarPercentMachine();

	private bool LastKeyEnable;

	public Action<int, float>? PercentCallback;

	protected override void OnInitData()
	{
		base.OnInitData();
		RedPercentMachine.Init(GetRedTargetAttributePercent());
	}

	protected float GetRedTargetAttributePercent()
	{
		float currentValue = AttributeComponent.GetCurrentValue((EAttributeType)64);
		float currentValue2 = AttributeComponent.GetCurrentValue((EAttributeType)63);
		float result = 0f;
		if (currentValue2 > 0f)
		{
			result = currentValue / currentValue2;
		}
		return result;
	}

	protected override void OnStart()
	{
		OverrideColor = true;
		base.OnStart();
		SlotItemList[0].SetEffectBasePercent(0.27f);
		SlotItemList[0].SetFullEffectPercent(1f);
		SlotItemList[1].SetEffectBasePercent(0.7f);
		SlotItemList[1].SetFullEffectPercent(1f);
		RefreshRedBarPercent(isStart: true);
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForAttributeChanged((EAttributeType)64, RedAttributeChanged);
		ListenForAttributeChanged((EAttributeType)63, RedMaxAttributeChanged);
	}

	private void RedAttributeChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		RedPercentMachine.SetTargetPercent(GetRedTargetAttributePercent());
		RefreshRedBarPercent();
	}

	private void RedMaxAttributeChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		RedPercentMachine.SetTargetPercent(GetRedTargetAttributePercent());
		RefreshRedBarPercent();
	}

	protected void RefreshRedBarPercent(bool isStart = false)
	{
		float curPercent = RedPercentMachine.GetCurPercent();
		bool keyEnable = GetKeyEnable();
		SlotItemList[0].UpdatePercent(curPercent, keyEnable);
		PercentCallback?.Invoke(0, curPercent);
	}

	protected override void RefreshBarPercent(bool isStart = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		bool keyEnable = GetKeyEnable();
		SlotItemList[1].UpdatePercent(curPercent, keyEnable);
		PercentCallback?.Invoke(1, curPercent);
		KeyItem?.RefreshKeyEnable(keyEnable, isStart);
		if (isStart)
		{
			LastKeyEnable = keyEnable;
		}
		else if (LastKeyEnable != keyEnable)
		{
			LastKeyEnable = keyEnable;
			RefreshRedBarPercent();
		}
	}

	protected override bool GetKeyEnable()
	{
		if (PercentMachine.GetCurPercent() < Config.DisableKeyOnPercent)
		{
			return false;
		}
		if (Config.KeyEnableTagId != 0 && !HasKeyEnableTag)
		{
			return false;
		}
		return true;
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		if (RedPercentMachine.Update(delta))
		{
			RefreshRedBarPercent();
		}
	}
}
