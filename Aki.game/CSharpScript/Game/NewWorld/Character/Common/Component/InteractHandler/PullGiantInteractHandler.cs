using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.SceneItem;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.InteractHandler;

public class PullGiantInteractHandler : ManipulateInteractHandlerBase
{
	private const int BUFF_REMOVE_DELAY_MS = 200;

	public PullGiantInteractHandler(IManipulateInteractContext context)
		: base(context)
	{
	}

	public override bool Start()
	{
		if (!Context.CheckBeforeInteract((EExploreSkillInteractType)0))
		{
			return false;
		}
		Context.SelectedTargetInternal = Context.ChooseTargetOnStartSkill ?? Context.BestTargetInternal;
		Context.Interacting = true;
		Context.TagComp.AddTag(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.拉取巨物"]);
		Context.SelectedTargetInternal?.TryChangeManipulateInteractPointState(SceneItemExploreInteractComponent.EManipulateInteractPointState.Interacting);
		ApplyInteractBuff();
		return true;
	}

	public override void End()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		Context.Interacting = false;
		Context.TagComp.RemoveTag(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.拉取巨物"]);
		Context.SpawnEffect();
		if (Context.CurBuffId.HasValue)
		{
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				RemoveInteractBuffImmediate();
			}), 200f, (Stat)null, (string)null, true, 1f);
		}
		SceneItemExploreInteractComponent? selectedTargetInternal = Context.SelectedTargetInternal;
		if (selectedTargetInternal != null && ((EntityComponent)selectedTargetInternal).Valid)
		{
			Context.SelectedTargetInternal.TryChangeManipulateInteractPointState(SceneItemExploreInteractComponent.EManipulateInteractPointState.Normal);
		}
		Context.RequestInteractAction();
	}
}
