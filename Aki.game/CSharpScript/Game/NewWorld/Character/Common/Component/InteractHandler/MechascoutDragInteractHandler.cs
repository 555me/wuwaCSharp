using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.SceneItem;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.InteractHandler;

public class MechascoutDragInteractHandler : ManipulateInteractHandlerBase
{
	public MechascoutDragInteractHandler(IManipulateInteractContext context)
		: base(context)
	{
	}

	public override bool Start()
	{
		if (!Context.CheckBeforeInteract((EExploreSkillInteractType)8))
		{
			return false;
		}
		Context.SelectedTargetInternal = Context.ChooseTargetOnStartSkill ?? Context.BestTargetInternal;
		Context.Interacting = true;
		Context.SelectedTargetInternal?.TryChangeManipulateInteractPointState(SceneItemExploreInteractComponent.EManipulateInteractPointState.Interacting);
		return true;
	}

	public override void End()
	{
		Context.Interacting = false;
		Context.SelectedTargetInternal?.TryChangeManipulateInteractPointState(SceneItemExploreInteractComponent.EManipulateInteractPointState.Normal);
		Context.RequestInteractAction();
	}
}
