using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class BaseKuroFastCollisionComponent : EntityComponent
{
	private readonly List<UShapeComponent> RegisteredShapes = new List<UShapeComponent>();

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		EventSystem.Instance.Add(EEventName.BulletPatternEnvironmentChanged, (Delegate)new Action<bool>(OnEnvironmentChanged));
		if (BulletPatternComponent.GetKuroFastCollisionAlgorithm() != null)
		{
			StartKuroFastCollision();
		}
		return true;
	}

	protected override bool OnEnd()
	{
		StopKuroFastCollision();
		EventSystem.Instance.Remove(EEventName.BulletPatternEnvironmentChanged, (Delegate)new Action<bool>(OnEnvironmentChanged));
		return true;
	}

	protected virtual void OnStartKuroFastCollision()
	{
	}

	protected virtual void OnStopKuroFastCollision()
	{
	}

	private void StartKuroFastCollision()
	{
		RegisterAllShapes();
		OnStartKuroFastCollision();
	}

	private void StopKuroFastCollision()
	{
		UnregisterAllShapes();
		OnStopKuroFastCollision();
	}

	private void RegisterAllShapes()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		UnregisterAllShapes();
		UKuroFastCollisionAlgorithm kuroFastCollisionAlgorithm = BulletPatternComponent.GetKuroFastCollisionAlgorithm();
		if (kuroFastCollisionAlgorithm == null)
		{
			return;
		}
		TsBaseCharacter tsBaseCharacter = ((EntityComponent)this).Entity.GetComponent<BaseCharacterComponent>()?.Actor;
		TArray<UActorComponent> val = ((tsBaseCharacter != null) ? ((AActor)tsBaseCharacter).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UShapeComponent.StaticClass())) : null);
		int num = val?.Num() ?? 0;
		for (int i = 0; i < num; i++)
		{
			UActorComponent val2 = val.Get(i);
			UShapeComponent val3 = (UShapeComponent)(object)((val2 is UShapeComponent) ? val2 : null);
			if (val3 != null)
			{
				kuroFastCollisionAlgorithm.Add((UObject)(object)val3);
				RegisteredShapes.Add(val3);
			}
		}
	}

	private void UnregisterAllShapes()
	{
		UKuroFastCollisionAlgorithm kuroFastCollisionAlgorithm = BulletPatternComponent.GetKuroFastCollisionAlgorithm();
		if (kuroFastCollisionAlgorithm == null)
		{
			RegisteredShapes.Clear();
			return;
		}
		foreach (UShapeComponent registeredShape in RegisteredShapes)
		{
			kuroFastCollisionAlgorithm.Remove((UObject)(object)registeredShape);
		}
		RegisteredShapes.Clear();
	}

	private void OnEnvironmentChanged(bool isStart)
	{
		if (isStart)
		{
			StartKuroFastCollision();
		}
		else
		{
			StopKuroFastCollision();
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		if (((BaseKuroFastCollisionComponent)(object)componentTemplate).RegisteredShapes != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RegisteredShapes), "RegisteredShapes"))
		{
			return false;
		}
		return true;
	}
}
