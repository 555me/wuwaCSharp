namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class ModifyAddScoreRateCommand : IDropCatchCommand
{
	public void Execute(ICommandContext context, object? @params)
	{
		IModifyAddScoreRateCommandParams modifyAddScoreRateCommandParams = (IModifyAddScoreRateCommandParams)@params;
		DropCatchGameplayAttribute addScoreRateAttr = context.GetLogicContext().GetAddScoreRateAttr();
		DropCatchGameplayModifierMgr gameplayModifierMgr = context.GetLogicContext().GetGameplayModifierMgr();
		int modifierId = gameplayModifierMgr.AddModifierToAttr(addScoreRateAttr, modifyAddScoreRateCommandParams.Type, modifyAddScoreRateCommandParams.Value, modifyAddScoreRateCommandParams.Duration);
		if (modifyAddScoreRateCommandParams.Source == EDropCatchCommandSource.Skill)
		{
			gameplayModifierMgr.AddSkillModifier(addScoreRateAttr, modifierId);
		}
	}
}
