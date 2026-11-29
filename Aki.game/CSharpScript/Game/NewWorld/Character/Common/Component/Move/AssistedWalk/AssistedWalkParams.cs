using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Level.AssistedWalk;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move.AttachMove;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move.AssistedWalk;

public class AssistedWalkParams : AttachMoveParams
{
	public List<int> LeaderGameplayTagList = new List<int>();

	public float BaseMoveSpeed = 45f;

	public float LeaderTurnSpeed = 30f;

	public Vector2D AnimSpeedRateRange = new Vector2D(1.0, 1.0);

	public Transform StartTransform = Transform.Create();

	public static AssistedWalkParams Default { get; } = new AssistedWalkParams();

	public AssistedWalkParams(BP_AssistedWalkConfig_C? data = null)
		: base(data)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		if (data != null)
		{
			BaseMoveSpeed = data.BaseMoveSpeed;
			LeaderTurnSpeed = data.LeaderTurnSpeed;
			AnimSpeedRateRange.Set((double)data.AnimSpeedRateRange.X, (double)data.AnimSpeedRateRange.Y);
			Transform startTransform = StartTransform;
			FTransform startTransform2 = data.StartTransform;
			startTransform.FromUeTransform(ref startTransform2);
			for (int i = 0; i < data.LeaderGameplayTagList.GameplayTags.Num(); i++)
			{
				LeaderGameplayTagList.Add(GameplayTagExtensions.TagId(data.LeaderGameplayTagList.GameplayTags.Get(i)));
			}
		}
	}
}
