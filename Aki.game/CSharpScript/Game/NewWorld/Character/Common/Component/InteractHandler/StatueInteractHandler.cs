using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.SceneItem;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.InteractHandler;

public class StatueInteractHandler : ManipulateInteractHandlerBase
{
	public StatueInteractHandler(IManipulateInteractContext context)
		: base(context)
	{
	}

	public override bool Start()
	{
		Context.SelectedTargetInternal = Context.ChooseTargetOnStartSkill ?? Context.BestTargetInternal;
		if (!Context.CheckBeforeInteract((EExploreSkillInteractType)1))
		{
			return false;
		}
		Context.Interacting = true;
		Context.SelectedTargetInternal?.TryChangeManipulateInteractPointState(SceneItemExploreInteractComponent.EManipulateInteractPointState.Interacting);
		ApplyInteractBuff();
		return true;
	}

	public override void End()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		SceneItemExploreInteractComponent curTarget = Context.SelectedTargetInternal;
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			Context.Interacting = false;
			curTarget?.EndInteractPullStatue();
			RemoveInteractBuffImmediate();
		}), 200f, (Stat)null, (string)null, true, 1f);
		curTarget?.TryChangeManipulateInteractPointState(SceneItemExploreInteractComponent.EManipulateInteractPointState.Normal);
		curTarget?.MoveToOutlet();
		Context.SelectedTargetInternal = null;
	}
}
