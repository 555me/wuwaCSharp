using System;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowUseSkillAction : LevelFlowActionBase
{
	private int EntityId;

	private int SkillId;

	public LevelFlowUseSkillAction Init(int entityId, int skillId)
	{
		EntityId = entityId;
		SkillId = skillId;
		return this;
	}

	protected override void OnExecute()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(EntityId);
		if (component == null)
		{
			Log.Instance.Error((ELogModule)275, (ELogAuthor)59, $"LevelFlowUseSkillAction OnExecute entityId: {EntityId} not found BaseSkillComponent", default(ReadOnlySpan<(string, object)>));
			FinishExecute(isSuccess: false);
		}
		else
		{
			component.BeginSkillAsync(SkillId, new SkillParam
			{
				Reason = "LevelFlowUseSkillAction"
			});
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
		instance.Info((ELogModule)275, (ELogAuthor)59, "执行行为", (ReadOnlySpan<(string, object)>)buffer);
	}
}
