using System;
using CSharpScript.Game.Effect;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.FindSunSprite.Performance.Level;

public class FindSunSpiritShootEffect
{
	private const float OFFSET_LENGTH = -150f;

	private string LineEffectPath = "";

	private string EndEffectPath = "";

	private readonly Transform TempTransform = Transform.Create();

	private readonly Vector TempVector = Vector.Create();

	private readonly Vector TempVector2 = Vector.Create();

	public void InitConfig(string lineEffectPath, string endEffectPath)
	{
		LineEffectPath = lineEffectPath;
		EndEffectPath = endEffectPath;
		TempTransform.SetRotation((IQuat)(object)FindSunSpiritModel.Instance.LevelQuat);
	}

	public void SpawnEffect(Vector targetLocation)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		Vector tempVector = TempVector;
		Vector tempVector2 = TempVector2;
		FVectorDouble val = Global.CharacterCameraManager.D_GetCameraLocation();
		tempVector.FromUeVector(ref val);
		FVector actorUpVector = ((AActor)Global.CharacterCameraManager).GetActorUpVector();
		tempVector2.FromUeVector(ref actorUpVector);
		tempVector.AdditionEqual(tempVector2.MultiplyEqual(-150.0));
		Transform tempTransform = TempTransform;
		tempTransform.SetLocation((IVector)(object)tempVector);
		int id = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(tempTransform.ToUeTransform()), LineEffectPath, "[FindSunSpiritGuideLine.SpawnShootLineEffect]");
		EffectSystem.Instance.GetNiagaraComponent(id).SetNiagaraVariableVec3("end", UKismetMathLibrary.WD_WorldToLocal((UObject)(object)GlobalData.World, targetLocation.ToUeVector(false)));
		tempTransform.SetLocation((IVector)(object)targetLocation);
		EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(tempTransform.ToUeTransform()), EndEffectPath, "[FindSunSpiritGuideLine.SpawnShootEndEffect]");
	}
}
