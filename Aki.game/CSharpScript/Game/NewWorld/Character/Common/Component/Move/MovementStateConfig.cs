using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public class MovementStateConfig
{
	public EFloatingMovementType Mode;

	public List<int> MovementTagList = new List<int>();

	public List<int> BannedMovementTagList = new List<int>();

	public List<int> MoveTagList = new List<int>();

	public List<int> StandTagList = new List<int>();

	public void SetConfig(SFloatingMovementState movementStateConfig)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		Mode = TEnumAsByte<EFloatingMovementType>.op_Implicit(movementStateConfig.Mode);
		MovementTagList.Clear();
		int num = movementStateConfig.MovementTagList.GameplayTags.Num();
		for (int i = 0; i < num; i++)
		{
			MovementTagList.Add(GameplayTagExtensions.TagId(movementStateConfig.MovementTagList.GameplayTags.Get(i)));
		}
		BannedMovementTagList.Clear();
		int num2 = movementStateConfig.BannedMovementTagList.GameplayTags.Num();
		for (int j = 0; j < num2; j++)
		{
			BannedMovementTagList.Add(GameplayTagExtensions.TagId(movementStateConfig.BannedMovementTagList.GameplayTags.Get(j)));
		}
		MoveTagList.Clear();
		int num3 = movementStateConfig.MoveTagList.GameplayTags.Num();
		for (int k = 0; k < num3; k++)
		{
			MoveTagList.Add(GameplayTagExtensions.TagId(movementStateConfig.MoveTagList.GameplayTags.Get(k)));
		}
		StandTagList.Clear();
		int num4 = movementStateConfig.StandTagList.GameplayTags.Num();
		for (int l = 0; l < num4; l++)
		{
			StandTagList.Add(GameplayTagExtensions.TagId(movementStateConfig.StandTagList.GameplayTags.Get(l)));
		}
	}
}
