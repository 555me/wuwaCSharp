using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

public class CollisionUtils : Singleton
{
	private FCollisionResponseContainer? CollisionResponseContainerRef;

	private static CollisionUtils? _instance;

	public static CollisionUtils Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new CollisionUtils();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public FCollisionResponseContainer GetCollisionResponseContainer()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		if ((UnrealScriptStructProxy)(object)CollisionResponseContainerRef == (UnrealScriptStructProxy)null)
		{
			CollisionResponseContainerRef = new FCollisionResponseContainer();
		}
		UKismetSystemLibrary.SetAllChannels(ref CollisionResponseContainerRef, (ECollisionResponse)0);
		return CollisionResponseContainerRef;
	}

	public void SetCollisionResponseToPawn(UCapsuleComponent capsule, EPawnChannel pawnChannel, ECollisionResponse newResponse)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		List<ECollisionChannel> list = new List<ECollisionChannel>();
		switch (pawnChannel)
		{
		case EPawnChannel.All:
			list.Add(KuroCollisionChannel.Pawn);
			list.Add(KuroCollisionChannel.PawnPlayer);
			list.Add(KuroCollisionChannel.PawnMonster);
			break;
		case EPawnChannel.Pawn:
			list.Add(KuroCollisionChannel.Pawn);
			break;
		case EPawnChannel.PawnPlayer:
			list.Add(KuroCollisionChannel.PawnPlayer);
			break;
		case EPawnChannel.PawnMonster:
			list.Add(KuroCollisionChannel.PawnMonster);
			break;
		}
		foreach (ECollisionChannel item in list)
		{
			((UPrimitiveComponent)capsule).SetCollisionResponseToChannel(item, newResponse);
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		CollisionUtils? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static CollisionUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
