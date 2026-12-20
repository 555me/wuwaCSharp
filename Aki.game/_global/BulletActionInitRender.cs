using System;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Render;
using UnrealEngine;

public class BulletActionInitRender : BulletActionBase
{
	private SceneObjectAirWallEffect? AirWallEffect;

	public BulletActionInitRender(EBulletAction type)
		: base(type)
	{
	}

	protected override void OnExecute()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		BulletDataMain? bulletDataMain = BulletInfo.BulletDataMain;
		if (bulletDataMain.Logic.InteractWithAirWall)
		{
			AirWallEffect = new SceneObjectAirWallEffect();
			AirWallEffect.Start((USceneComponent?)(object)BulletInfo.CollisionInfo.CollisionComponent);
			SceneInteractionManager.Get().RegisterAirWallEffectObject(AirWallEffect);
		}
		FName attackerCameraShakeOnStart = bulletDataMain.Render.AttackerCameraShakeOnStart;
		if (!(attackerCameraShakeOnStart != FName.NAME_None))
		{
			return;
		}
		EntityHandle? attackerHandle = BulletInfo.AttackerHandle;
		if (attackerHandle != null && attackerHandle.Valid && CharacterUtils.CanCharacterMonsterOrSummonedDisplayEffect(BulletInfo.AttackerHandle) && BulletInfo.IsAutonomousProxy && BulletUtil.IsPlayerOrSummons(BulletInfo) && BulletUtil.CheckAttackerAiControlEffective(BulletInfo))
		{
			ResourceSystem.Instance.LoadAsync<UClass>(((object)attackerCameraShakeOnStart/*cast due to constrained. prefix*/).ToString(), (Action<UClass, string>)((UClass? shakeType, string _) =>
			{
				//IL_0005: Unknown result type (might be due to invalid IL or missing references)
				//IL_000a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				//IL_001b: Unknown result type (might be due to invalid IL or missing references)
				FVectorDouble value = Global.CharacterCameraManager.D_GetCameraLocation();
				CameraController.Instance.PlayWorldCameraShake(TSubclassOf<UCameraShakeBase>.op_Implicit(shakeType), value, 0f, 100f, 1f, shakeTowardsEpicenter: false);
			}), 100, "js_undefined");
		}
	}

	public float GetSize()
	{
		if (BulletInfo.BulletDataMain.Base.Shape == EBulletShape.Cube)
		{
			return (float)Math.Max(BulletInfo.Size.X, BulletInfo.Size.Y);
		}
		return (float)BulletInfo.Size.X;
	}

	public override void Clear()
	{
		base.Clear();
		if (AirWallEffect != null)
		{
			SceneInteractionManager.Get().UnregisterAirWallEffectObject(AirWallEffect);
			AirWallEffect = null;
		}
	}
}
