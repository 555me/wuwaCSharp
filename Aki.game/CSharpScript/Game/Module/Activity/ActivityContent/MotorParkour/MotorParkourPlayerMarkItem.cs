using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;

public class MotorParkourPlayerMarkItem : UiPanelBase
{
	private const int PLAYER_ROTATE_UPDATE_THRESHOLD = 10;

	public int PlayerId;

	private readonly Vector2D CurrentAnchorOffset = Vector2D.Create(0.0, 0.0);

	private FRotator TempPlayerRotator = new FRotator(0f, 0f, 0f);

	public void UpdatePosition(float scale, Vector2D centerOffset)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			return;
		}
		CharacterActorComponent component = ((Entity)getCurrentEntity.Entity).GetComponent<CharacterActorComponent>();
		if (component != null)
		{
			Vector val = GeneralLogicTreeUtil.Instance.GetPlayerLocation() ?? Vector.ZeroVectorProxy;
			Vector2D val2 = MapUtil.WorldPosition2UiPosition2D(new Vector2D(val.X, val.Y));
			Vector2D val3 = Vector2D.Create();
			val2.Multiply((double)scale, val3).Subtraction(centerOffset, val3);
			SetAnchorOffset(val3);
			int num = 90;
			float num2 = 0f - (component.ActorRotationProxy.Yaw + (float)num);
			if (Math.Abs(TempPlayerRotator.Yaw - num2) > 10f)
			{
				TempPlayerRotator.Yaw = num2;
				RootItem.SetUIRelativeRotation(ref TempPlayerRotator);
			}
		}
	}

	public void UpdateOthersPosition(float scale, Vector2D centerOffset)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		if (PlayerId == 0)
		{
			SetUiActive(visibility: false);
			return;
		}
		Vector val = CreatureModel.Instance.GetScenePlayerData(PlayerId)?.GetLocation();
		if (val == null || val.Equals(Vector.ZeroVectorProxy, 9.999999747378752E-05))
		{
			SetUiActive(visibility: false);
			return;
		}
		SetUiActive(visibility: true);
		Vector2D val2 = MapUtil.WorldPosition2UiPosition2D(new Vector2D(val.X, val.Y));
		Vector2D val3 = Vector2D.Create();
		val2.Multiply((double)scale, val3).Subtraction(centerOffset, val3);
		SetAnchorOffset(val3);
	}

	public void SetAnchorOffset(Vector2D value, List<UUIItem>? relativeItems = null)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (value.Equals(CurrentAnchorOffset, 9.999999747378752E-05))
		{
			return;
		}
		UUIItem rootItem = GetRootItem();
		if (rootItem != null)
		{
			rootItem.SetAnchorOffset(value.ToUeVector2D(false));
		}
		if (relativeItems != null)
		{
			foreach (UUIItem relativeItem in relativeItems)
			{
				relativeItem.SetAnchorOffset(value.ToUeVector2D(false));
			}
		}
		CurrentAnchorOffset.Set(value.X, value.Y);
	}

	public MotorParkourPlayerMarkItem()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
	}
}
