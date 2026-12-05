using System;
using AkiClient.Game.Aki.Core.Fight;
using CSharpScript.Game.Module;
using UnrealEngine;

public class BulletActionSceneInteract : BulletActionBase
{
	private int HandleId;

	public BulletActionSceneInteract(EBulletAction type)
		: base(type)
	{
	}

	protected override void OnExecute()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		BulletDataMain bulletDataMain = BulletInfo.BulletDataMain;
		if (bulletDataMain.Interact.IsSceneInteract && SceneBattleInteractModel.Instance.Open)
		{
			if (BulletInfo.CollisionInfo.CollisionComponent == null)
			{
				IsFinish = true;
				return;
			}
			BP_SceneBattleInteract_C bP_SceneBattleInteract_C = ResourceSystem.Instance.Load<BP_SceneBattleInteract_C>(((object)bulletDataMain.Interact.SceneInteract/*cast due to constrained. prefix*/).ToString(), "js_undefined");
			SceneBattleInteractEffect sceneBattleInteractEffect = SceneBattleInteractModel.Instance.CreateSceneBattleInteract(bP_SceneBattleInteract_C, GetRadius());
			if (sceneBattleInteractEffect == null)
			{
				return;
			}
			HandleId = sceneBattleInteractEffect.Id;
			sceneBattleInteractEffect.SetUpdateLocationFunc(UpdateLocation);
			sceneBattleInteractEffect.SetEnable(enable: true);
			ESceneBattleInteractEntityType eSceneBattleInteractEntityType = (ESceneBattleInteractEntityType)TEnumAsByte<AkiClient.Game.Aki.Core.Fight.ESceneBattleInteractEntityType>.op_Implicit(bP_SceneBattleInteract_C.EntityType);
			if (eSceneBattleInteractEntityType != ESceneBattleInteractEntityType.Player && eSceneBattleInteractEntityType != ESceneBattleInteractEntityType.Summoned)
			{
				return;
			}
			Entity attacker = BulletInfo.Attacker;
			if (attacker == null || !((ObjectBase)attacker).Valid)
			{
				return;
			}
			if (eSceneBattleInteractEntityType == ESceneBattleInteractEntityType.Summoned)
			{
				long? num = BulletInfo.AttackerCreatureDataComp?.GetSummonerId();
				if (num.HasValue)
				{
					int entityId = CreatureModel.Instance.GetEntityId(num.Value);
					sceneBattleInteractEffect.BindEntityId(entityId);
				}
			}
			else
			{
				sceneBattleInteractEffect.BindEntityId(((ObjectBase)attacker).Id);
			}
		}
		else
		{
			IsFinish = true;
		}
	}

	private void UpdateLocation(Vector outVector, Nullable offset = null)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		Vector collisionLocation = BulletInfo.GetCollisionLocation(checkInAfterTick: false);
		if (!offset.HasValue)
		{
			outVector.FromUeVector(collisionLocation);
			return;
		}
		FTransformDouble collisionTransform = BulletInfo.CollisionInfo.CollisionTransform;
		FVectorDouble value = offset.Value;
		FVectorDouble val = collisionTransform.TransformVector(ref value);
		outVector.FromUeVector(ref val);
		outVector.AdditionEqual(collisionLocation);
	}

	private float GetRadius()
	{
		BulletDataMain? bulletDataMain = BulletInfo.BulletDataMain;
		Vector size = BulletInfo.Size;
		float result = 0f;
		switch (bulletDataMain.Base.Shape)
		{
		case EBulletShape.Cube:
			result = (float)size.GetMin();
			break;
		case EBulletShape.Sphere:
		case EBulletShape.Sector:
		case EBulletShape.Cylinder:
			result = (float)size.X;
			break;
		}
		return result;
	}

	public override void Clear()
	{
		base.Clear();
		SceneBattleInteractModel.Instance.DestroySceneBattleInteract(HandleId);
	}
}
