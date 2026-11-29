using System;
using CSharpScript.Game.Common.Event;

public class SyncHateFromPlayerHandler : AiHateHandlerBase
{
	[StaticVariableRuleIgnore]
	private static readonly int TauntValue = 100;

	private int CurTarget;

	public SyncHateFromPlayerHandler(AiHateList owner)
		: base(owner)
	{
	}

	public override void Init()
	{
		base.Init();
		if (!EventSystem.Instance.HasWithTarget(SceneTeam.Cur, EEventName.CharSetShowTarget, (Delegate)new Action<int, string, bool>(OnCharSetShowTarget)))
		{
			EventSystem.Instance.AddWithTarget(SceneTeam.Cur, EEventName.CharSetShowTarget, (Delegate)new Action<int, string, bool>(OnCharSetShowTarget));
			EventSystem.Instance.AddWithTarget(SceneTeam.Cur, EEventName.CharEndShowTarget, (Delegate)new Action<int, string, bool>(OnCharEndShowTarget));
		}
	}

	public override void Clear()
	{
		if (EventSystem.Instance.HasWithTarget(SceneTeam.Cur, EEventName.CharSetShowTarget, (Delegate)new Action<int, string, bool>(OnCharSetShowTarget)))
		{
			EventSystem.Instance.RemoveWithTarget(SceneTeam.Cur, EEventName.CharSetShowTarget, (Delegate)new Action<int, string, bool>(OnCharSetShowTarget));
			EventSystem.Instance.RemoveWithTarget(SceneTeam.Cur, EEventName.CharEndShowTarget, (Delegate)new Action<int, string, bool>(OnCharEndShowTarget));
		}
		if (CurTarget != 0)
		{
			Owner.AddTauntToEntity(CurTarget, TauntValue * -1, EAddHatredReason.SyncFromPlayer);
		}
		CurTarget = 0;
		base.Clear();
	}

	private void OnCharSetShowTarget(int targetId, string targetSocket, bool isHardLock)
	{
		if (targetId != CurTarget)
		{
			if (CurTarget != 0)
			{
				Owner.AddTauntToEntity(CurTarget, TauntValue * -1, EAddHatredReason.SyncFromPlayer);
			}
			if (targetId != 0)
			{
				Owner.AddTauntToEntity(targetId, TauntValue, EAddHatredReason.SyncFromPlayer);
			}
			CurTarget = targetId;
		}
	}

	private void OnCharEndShowTarget(int targetId, string targetSocket, bool isHardLock)
	{
		if (targetId == CurTarget)
		{
			if (CurTarget != 0)
			{
				Owner.AddTauntToEntity(CurTarget, TauntValue * -1, EAddHatredReason.SyncFromPlayer);
			}
			CurTarget = 0;
		}
	}
}
