using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventPlayPlayerRoleMontage : LevelEventBase
{
	private int ExecutionGeneration;

	private LevelPlayRoleMontage? Player;

	private int MontageSessionId;

	public LevelEventPlayPlayerRoleMontage(int id)
		: base(id)
	{
	}

	protected override void ExecuteInGm(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		FinishExecute(value: true);
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		CancelPendingPlay();
		PlayPlayerRoleMontage val = (PlayPlayerRoleMontage)(object)((inParams is PlayPlayerRoleMontage) ? inParams : null);
		if (val == null)
		{
			FinishExecute(value: false);
			return;
		}
		IPlayerRoleMontageControl config = val.Config;
		if (!(config is IPlayerRoleMontageStop))
		{
			IPlayerRoleMontagePlay val2 = (IPlayerRoleMontagePlay)(object)((config is IPlayerRoleMontagePlay) ? config : null);
			if (val2 != null)
			{
				ExecutePlay(val2, BaseContext ?? context);
				return;
			}
			Log.Instance.Error((ELogModule)122, (ELogAuthor)27, "播放玩家角色蒙太奇的操作配置无效", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
		}
		else
		{
			LevelPlayRoleMontage.StopOnCurrent();
			FinishExecute(value: true);
		}
	}

	private void ExecutePlay(IPlayerRoleMontagePlay config, GeneralContext context)
	{
		LevelPlayRoleMontageParam param = new LevelPlayRoleMontageParam
		{
			MontageId = config.MontageId,
			IsAbpMontage = (config.IsAbpMontage == true),
			FaceExpressionId = config.FaceExpressionId,
			LoopDuration = config.LoopDuration,
			RepeatTimes = config.RepeatTimes,
			CanBeInterruptedByInput = config.CanBeInterruptedByInput
		};
		if (IsAsync)
		{
			int num = LevelPlayRoleMontage.PlayOnCurrent(param, context, null);
			FinishExecute(num != 0);
			return;
		}
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object player;
		if (getCurrentEntity == null)
		{
			player = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			player = ((entity == null) ? null : ((Entity)entity).GetComponent<CharacterAnimationComponent>()?.GetLevelPlayRoleMontage());
		}
		Player = (LevelPlayRoleMontage?)player;
		if (Player == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)27, "播放玩家角色蒙太奇时当前操控角色没有动画组件", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
			return;
		}
		int generation = ExecutionGeneration;
		int montageSessionId = Player.Play(param, context, (bool success) =>
		{
			if (generation == ExecutionGeneration)
			{
				ExecutionGeneration++;
				Player = null;
				MontageSessionId = 0;
				FinishExecute(success);
			}
		});
		if (generation == ExecutionGeneration)
		{
			MontageSessionId = montageSessionId;
		}
	}

	private void CancelPendingPlay()
	{
		ExecutionGeneration++;
		LevelPlayRoleMontage player = Player;
		int montageSessionId = MontageSessionId;
		Player = null;
		MontageSessionId = 0;
		if (montageSessionId != 0)
		{
			player?.StopBySession(montageSessionId, "同步行为结束或被回收");
		}
	}

	protected override void OnFinish()
	{
		CancelPendingPlay();
	}

	protected override void OnFailure()
	{
		CancelPendingPlay();
	}

	protected override void OnReset()
	{
		CancelPendingPlay();
	}
}
