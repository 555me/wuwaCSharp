using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class ModifyRoleSpeedCommand : IDropCatchCommand
{
	public void Execute(ICommandContext context, object? @params)
	{
		IModifyRoleSpeedCommandParams modifyRoleSpeedCommandParams = (IModifyRoleSpeedCommandParams)@params;
		DropCatchGameplayAttribute dropCatchGameplayAttribute = context.GetLogicContext().GetGameplayRoleMgr().GetRole()?.GetSpeedAttr();
		if (dropCatchGameplayAttribute == null)
		{
			Log.Instance.Error((ELogModule)324, (ELogAuthor)88, "角色速度属性不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		DropCatchGameplayModifierMgr gameplayModifierMgr = context.GetLogicContext().GetGameplayModifierMgr();
		int modifierId = gameplayModifierMgr.AddModifierToAttr(dropCatchGameplayAttribute, modifyRoleSpeedCommandParams.Type, modifyRoleSpeedCommandParams.Value, modifyRoleSpeedCommandParams.Duration);
		if (modifyRoleSpeedCommandParams.Source == EDropCatchCommandSource.Skill)
		{
			gameplayModifierMgr.AddSkillModifier(dropCatchGameplayAttribute, modifierId);
		}
	}
}
