using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.BattleUi;
using UnrealEngine;

public class RoleSideEnergyUnit : HudUnitBase
{
	private enum EChildType
	{
		BarSprite
	}

	private const float MAX_DELTA_TIME = 200f;

	private const float MIN_DELTA_OFFSET = 0.5f;

	private const float MAX_POS_OFFSET = 500f;

	private const float OFFSET_X = -150f;

	protected Nullable CueConfig;

	protected BattleUiRoleData? RoleData;

	protected EAttributeType AttrId;

	protected EAttributeType MaxAttrId;

	protected float OffsetX;

	protected float OffsetY;

	protected float SpeedX;

	protected float SpeedY;

	public void InitInfo(GameplayCue cueConfig, BattleUiRoleData roleData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		CueConfig = cueConfig;
		RoleData = roleData;
		AttrId = (EAttributeType)cueConfig.AttrId;
		MaxAttrId = CharacterAttributeTypes.attributeIdsWithMax.GetValueOrDefault(AttrId, (EAttributeType)0);
		AddEvents();
		RefreshBarPercent();
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEvents();
		CueConfig = null;
		RoleData = null;
		base.OnBeforeDestroy();
	}

	protected virtual void AddEvents()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if ((int)AttrId != 0 && RoleData?.AttributeComponent != null)
		{
			RoleData.AttributeComponent.AddListener(AttrId, OnAttrChanged);
			RoleData.AttributeComponent.AddListener(MaxAttrId, OnAttrChanged);
		}
	}

	protected virtual void RemoveEvents()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if ((int)AttrId != 0 && RoleData?.AttributeComponent != null)
		{
			RoleData.AttributeComponent.RemoveListener(AttrId, OnAttrChanged);
			RoleData.AttributeComponent.RemoveListener(MaxAttrId, OnAttrChanged);
		}
	}

	protected void OnAttrChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		RefreshBarPercent();
	}

	protected virtual void RefreshBarPercent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if ((int)AttrId != 0 && RoleData?.AttributeComponent != null)
		{
			float currentValue = RoleData.AttributeComponent.GetCurrentValue(AttrId);
			float currentValue2 = RoleData.AttributeComponent.GetCurrentValue(MaxAttrId);
			float fillAmount = ((currentValue2 == 0f) ? 0f : (currentValue / currentValue2));
			GetSprite(0).SetFillAmount(fillAmount);
		}
	}

	public void RefreshTargetPosition(float delta, Vector2D screenPos)
	{
		float num = (float)screenPos.X;
		float num2 = (float)screenPos.Y;
		if (Math.Abs(num - OffsetX) > 500f || Math.Abs(num2 - OffsetY) > 500f)
		{
			OffsetX = num;
			OffsetY = num2;
			SetAnchorOffset(OffsetX, OffsetY);
			return;
		}
		SpeedX = GetSpeed(delta, num, OffsetX, SpeedX);
		SpeedY = GetSpeed(delta, num2, OffsetY, SpeedY);
		float num3 = SpeedX * delta;
		float num4 = SpeedY * delta;
		if (!(num3 < 0.5f) || !(num3 > -0.5f) || !(num4 < 0.5f) || !(num4 > -0.5f))
		{
			OffsetX += num3;
			OffsetY += num4;
			SetAnchorOffset(OffsetX + -150f, OffsetY);
		}
	}

	private float GetSpeed(float delta, float target, float cur, float lastSpeed)
	{
		float num = target - cur;
		bool flag = false;
		if (num < 0f)
		{
			num = 0f - num;
			flag = true;
		}
		if (num < 1f)
		{
			return 0f;
		}
		float num2 = 0f;
		num2 = ((!(delta >= 200f)) ? (num / 200f) : (num / delta));
		if (flag)
		{
			num2 = 0f - num2;
		}
		return MathUtils.Instance.Lerp(lastSpeed, num2, 0.5f);
	}
}
