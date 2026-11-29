using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using AkiClient.Game.Aki.Core.Fight;
using CSharpScript.Game.Camera;

public class BulletLogicCameraModify : BulletLogicController<LogicDataCameraModify, BulletHitActorData>
{
	private readonly LogicDataCameraModify? Config;

	public BulletLogicCameraModify(LogicDataCameraModify logicData, Entity bulletEntity)
		: base(logicData, bulletEntity)
	{
		Config = logicData;
	}

	public override void BulletLogicAction(BulletHitActorData? param = null)
	{
		EBulletCameraModifyPlayer player = Config.Player;
		if (player == EBulletCameraModifyPlayer.Attacker || player == EBulletCameraModifyPlayer.AttackerAndVictim)
		{
			PlayCameraModify(Bullet.GetBulletInfo().AttackerHandle);
		}
		if (player == EBulletCameraModifyPlayer.Victim || player == EBulletCameraModifyPlayer.AttackerAndVictim)
		{
			PlayCameraModify(param?.EntityHandle);
		}
	}

	private void PlayCameraModify(EntityHandle? entityHandle)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		if (entityHandle == null || !entityHandle.Valid)
		{
			return;
		}
		TsBaseCharacter tsBaseCharacter = ((Entity)entityHandle.Entity).GetComponent<CharacterActorComponent>()?.Actor;
		if (tsBaseCharacter == null || !CharacterUtils.CanCharacterMonsterOrSummonedDisplayEffect(entityHandle))
		{
			return;
		}
		FightCameraLogicComponent logicComponent = CameraController.Instance.MainModel.FightCamera.LogicComponent;
		if (logicComponent != null && ((EntityComponent)logicComponent).Valid && CameraUtility.CheckApplyCameraModifyCondition(entityHandle, Config.ModifierSettings, Config.ClientType, Config.Conditions))
		{
			OneOf<TsBaseCharacter, TsBaseVehicle> newLookAtActor = default;
			if (Config.ClientType != ECameraAnsEffectiveClientType.单客户端_角色为中心_ && Config.ClientType != ECameraAnsEffectiveClientType.全客户端_角色为中心_ && Config.ClientType != ECameraAnsEffectiveClientType.锁定目标客户端_角色为中心_ && Config.ClientType != ECameraAnsEffectiveClientType.仇恨目标客户端_角色为中心_)
			{
				newLookAtActor = OneOf<TsBaseCharacter, TsBaseVehicle>.op_Implicit(tsBaseCharacter);
				Config.ModifierSettings.IsLockInput = true;
				Config.ModifierSettings.OverrideCameraInput = true;
			}
			logicComponent.ApplyCameraModify(Config.Tag, Config.Duration, Config.BlendIn, Config.BlendOut, Config.ModifierSettings, null, Config.BlendOutInterrupt, null, null, newLookAtActor, Config.CameraAttachSocket, new OneOf<TsBaseCharacter, TsBaseVehicle>(tsBaseCharacter));
		}
	}
}
