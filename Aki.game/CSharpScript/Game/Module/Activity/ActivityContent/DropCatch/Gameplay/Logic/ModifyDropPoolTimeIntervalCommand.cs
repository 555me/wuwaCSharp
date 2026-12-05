using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class ModifyDropPoolTimeIntervalCommand : IDropCatchCommand
{
	public void Execute(ICommandContext context, object? @params)
	{
		IModifyDropPoolTimeInterval[] modifiers = ((IModifyDropPoolTimeIntervalCommandParams)@params).Modifiers;
		foreach (IModifyDropPoolTimeInterval modifyDropPoolTimeInterval in modifiers)
		{
			if (!modifyDropPoolTimeInterval.PoolId.HasValue)
			{
				foreach (IDropPoolRuntime value in context.GetLogicContext().GetGameplayDropItemMgr().GetDropPools()
					.Values)
				{
					DropCatchGameplayAttribute spawnTimeInterval = value.SpawnTimeInterval;
					if (spawnTimeInterval == null)
					{
						Log.Instance.Error((ELogModule)324, (ELogAuthor)88, "掉落池时间间隔属性不存在", new ReadOnlySpan<(string, object)>(("PoolId", (object)modifyDropPoolTimeInterval.PoolId)));
					}
					else
					{
						context.GetLogicContext().GetGameplayModifierMgr().AddModifierToAttr(spawnTimeInterval, modifyDropPoolTimeInterval.Type, modifyDropPoolTimeInterval.Value, modifyDropPoolTimeInterval.Duration);
					}
				}
			}
			else
			{
				DropCatchGameplayAttribute spawnTimeIntervalAttrByPoolId = context.GetLogicContext().GetGameplayDropItemMgr().GetSpawnTimeIntervalAttrByPoolId(modifyDropPoolTimeInterval.PoolId.Value);
				if (spawnTimeIntervalAttrByPoolId == null)
				{
					Log.Instance.Error((ELogModule)324, (ELogAuthor)88, "掉落池时间间隔属性不存在", new ReadOnlySpan<(string, object)>(("PoolId", (object)modifyDropPoolTimeInterval.PoolId)));
				}
				else
				{
					context.GetLogicContext().GetGameplayModifierMgr().AddModifierToAttr(spawnTimeIntervalAttrByPoolId, modifyDropPoolTimeInterval.Type, modifyDropPoolTimeInterval.Value, modifyDropPoolTimeInterval.Duration);
				}
			}
		}
	}
}
