using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.HudUnit.HudUnit.Mecha;

public class MechaLockCursorItem : UiPanelBase
{
	private enum EChildType
	{
		AniLockIn,
		AniLockOut
	}

	public bool? IsActive;

	public EntityHandle? Entity;

	public string? TargetSocketName;

	private Vector2D ScreenPos = new Vector2D();

	protected BattleUiTweenAnimPlayer? TweenAnimPlayer;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		InitTweenAnim(0);
		InitTweenAnim(1);
		TweenAnimPlayer?.RegisterOnComplete(1, () =>
		{
			SetUiActive(visibility: false);
		});
		UUIItem? originalItem = GetOriginalItem();
		if (originalItem != null)
		{
			originalItem.SetAnchorAlign((UIAnchorHorizontalAlign)2, (UIAnchorVerticalAlign)2);
		}
		IsActive = false;
		SetUiActive(visibility: false);
	}

	public void SetTargetInfo(EntityHandle? entityHandle, string? targetSocketName, string? soundEvent = null)
	{
		if (Entity == entityHandle && targetSocketName == TargetSocketName)
		{
			return;
		}
		Entity = entityHandle;
		TargetSocketName = targetSocketName;
		if (Entity == null)
		{
			SwitchCursor(active: false);
			return;
		}
		if (!string.IsNullOrEmpty(soundEvent))
		{
			AudioSystem.Instance.PostEvent(soundEvent, (AActor)(object)Global.BaseCharacter, (Nullable)null);
		}
		SwitchCursor(active: true, force: true);
		RefreshPosition();
	}

	public void ClearTargetInfo()
	{
		Entity = null;
		TargetSocketName = null;
		SwitchCursor(active: false);
	}

	public void RefreshPosition()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		UUIItem originalItem = GetOriginalItem();
		if (Entity == null)
		{
			SwitchCursor(active: false);
			return;
		}
		Nullable val = null;
		WorldEntity? entity = Entity.Entity;
		val = ((entity == null || (int)(((Entity)entity).GetComponent<CreatureDataComponent>()?.GetEntityType()).GetValueOrDefault() != 5) ? HudUnitUtils.GetWorldLocation(Entity, TargetSocketName) : HudUnitUtils.GetSceneItemWorldLocation(Entity, TargetSocketName));
		if (!val.HasValue)
		{
			SwitchCursor(active: false);
			return;
		}
		if (!HudUnitUtils.PositionUtil.ProjectWorldToScreen(val.Value, ScreenPos))
		{
			SwitchCursor(active: false);
			return;
		}
		SwitchCursor(active: true);
		if (originalItem != null)
		{
			originalItem.SetAnchorOffset(ScreenPos.ToUeVector2D(false));
		}
	}

	public void SwitchCursor(bool active, bool force = false)
	{
		if (IsActive != active || force)
		{
			IsActive = active;
			if (active)
			{
				SetUiActive(visibility: true);
				StopTweenAnim(1);
				PlayTweenAnim(0);
			}
			else
			{
				StopTweenAnim(0);
				PlayTweenAnim(1);
			}
		}
	}

	protected void InitTweenAnim(int componentType)
	{
		if (TweenAnimPlayer == null)
		{
			TweenAnimPlayer = new BattleUiTweenAnimPlayer();
		}
		TweenAnimPlayer.InitTweenAnim(componentType, GetItem(componentType));
	}

	protected void PlayTweenAnim(int componentType)
	{
		TweenAnimPlayer?.PlayTweenAnim(componentType);
	}

	protected void StopTweenAnim(int componentType)
	{
		TweenAnimPlayer?.StopTweenAnim(componentType);
	}

	protected virtual void ClearAllTweenAnim()
	{
		TweenAnimPlayer?.Clear();
	}

	protected void SetTweenTimeScale(int componentType, float timeScale)
	{
		TweenAnimPlayer?.SetTweenTimeScale(componentType, timeScale);
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		TweenAnimPlayer?.Clear(stopAll: true);
		TweenAnimPlayer = null;
		Entity = null;
		TargetSocketName = null;
	}

	public bool HasTarget()
	{
		return Entity?.Valid ?? false;
	}

	public MechaLockCursorItem()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
	}
}
