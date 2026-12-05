using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.SceneItem;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.InteractHandler;

public interface IManipulateInteractContext
{
	BaseTagComponent TagComp { get; }

	CharacterBuffComponent BuffComp { get; }

	CharacterActorComponent ActorComp { get; }

	CreatureDataComponent CreatureDataComp { get; }

	string? EffectPath { get; }

	SceneItemExploreInteractComponent? ChooseTargetOnStartSkill { get; }

	SceneItemExploreInteractComponent? BestTargetInternal { get; }

	bool CurrentPointLegal { get; }

	bool Interacting { get; set; }

	SceneItemExploreInteractComponent? SelectedTargetInternal { get; set; }

	long? CurBuffId { get; set; }

	bool CheckBeforeInteract(EExploreSkillInteractType type);

	void RequestInteractAction();

	void SpawnEffect();
}
