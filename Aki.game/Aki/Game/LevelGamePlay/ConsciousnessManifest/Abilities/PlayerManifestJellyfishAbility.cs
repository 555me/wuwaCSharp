using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;
using CSharpScript.Game.LevelEntityAbility;
using CSharpScript.Game.Render;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest.Abilities;

public sealed class PlayerManifestJellyfishAbility : PlayerManifestAbilityBase
{
	public override bool NeedTickInternal => true;

	public PlayerManifestJellyfishAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	public override void OnActivated(Entity entity)
	{
		UpdateMpc(Component.Context, enabled: true);
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		UpdateMpc(Component.Context, enabled: true);
	}

	public override void OnDeactivated(Entity entity)
	{
		UpdateMpc(Component.Context, enabled: false);
	}

	private static void UpdateMpc(ConsciousnessManifestContext context, bool enabled)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (context.ActiveProfile is PDA_ConsciousnessManifestJellyfishProfile_C pDA_ConsciousnessManifestJellyfishProfile_C)
		{
			UMaterialParameterCollection sceneInteractionMaterialParameterCollection = RenderDataManager.Instance.GetSceneInteractionMaterialParameterCollection();
			if (sceneInteractionMaterialParameterCollection != null && ((UnrealObject)sceneInteractionMaterialParameterCollection).IsValid())
			{
				UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)GlobalData.World, sceneInteractionMaterialParameterCollection, pDA_ConsciousnessManifestJellyfishProfile_C.MpcRadiusParameter, enabled ? context.CurrentScanRadius : 0f);
			}
		}
	}
}
