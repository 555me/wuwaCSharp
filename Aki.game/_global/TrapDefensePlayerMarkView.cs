using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Module.TrapDefense;
using UnrealEngine;

public class TrapDefensePlayerMarkView : TrapDefenseMarkView
{
	private static class EChildComponentType
	{
		public const int PlayerItem = 0;
	}

	private const float PLAYER_ROTATE_UPDATE_THRESHOLD = 10f;

	private FRotator TempSightRotator = new FRotator(0f, 0f, 0f);

	private FRotator TempPlayerRotator = new FRotator(0f, 0f, 0f);

	private readonly UUISprite PlayerSight;

	public TrapDefensePlayerMarkView(int markId, UUISprite playerSight)
		: base(markId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		PlayerSight = playerSight;
		NeedUpdatePositionInner = true;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIItem)) };
	}

	public override void UpdatePosition(float scale, Vector2D centerOffset)
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			return;
		}
		CharacterActorComponent component = ((Entity)getCurrentEntity.Entity).GetComponent<CharacterActorComponent>();
		if (component == null)
		{
			return;
		}
		TrapDefenseMarkItem markData = GetMarkData();
		if (markData != null)
		{
			Vector uiPosition = markData.UiPosition;
			Vector2D val = Vector2D.Create(uiPosition.X, uiPosition.Y);
			Vector2D val2 = Vector2D.Create();
			val.Multiply((double)scale, val2).Subtraction(centerOffset, val2);
			UUIItem[] relativeItems = (UUIItem[])(object)new UUISprite[1] { PlayerSight };
			SetAnchorOffset(val2, relativeItems);
			UUIItem item = GetItem(0);
			float num = 0f - (component.ActorRotationProxy.Yaw + 90f);
			if (Math.Abs(TempPlayerRotator.Yaw - num) > 10f)
			{
				TempPlayerRotator.Yaw = num;
				item.SetUIRelativeRotation(ref TempPlayerRotator);
			}
			float desiredYaw = 0f - (CameraModel.Instance.MainModel.CameraRotator.Yaw + 90f);
			TempSightRotator.Yaw = ClampCameraYaw(desiredYaw);
			((UUIItem)PlayerSight).SetUIRelativeRotation(ref TempSightRotator);
		}
	}

	private float ClampCameraYaw(float desiredYaw)
	{
		if (CameraModel.Instance.MainModel.CameraMode == ECustomCameraMode.LockOn && CameraModel.Instance.MainModel.FightCamera != null && CameraModel.Instance.MainModel.FightCamera.LogicComponent != null)
		{
			VirtualCamera currentCamera = CameraModel.Instance.MainModel.FightCamera.LogicComponent.CurrentCamera;
			float yawLimitMin = currentCamera.YawLimitMin;
			float num = (currentCamera.YawLimitMax - yawLimitMin) % 360f;
			if (MathUtils.Instance.IsNearlyZero((double)num, (double?)null) || MathUtils.Instance.IsNearlyEqual((double)num, 360.0, (double?)null))
			{
				return MathUtils.Instance.Clamp(MathUtils.Instance.WrapAngle(desiredYaw), currentCamera.WorldYawMin, currentCamera.WorldYawMax);
			}
		}
		return desiredYaw;
	}
}
