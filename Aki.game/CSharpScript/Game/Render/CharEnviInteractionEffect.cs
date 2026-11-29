using UnrealEngine;

namespace CSharpScript.Game.Render;

public class CharEnviInteractionEffect : CharRenderBase
{
	public UKuroEnviInteractionComponent? EnviInteractionComponent;

	public override void Start()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if (EnviInteractionComponent == null)
		{
			AActor owner = ((UActorComponent)GetRenderingComponent()).GetOwner();
			TSubclassOf<UActorComponent> val = TSubclassOf<UActorComponent>.op_Implicit(UKuroEnviInteractionComponent.StaticClass());
			FTransform val2 = new FTransform();
			UActorComponent val3 = owner.AddComponentByClass(val, false, ref val2, false, default(FName));
			EnviInteractionComponent = (UKuroEnviInteractionComponent?)(object)((val3 is UKuroEnviInteractionComponent) ? val3 : null);
		}
		if (EnviInteractionComponent != null)
		{
			EnviInteractionComponent.bCalEnviInteractionData = true;
			EnviInteractionComponent.RegisterComponentToSystem();
			EnviInteractionComponent.bUpdateWaterEID = false;
			FVector rayToOffset = EnviInteractionComponent.RayToOffset;
			rayToOffset.Z = -3000f;
			EnviInteractionComponent.RayToOffset = rayToOffset;
		}
		OnInitSuccess();
	}

	public override void Destroy()
	{
		if (EnviInteractionComponent != null)
		{
			AActor owner = ((UActorComponent)EnviInteractionComponent).GetOwner();
			if (owner != null)
			{
				owner.K2_DestroyComponent((UActorComponent)(object)EnviInteractionComponent);
			}
		}
	}

	public override string GetStatName()
	{
		return "CharEnviInteractionEffect";
	}

	public override int GetComponentId()
	{
		return 15;
	}
}
