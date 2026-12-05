using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelAi.Tasks;

public class LevelAiTaskPlayMontage : LevelAiTask
{
	private float LoopDuration;

	private int RepeatTimes;

	private int MontagePlayId = -1;

	protected override ELevelAiNodeResult ExecuteTask()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		ActionParams? val = Params;
		PlayRegisteredMontage @params = (PlayRegisteredMontage)(object)((val is PlayRegisteredMontage) ? val : null);
		if (@params == null)
		{
			return ELevelAiNodeResult.Failed;
		}
		LoopDuration = @params.LoopDuration.GetValueOrDefault();
		RepeatTimes = @params.RepeatTimes.GetValueOrDefault();
		Entity entity = ((EntityComponent)CreatureDataComponent).Entity;
		BasePerformComponent component = entity.GetComponent<BasePerformComponent>();
		IMontageId montage = new IMontageId
		{
			IsAbp = @params.IsAbpMontage,
			MontageId = @params.MontageId
		};
		IAnimStateParam montageStateParam = component.GetMontageStateParam(montage);
		string montagePath = component.GetMontagePath(montage);
		if (montagePath == null)
		{
			return ELevelAiNodeResult.Failed;
		}
		bool hasProgress = false;
		MontagePlayId = component.VolatileMontagePlayByLoad(EPerformMode.Ecology, montagePath, montageStateParam, (UAnimMontage? val2) =>
		{
			if (val2 != null && @params.FaceExpressionId.HasValue)
			{
				Entity val3 = entity;
				((val3 != null) ? val3.GetComponent<CommonNpcPerformComponent>() : null)?.ExpressionController?.ChangeFaceForExpression(val2, @params.FaceExpressionId.Value);
			}
		}, (UAnimMontage? val2, bool _) =>
		{
			if (hasProgress)
			{
				FinishLatentTask(ELevelAiNodeResult.Succeeded);
			}
			else
			{
				hasProgress = true;
			}
		}, LoopDuration, RepeatTimes, false, false, false);
		if (hasProgress)
		{
			return ELevelAiNodeResult.Succeeded;
		}
		hasProgress = true;
		return ELevelAiNodeResult.InProgress;
	}

	protected override ELevelAiNodeResult AbortTask()
	{
		((EntityComponent)CreatureDataComponent).Entity.GetComponent<BasePerformComponent>().VolatileMontageStopByLoad(EPerformMode.Ecology, MontagePlayId, EStopMethod.BlendOut);
		return ELevelAiNodeResult.Aborted;
	}
}
