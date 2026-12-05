using System;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarQingXiaoSlot : SpecialEnergyBarSlot
{
	private static readonly EAttributeType QIN_ATTR_ID = (EAttributeType)62;

	private static readonly EAttributeType MAX_QIN_ATTR_ID = (EAttributeType)61;

	private static readonly EAttributeType JIAN_ATTR_ID = (EAttributeType)64;

	private static readonly EAttributeType MAX_JIAN_ATTR_ID = (EAttributeType)63;

	private static readonly int QIN_SLOT_INDEX = 0;

	private static readonly int JIAN_SLOT_INDEX = 1;

	protected SpecialEnergyBarPercentMachine QinPercentMachine = new SpecialEnergyBarPercentMachine();

	protected SpecialEnergyBarPercentMachine JianPercentMachine = new SpecialEnergyBarPercentMachine();

	private bool IsKeyEnable;

	public Action<int, float>? PercentCallback;

	protected override void OnInitData()
	{
		base.OnInitData();
		QinPercentMachine.Init(GetQinTargetAttributePercent());
		JianPercentMachine.Init(GetJianTargetAttributePercent());
	}

	protected float GetAttributePercent(EAttributeType attrId, EAttributeType maxAttrId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		float currentValue = AttributeComponent.GetCurrentValue(attrId);
		float currentValue2 = AttributeComponent.GetCurrentValue(maxAttrId);
		float result = 0f;
		if (currentValue2 > 0f)
		{
			result = currentValue / currentValue2;
		}
		return result;
	}

	protected float GetQinTargetAttributePercent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return GetAttributePercent(QIN_ATTR_ID, MAX_QIN_ATTR_ID);
	}

	protected float GetJianTargetAttributePercent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return GetAttributePercent(JIAN_ATTR_ID, MAX_JIAN_ATTR_ID);
	}

	protected override void OnStart()
	{
		OverrideColor = true;
		base.OnStart();
		SetItemStyle(QIN_SLOT_INDEX, Config.EffectColor, Config.PointColorList[QIN_SLOT_INDEX]);
		SetItemStyle(JIAN_SLOT_INDEX, Config.OtherEffectColorList[JIAN_SLOT_INDEX - 1], Config.PointColorList[JIAN_SLOT_INDEX]);
	}

	private void SetItemStyle(int index, string barColor, string pointColor)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		SlotItemList[index].SetFullEffectPercent(1f);
		SlotItemList[index].SetBarColor(FColor.FromHex(barColor));
		SlotItemList[index].SetPointColor(FColor.FromHex(pointColor));
	}

	protected override void AddEvents()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		base.AddEvents();
		ListenForAttributeChanged(QIN_ATTR_ID, OnQinPercentChange);
		ListenForAttributeChanged(MAX_QIN_ATTR_ID, OnQinPercentChange);
		ListenForAttributeChanged(JIAN_ATTR_ID, OnJianPercentChange);
		ListenForAttributeChanged(MAX_JIAN_ATTR_ID, OnJianPercentChange);
	}

	private void OnQinPercentChange(EAttributeType attributeId, float newValue, float oldValue)
	{
		QinPercentMachine.SetTargetPercent(GetQinTargetAttributePercent());
		RefreshQinBarPercent();
	}

	private void OnJianPercentChange(EAttributeType attributeId, float newValue, float oldValue)
	{
		JianPercentMachine.SetTargetPercent(GetJianTargetAttributePercent());
		RefreshJianBarPercent();
	}

	protected void RefreshQinBarPercent(bool isStart = false)
	{
		float curPercent = QinPercentMachine.GetCurPercent();
		SlotItemList[QIN_SLOT_INDEX].UpdatePercent(curPercent, fullEffectEnable: true);
		PercentCallback?.Invoke(QIN_SLOT_INDEX, curPercent);
	}

	protected void RefreshJianBarPercent(bool isStart = false)
	{
		float curPercent = JianPercentMachine.GetCurPercent();
		SlotItemList[JIAN_SLOT_INDEX].UpdatePercent(curPercent, fullEffectEnable: true);
		PercentCallback?.Invoke(JIAN_SLOT_INDEX, curPercent);
	}

	protected override void RefreshBarPercent(bool isStart = false)
	{
		bool keyEnable = GetKeyEnable();
		KeyItem?.RefreshKeyEnable(keyEnable, isStart);
		RefreshQinBarPercent(isStart);
		RefreshJianBarPercent(isStart);
	}

	public void SetKeyEnable(bool enable)
	{
		if (IsKeyEnable != enable)
		{
			IsKeyEnable = enable;
			RefreshBarPercent();
			KeyItem?.RefreshKeyEnable(enable, bForce: false);
		}
	}

	protected override bool GetKeyEnable()
	{
		return IsKeyEnable;
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		if (QinPercentMachine.Update(delta))
		{
			RefreshQinBarPercent();
		}
		if (JianPercentMachine.Update(delta))
		{
			RefreshJianBarPercent();
		}
	}

	static SpecialEnergyBarQingXiaoSlot()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
	}
}
