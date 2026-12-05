using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class MonsterCursorUnit : HudUnitBase
{
	private enum EState
	{
		Normal,
		Skill,
		FallDown
	}

	private enum EChildType
	{
		CommonCursorItem,
		FoundCursorItem,
		FallDownCursorItem,
		CommonNiagara,
		FoundNiagara,
		FallDownNiagara
	}

	private const float RAD_2_DEG = 180f / (float)Math.PI;

	private const int CURSOR_NUM = 3;

	private HudEntityData? HudEntity;

	private EState CurState;

	private float CurScale = 1f;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUINiagara));
		num2++;
		span[num2] = (4, typeof(UUINiagara));
		num2++;
		span[num2] = (5, typeof(UUINiagara));
		ComponentRegisterInfos = list;
	}

	public void Activate(HudEntityData hudEntity)
	{
		HudEntity = hudEntity;
		AddEntityEvents();
		RefreshState();
		if (GetActive())
		{
			SetActive(visibility: false);
		}
	}

	public void Deactivate()
	{
		if (HudEntity != null)
		{
			HudEntity.ClearAllTagCountChangedCallback();
			HudEntity = null;
		}
	}

	protected virtual void AddEntityEvents()
	{
		HudEntity.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中.全身动作"], OnTagRefresh);
		HudEntity.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中.部分动作"], OnTagRefresh);
		HudEntity.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["怪物.common.状态标识.瘫痪中"], OnTagRefresh);
	}

	private void OnTagRefresh(int tagId, bool tagExist)
	{
		RefreshState();
	}

	public int? GetEntityId()
	{
		return HudEntity?.GetId();
	}

	public bool IsValid()
	{
		return HudEntity != null;
	}

	public HudEntityData? GetHudEntityData()
	{
		return HudEntity;
	}

	public void Refresh(float scale, FVector2D position)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (scale != CurScale)
		{
			CurScale = scale;
			GetUiNiagara((int)(3 + CurState)).SetNiagaraVarFloat("Scale", scale);
		}
		float num = MathF.Atan2(position.Y, position.X) * (180f / (float)Math.PI) - 90f;
		UUIItem? rootItem = RootItem;
		FRotator val = new FRotator(0f, num, 0f);
		rootItem.SetUIRelativeRotation(ref val);
		RootItem.SetAnchorOffset(position);
	}

	private void RefreshState()
	{
		int num = 0;
		num = (HudEntity.ContainsTagById(GameplayTagDefine.EGameplayTagId["怪物.common.状态标识.瘫痪中"]) ? 2 : (HudEntity.ContainsTagById(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]) ? 1 : 0));
		if (CurState != (EState)num)
		{
			CurState = (EState)num;
			for (int i = 0; i < 3; i++)
			{
				GetItem(i).SetUIActive(i == num);
			}
			GetUiNiagara(3 + num).SetNiagaraVarFloat("Scale", CurScale);
		}
	}
}
