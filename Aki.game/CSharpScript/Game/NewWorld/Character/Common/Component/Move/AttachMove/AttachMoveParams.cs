using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Level.AttachMove;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move.AttachMove;

public class AttachMoveParams
{
	public bool Debug;

	public List<int> GameplayTagList = new List<int>();

	public string AttachSocket = "";

	public Transform AttachTransform = Transform.Create();

	public AttachMoveParams(BP_AttachMoveConfig_C? data = null)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (data != null)
		{
			Debug = data.Debug;
			AttachSocket = data.AttachSocket;
			Transform attachTransform = AttachTransform;
			FTransform attachTransform2 = data.AttachTransform;
			attachTransform.FromUeTransform(ref attachTransform2);
			for (int i = 0; i < data.GameplayTagList.GameplayTags.Num(); i++)
			{
				GameplayTagList.Add(GameplayTagExtensions.TagId(data.GameplayTagList.GameplayTags.Get(i)));
			}
		}
	}
}
