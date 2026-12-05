using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.TowerDefenseEvent;
using CSharpScript.Game.Module.TrapDefense;

public class TowerDefenseSubController : KscSubControllerBase
{
	protected override void OnInit()
	{
		TowerDefensePlayerController.OnInit();
	}

	protected override void OnClear()
	{
		TowerDefensePlayerController.OnClear();
	}

	protected override void OnTick(float delta)
	{
		TowerDefenseEventController.Instance.ControllerTick(delta);
	}

	protected override void CreateModel()
	{
		SubModel = new TowerDefenseSubModel();
	}

	public override bool IsTargetMap(int instSubType)
	{
		return instSubType == 37;
	}

	protected override void OnInitMap()
	{
		TowerDefenseEventController.Instance.InitMap();
	}

	protected override void OnWorldDone()
	{
		TowerDefensePlayerController.OnStart();
		TowerDefenseInputController.OnStart();
		TrapDefensePsFeedbackManager.Initialize();
		TrapDefenseBattleGuideManager.Initialize();
		TowerDefenseEventController.Instance.OnWorldDone();
	}

	protected override void OnWorldReset()
	{
		TowerDefenseEventController.Instance.OnWorldReset();
		TowerDefensePlayerController.OnStop();
		TowerDefenseInputController.OnStop();
		TrapDefensePsFeedbackManager.Clear();
		TrapDefenseBattleGuideManager.Clear();
	}

	public override void OnEntityRemoved(KscRemoveContext context, Dictionary<long, SimpleCombatEntityDieContext> protoContexts)
	{
		TowerDefenseEventController.Instance.OnEntityRemoved(context, protoContexts);
	}

	protected override void CreateEntityFilter()
	{
		RedirectFilter = TowerDefenseEventController.Instance.EntityRedirectFilter;
	}

	protected override void AddKscPlayerEntity()
	{
	}
}
