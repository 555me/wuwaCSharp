using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Advice;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.NewWorld.Pawn.Component;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemAdviceComponent : EntityComponent
{
	private const int REVERTIME = 3000;

	private LevelTagComponent? TagComponent;

	private TimerHandle? RevertTimer;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	protected override void OnActivate()
	{
		PawnInteractNewComponent component = ((EntityComponent)this).Entity.GetComponent<PawnInteractNewComponent>();
		if (component == null || component.GetInteractController() == null)
		{
			return;
		}
		CreatureDataComponent component2 = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		if (component2 == null)
		{
			return;
		}
		AdviceEntityData adviceInfo = component2.GetAdviceInfo();
		if (adviceInfo != null)
		{
			PawnInfoManageComponent component3 = ((EntityComponent)this).Entity.GetComponent<PawnInfoManageComponent>();
			if (component3 != null)
			{
				TagComponent = ((EntityComponent)this).Entity.GetComponent<LevelTagComponent>();
				string adviceInteractText = AdviceConfig.Instance.GetAdviceInteractText();
				adviceInteractText = adviceInteractText.Replace("{PlayerName}", adviceInfo.GetPlayerName());
				component3.PawnName = adviceInteractText;
			}
		}
	}

	public void DoInteract()
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected Obj, but got Unknown
		ClearTimer();
		if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["关卡.Common.状态.常态"]))
		{
			TagComponent.ChangeLocalLevelTag(GameplayTagDefine.EGameplayTagId["关卡.Common.状态.激活"], GameplayTagDefine.EGameplayTagId["关卡.Common.状态.常态"]);
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, GameplayTagDefine.EGameplayTagId["关卡.Common.状态.激活"], p2: false);
			ClearTimer();
			RevertTimer = TimerSystem.Instance.Delay((TTimerAction)OnInteractFinish, 3000f, (Stat)null, (string)null, true, 1f);
		}
	}

	private void OnInteractFinish(float delta)
	{
		ClearTimer();
		if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["关卡.Common.状态.激活"]))
		{
			TagComponent.ChangeLocalLevelTag(GameplayTagDefine.EGameplayTagId["关卡.Common.状态.常态"], GameplayTagDefine.EGameplayTagId["关卡.Common.状态.激活"]);
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, GameplayTagDefine.EGameplayTagId["关卡.Common.状态.常态"], p2: true);
		}
	}

	private void ClearTimer()
	{
		if (RevertTimer != null)
		{
			TimerSystem.Instance.Remove(RevertTimer);
			RevertTimer = null;
		}
	}

	protected override bool OnEnd()
	{
		ClearTimer();
		return true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemAdviceComponent sceneItemAdviceComponent = (SceneItemAdviceComponent)(object)componentTemplate;
		if (sceneItemAdviceComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (sceneItemAdviceComponent.RevertTimer == null)
		{
			RevertTimer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RevertTimer), "RevertTimer"))
		{
			return false;
		}
		return true;
	}
}
