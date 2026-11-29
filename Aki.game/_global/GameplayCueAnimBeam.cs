using System.Collections.Generic;
using UnrealEngine;

public class GameplayCueAnimBeam : GameplayCueBase
{
	private GameplayCueBeamCommonItem? BeamItem;

	private List<FName>? Sockets;

	protected override void OnInit()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		string[] array = CueConfig.Socket.Split('#');
		Sockets = new List<FName>(array.Length);
		string[] array2 = array;
		foreach (string text in array2)
		{
			Sockets.Add(FNameUtil.GetDynamicFName(text).Value);
		}
	}

	protected override void OnTick(float delta)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		List<FName> sockets = Sockets;
		FVectorDouble[] array = new FVectorDouble[sockets.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = ((USceneComponent)((ACharacter)ActorInternal).Mesh).D_GetSocketLocation(sockets[i]);
		}
		BeamItem.Tick(array, delta);
	}

	protected override void OnCreate()
	{
		BeamItem = GameplayCueBeamCommonItem.Spawn(ActorInternal, CueConfig.Path);
	}

	protected override void OnDestroy()
	{
		BeamItem.Destroy();
	}

	public override void OnEnable()
	{
		BeamItem.GetOwner().SetActorHiddenInGame(false);
	}

	public override void OnDisable()
	{
		BeamItem.GetOwner().SetActorHiddenInGame(true);
	}
}
