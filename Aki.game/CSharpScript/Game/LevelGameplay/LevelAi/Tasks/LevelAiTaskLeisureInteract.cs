using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelAi.Tasks;

public class LevelAiTaskLeisureInteract : LevelAiTask
{
	public bool CanRecordPlanProgress;

	public int Cost;

	private bool IsInit;

	public override void MakePlanExpansions(PlanningContext context, LevelAiWorldState worldState)
	{
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("LevelIndex", context.CurrentLevelIndex);
		buffer[1] = ("StepIndex", context.CurrentStepIndex);
		PrintDescription("Leisure Interact Task Make Plan Expansions", buffer);
		if (!IsInit)
		{
			Init();
		}
		CreatePlanSteps(context, worldState.MakeCopy());
	}

	public void Init()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		if (IsInit)
		{
			return;
		}
		ActionParams? val = Params;
		NpcLeisureInteract val2 = (NpcLeisureInteract)(object)((val is NpcLeisureInteract) ? val : null);
		if (val2 == null)
		{
			return;
		}
		LevelAiTask levelAiTask = null;
		ENpcLeisureInteract type = val2.Option.Type;
		if ((int)type <= 2)
		{
			levelAiTask = new LevelAiTaskSitDown();
			levelAiTask.Serialize(CharacterPlanComponent, CreatureDataComponent, Description + " SitDownTask", (ActionParams?)(object)val2);
		}
		else
		{
			Log.Instance.Warn((ELogModule)96, (ELogAuthor)51, "[LevelAiTaskLeisureInteract] 未配置正确的行为类型", new ReadOnlySpan<(string, object)>(("PbDataId", (object)CreatureDataComponent.GetPbDataId())));
		}
		if (levelAiTask != null)
		{
			if (NextNodes.Count > 0)
			{
				foreach (LevelAiStandaloneNode nextNode in NextNodes)
				{
					levelAiTask.NextNodes.Add(nextNode);
				}
				NextNodes.Clear();
			}
			NextNodes.Add(levelAiTask);
		}
		IsInit = true;
	}
}
