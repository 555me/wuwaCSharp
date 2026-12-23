using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.Point;

namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor;

public abstract class SceneInteractHookSessionBase<TPoint>(long token, int pointId, int skillId, long serverEntityId, TPoint point, SceneInteractCommitContext commitContext) where TPoint : class, IEntitySceneInteractPoint
{
	public long Token { get; } = token;

	public int PointId { get; } = pointId;

	public int SkillId { get; } = skillId;

	public long ServerEntityId { get; } = serverEntityId;

	public TPoint Point { get; } = point;

	public SceneInteractCommitContext CommitContext { get; } = commitContext;

	public ESceneInteractHookSessionState State { get; private set; }

	public bool SkillStarted { get; private set; }

	public bool RoleEventsSubscribed { get; private set; }

	public bool PointActivated { get; private set; }

	public bool PointEnded { get; private set; }

	public bool EndedWhileLaunching { get; private set; }

	public bool InterruptedWhileLaunching { get; private set; }

	public bool EndSkillAfterLaunch { get; private set; }

	public string? LaunchInterruptReason { get; private set; }

	public TimerHandle? SessionLifetimeWarningWatchdog { get; set; }

	public TimerHandle? SkillLaunchWatchdog { get; set; }

	public void BeginSkillLaunch()
	{
		State = ESceneInteractHookSessionState.LaunchingSkill;
	}

	public void Activate()
	{
		State = ESceneInteractHookSessionState.Active;
	}

	public void MarkSkillStarted()
	{
		SkillStarted = true;
	}

	public bool TryMarkRoleEventsSubscribed()
	{
		if (RoleEventsSubscribed)
		{
			return false;
		}
		RoleEventsSubscribed = true;
		return true;
	}

	public bool TryConsumeRoleEventsSubscribed()
	{
		if (!RoleEventsSubscribed)
		{
			return false;
		}
		RoleEventsSubscribed = false;
		return true;
	}

	public bool TryMarkPointActivated()
	{
		if (PointActivated)
		{
			return false;
		}
		PointActivated = true;
		return true;
	}

	public void ClearPointActivated()
	{
		PointActivated = false;
	}

	public bool TryMarkPointEnded()
	{
		if (!PointActivated || PointEnded)
		{
			return false;
		}
		PointEnded = true;
		return true;
	}

	public bool TryBeginTerminal()
	{
		ESceneInteractHookSessionState state = State;
		if ((uint)(state - 3) <= 1u)
		{
			return false;
		}
		State = ESceneInteractHookSessionState.Terminalizing;
		return true;
	}

	public void Close()
	{
		State = ESceneInteractHookSessionState.Closed;
	}

	public void MarkSkillEndedWhileLaunching()
	{
		EndedWhileLaunching = true;
	}

	public void MarkSkillInterruptedWhileLaunching(bool endSkill = false, string? reason = null)
	{
		InterruptedWhileLaunching = true;
		EndSkillAfterLaunch |= endSkill;
		if (LaunchInterruptReason == null)
		{
			string text = (LaunchInterruptReason = reason);
		}
	}
}
