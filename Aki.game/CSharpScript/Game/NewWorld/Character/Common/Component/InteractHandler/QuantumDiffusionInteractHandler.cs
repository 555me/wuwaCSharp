using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.InteractHandler;

public class QuantumDiffusionInteractHandler : ManipulateInteractHandlerBase
{
	public QuantumDiffusionInteractHandler(IManipulateInteractContext context)
		: base(context)
	{
	}

	public override bool Start()
	{
		if (!Context.CheckBeforeInteract((EExploreSkillInteractType)6))
		{
			return false;
		}
		Context.SelectedTargetInternal = Context.ChooseTargetOnStartSkill ?? Context.BestTargetInternal;
		Context.RequestInteractAction();
		return true;
	}

	public override void End()
	{
	}
}
