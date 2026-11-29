using AkiClient.Game.Aki.Render.RuntimeBP.Interaction;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class CharSceneInteraction : CharRenderBase
{
	protected TsBaseCharacter? OwnerCharacter;

	protected SceneCharacterInteraction? CharacterInteraction;

	public override void Start()
	{
		base.Start();
		OwnerCharacter = ((UActorComponent)RenderComponent).GetOwner() as TsBaseCharacter;
		CharacterInteraction = null;
		PossCharacter(RenderComponent.InteractionConfig);
		OnInitSuccess();
	}

	public override void Update()
	{
		if (CharacterInteraction != null)
		{
			CharacterInteraction.Update(GetDeltaTime());
		}
	}

	public override void Destroy()
	{
		UnpossCharacter();
		base.Destroy();
	}

	public bool GetIsPossed()
	{
		return CharacterInteraction != null;
	}

	public void PossCharacter(PDA_InteractionPlayerConfig_C? config, float updateInternalScale = 1f)
	{
		if (config != null && OwnerCharacter != null)
		{
			CharacterInteraction = new SceneCharacterInteraction();
			CharacterInteraction.Start(OwnerCharacter, config, updateInternalScale);
		}
	}

	public void UnpossCharacter()
	{
		if (CharacterInteraction != null)
		{
			CharacterInteraction.Destroy();
			CharacterInteraction = null;
		}
	}

	public override int GetComponentId()
	{
		return 5;
	}

	public override string GetStatName()
	{
		return "CharSceneInteraction";
	}

	public bool GetInWater(float depthThreshold)
	{
		if (CharacterInteraction != null)
		{
			if (CharacterInteraction.GetInWater())
			{
				return CharacterInteraction.GetWaterDepth() > (double)depthThreshold;
			}
			return false;
		}
		return false;
	}

	public double GetWaterHitLocationZ()
	{
		if (CharacterInteraction != null)
		{
			return CharacterInteraction.GetWaterHitLocationZ();
		}
		return 0.0;
	}

	public bool GetInAudioShr()
	{
		if (CharacterInteraction != null)
		{
			return CharacterInteraction.GetInAudioShr();
		}
		return false;
	}

	public FName GetAudioShrTag()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (CharacterInteraction != null)
		{
			return CharacterInteraction.GetAudioShrTag();
		}
		return FNameUtil.NONE;
	}
}
