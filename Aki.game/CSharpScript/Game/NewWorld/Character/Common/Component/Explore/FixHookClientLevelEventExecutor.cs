using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.Character.Custom.Components;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Explore;

public class FixHookClientLevelEventExecutor
{
	public enum EHookPointStage
	{
		ClientHook,
		ClientMidway,
		ClientEndpoint
	}

	private static List<ActionInfo>? GetActions(EHookPointStage stage, IHookInteractType? hookInteractConfig = null)
	{
		switch (stage)
		{
		case EHookPointStage.ClientHook:
		{
			if (hookInteractConfig == null)
			{
				return null;
			}
			IClientHookActionConfig clientHookActionConfig3 = hookInteractConfig.ClientHookActionConfig;
			if (clientHookActionConfig3 == null)
			{
				return null;
			}
			return clientHookActionConfig3.HookActions;
		}
		case EHookPointStage.ClientMidway:
		{
			if (hookInteractConfig == null)
			{
				return null;
			}
			IClientHookActionConfig clientHookActionConfig2 = hookInteractConfig.ClientHookActionConfig;
			if (clientHookActionConfig2 == null)
			{
				return null;
			}
			return clientHookActionConfig2.ExitHookActions;
		}
		case EHookPointStage.ClientEndpoint:
		{
			if (hookInteractConfig == null)
			{
				return null;
			}
			IClientHookActionConfig clientHookActionConfig = hookInteractConfig.ClientHookActionConfig;
			if (clientHookActionConfig == null)
			{
				return null;
			}
			return clientHookActionConfig.FinishActions;
		}
		default:
			return null;
		}
	}

	public static void ExecuteHookActions(EHookPointStage stage, GrapplingHookPointComponent grapplingHookPointComponent)
	{
		IHookInteractType hookInteractConfig = grapplingHookPointComponent.GetHookInteractConfig();
		List<ActionInfo> actions = GetActions(stage, hookInteractConfig);
		if (actions != null && actions.Count != 0)
		{
			int id = ((ObjectBase)((EntityComponent)grapplingHookPointComponent).Entity).Id;
			LevelGeneralController.Instance.ExecuteActionsNew(actions, EntityContext.Create(id));
		}
	}
}
