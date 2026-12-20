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

	private static List<ActionInfo>? GetActions(EHookPointStage stage, IClientHookActionConfig? clientHookActionConfig)
	{
		return stage switch
		{
			EHookPointStage.ClientHook => (clientHookActionConfig != null) ? clientHookActionConfig.HookActions : null, 
			EHookPointStage.ClientMidway => (clientHookActionConfig != null) ? clientHookActionConfig.ExitHookActions : null, 
			EHookPointStage.ClientEndpoint => (clientHookActionConfig != null) ? clientHookActionConfig.FinishActions : null, 
			_ => null, 
		};
	}

	public static void ExecuteHookActions(EHookPointStage stage, GrapplingHookPointComponent grapplingHookPointComponent)
	{
		int id = ((ObjectBase)((EntityComponent)grapplingHookPointComponent).Entity).Id;
		IHookInteractType? hookInteractConfig = grapplingHookPointComponent.GetHookInteractConfig();
		ExecuteHookActions(stage, id, (hookInteractConfig != null) ? hookInteractConfig.ClientHookActionConfig : null);
	}

	public static void ExecuteHookActions(EHookPointStage stage, int entityId, IClientHookActionConfig? clientHookActionConfig)
	{
		List<ActionInfo> actions = GetActions(stage, clientHookActionConfig);
		if (actions != null && actions.Count != 0)
		{
			LevelGeneralController.Instance.ExecuteActionsNew(actions, EntityContext.Create(entityId));
		}
	}
}
