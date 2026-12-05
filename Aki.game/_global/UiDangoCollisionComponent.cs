using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class UiDangoCollisionComponent : UiModelComponentBase
{
	private const float DANGO_COLLISION_SIZE = 35f;

	protected UiModelActorComponent UiModelActorComponent;

	protected UBoxComponent CollisionComponent;

	protected override void OnInit()
	{
		UiModelActorComponent = Owner.CheckGetComponent<UiModelActorComponent>();
	}

	protected override void OnStart()
	{
		EventSystem.Instance.AddWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnModelLoadComplete);
	}

	protected override void OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnModelLoadComplete);
	}

	private void OnModelLoadComplete()
	{
		InitCollisionComponent();
	}

	private void InitCollisionComponent()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		AActor? actor = UiModelActorComponent.Actor;
		TSubclassOf<UActorComponent> val = TSubclassOf<UActorComponent>.op_Implicit(UBoxComponent.StaticClass());
		FTransform transform = UiModelActorComponent.Actor.GetTransform();
		UActorComponent val2 = actor.AddComponentByClass(val, true, ref transform, false, default(FName));
		CollisionComponent = (UBoxComponent)(object)((val2 is UBoxComponent) ? val2 : null);
		((UActorComponent)CollisionComponent).SetTickableWhenPaused(true);
		CollisionComponent.SetBoxExtent(new FVector(35f, 35f, 35f), false);
		FVector val3 = UiModelActorComponent.Actor.K2_GetActorLocation();
		float z = UiModelActorComponent.Actor.GetActorScale3D().Z;
		val3.Z += 35f * z;
		FHitResult val4 = new FHitResult();
		((USceneComponent)CollisionComponent).K2_SetWorldLocation(val3, false, ref val4, false);
		((UPrimitiveComponent)CollisionComponent).SetCollisionEnabled((ECollisionEnabled)1);
		((UPrimitiveComponent)CollisionComponent).SetCollisionObjectType((ECollisionChannel)3);
		((UPrimitiveComponent)CollisionComponent).SetCollisionResponseToAllChannels((ECollisionResponse)2);
	}
}
