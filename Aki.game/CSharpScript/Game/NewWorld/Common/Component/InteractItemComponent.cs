using System;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Common.Component;

public class InteractItemComponent : EntityComponent
{
	private static readonly FName POSITION_TAG = new FName("Position");

	private UChildActorComponent? Position;

	private UArrowComponent? Arrow;

	public bool IsInit;

	public override bool NeedStartInternal => true;

	protected override bool OnStart()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		AActor dynamicEntity = WorldFunctionLibrary.GetDynamicEntity(((ObjectBase)((EntityComponent)this).Entity).Id);
		if (dynamicEntity != null)
		{
			TArray<UActorComponent> componentsByTag = dynamicEntity.GetComponentsByTag(TSubclassOf<UActorComponent>.op_Implicit(UChildActorComponent.StaticClass()), POSITION_TAG);
			if (componentsByTag != null && componentsByTag.Num() > 0)
			{
				UActorComponent val = componentsByTag.Get(0);
				Position = (UChildActorComponent?)(object)((val is UChildActorComponent) ? val : null);
			}
			UActorComponent componentByClass = dynamicEntity.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UArrowComponent.StaticClass()));
			Arrow = (UArrowComponent?)(object)((componentByClass is UArrowComponent) ? componentByClass : null);
			IsInit = true;
		}
		return true;
	}

	public Nullable GetInteractPosition()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (Position != null)
		{
			return ((USceneComponent)Position).D_K2_GetComponentLocation();
		}
		return null;
	}

	public Nullable GetInteractRotator()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (Arrow != null)
		{
			return ((USceneComponent)Arrow).K2_GetComponentRotation();
		}
		return null;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		InteractItemComponent interactItemComponent = (InteractItemComponent)(object)componentTemplate;
		if (interactItemComponent.Position == null)
		{
			Position = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Position), "Position"))
		{
			return false;
		}
		if (interactItemComponent.Arrow == null)
		{
			Arrow = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Arrow), "Arrow"))
		{
			return false;
		}
		IsInit = interactItemComponent.IsInit;
		return true;
	}

	static InteractItemComponent()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
