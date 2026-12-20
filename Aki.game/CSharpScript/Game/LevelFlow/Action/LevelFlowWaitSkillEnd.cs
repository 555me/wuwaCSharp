using System;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowWaitSkillEnd : LevelFlowActionBase
{
	private int SkillId;

	private int EntityId;

	public LevelFlowWaitSkillEnd Init(int skillId, int entityId)
	{
		SkillId = skillId;
		EntityId = entityId;
		return this;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int, int>(EEventName.OnSkillEnd, OnSkillEnd);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int, int>(EEventName.OnSkillEnd, OnSkillEnd);
	}

	private void OnSkillEnd(int entityId, int skillId)
	{
		if (skillId == SkillId && entityId == EntityId)
		{
			FinishExecute(isSuccess: true);
		}
	}

	protected override void LogExecuteInfo()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("ActionId", ActionId);
		buffer[1] = ("ActionName", GetType().Name);
		buffer[2] = ("EntityId", EntityId);
		buffer[3] = ("SkillId", SkillId);
		instance.Info((ELogModule)278, (ELogAuthor)59, "执行行为", (ReadOnlySpan<(string, object)>)buffer);
	}
}
