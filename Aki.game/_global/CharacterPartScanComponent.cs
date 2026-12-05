using System;
using CSharpScript.Game.Effect;
using UnrealEngine;

public class CharacterPartScanComponent : EntityComponent
{
	private CharacterPartComponent? PartComponent;

	private CharacterActorComponent? ActorComponent;

	private CharRenderingComponent? RenderingComponent;

	public override bool NeedInitInternal => true;

	protected override bool OnInit()
	{
		PartComponent = ((EntityComponent)this).Entity.GetComponent<CharacterPartComponent>();
		ActorComponent = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		RenderingComponent = ActorComponent.Actor.CharRenderingComponent;
		return true;
	}

	public void ShowScanEffect()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		if (!PartComponent.IsMultiPart)
		{
			return;
		}
		CharacterPart[] parts = PartComponent.Parts;
		foreach (CharacterPart characterPart in parts)
		{
			if (characterPart != null && characterPart.ScanEffect != null && characterPart?.ScanEffect != "None")
			{
				int id = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.GameInstance, new Nullable(new FTransformDouble()), characterPart.ScanEffect, "[CharacterPartScanComponent.ShowScanEffect]", new EffectContext(((ObjectBase)((EntityComponent)this).Entity).Id));
				if (EffectSystem.Instance.IsValid(id))
				{
					OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(id);
					if (effectActor.IsValid())
					{
						effectActor.K2_AttachToComponent((USceneComponent?)(object)((ACharacter)ActorComponent.Actor).Mesh, characterPart.ScanEffectSocketName, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, bWeldSimulatedBodies: false);
					}
				}
			}
			if (characterPart.ScanMaterialEffect != null && RenderingComponent != null && RenderingComponent.CheckInit())
			{
				RenderingComponent.AddMaterialControllerData((UObject?)(object)characterPart.ScanMaterialEffect);
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterPartScanComponent characterPartScanComponent = (CharacterPartScanComponent)(object)componentTemplate;
		if (characterPartScanComponent.PartComponent == null)
		{
			PartComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PartComponent), "PartComponent"))
		{
			return false;
		}
		if (characterPartScanComponent.ActorComponent == null)
		{
			ActorComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComponent), "ActorComponent"))
		{
			return false;
		}
		if (characterPartScanComponent.RenderingComponent == null)
		{
			RenderingComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RenderingComponent), "RenderingComponent"))
		{
			return false;
		}
		return true;
	}
}
