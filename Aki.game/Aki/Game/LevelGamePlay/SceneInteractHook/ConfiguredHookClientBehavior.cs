using System;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using CSharpScript.Game.NewWorld.Character.Custom.Components;

namespace Aki.Game.LevelGamePlay.SceneInteractHook;

public sealed class ConfiguredHookClientBehavior(GrapplingHookPointComponent? hookPoint, IClientHookActionConfig? clientActions) : ISceneInteractHookClientBehavior
{
	public void ExecuteClientHook()
	{
		GrapplingHookPointComponent grapplingHookPointComponent = hookPoint;
		if (grapplingHookPointComponent == null || !((EntityComponent)grapplingHookPointComponent).Valid)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("State", "ClientHook");
			buffer[1] = ("ServerEntityId", grapplingHookPointComponent?.ServerEntityId);
			instance.Warn((ELogModule)76, (ELogAuthor)80, "[定点钩锁] 跳过客户端阶段, backend 无效", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("State", "ClientHook");
			buffer2[1] = ("TargetEntityId", ((ObjectBase)((EntityComponent)grapplingHookPointComponent).Entity).Id);
			buffer2[2] = ("TargetEntityConfigId", grapplingHookPointComponent.EntityConfigId);
			buffer2[3] = ("ServerEntityId", grapplingHookPointComponent.ServerEntityId);
			instance2.Info((ELogModule)76, (ELogAuthor)80, "[定点钩锁] 执行客户端阶段", (ReadOnlySpan<(string, object)>)buffer2);
			FixHookClientLevelEventExecutor.ExecuteHookActions(FixHookClientLevelEventExecutor.EHookPointStage.ClientHook, ((ObjectBase)((EntityComponent)grapplingHookPointComponent).Entity).Id, clientActions);
		}
	}

	public void ExecuteClientMidway()
	{
		GrapplingHookPointComponent grapplingHookPointComponent = hookPoint;
		if (grapplingHookPointComponent == null || !((EntityComponent)grapplingHookPointComponent).Valid)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("State", "ClientMidway");
			buffer[1] = ("ServerEntityId", grapplingHookPointComponent?.ServerEntityId);
			instance.Warn((ELogModule)76, (ELogAuthor)80, "[定点钩锁] 跳过客户端阶段, backend 无效", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("State", "ClientMidway");
			buffer2[1] = ("TargetEntityId", ((ObjectBase)((EntityComponent)grapplingHookPointComponent).Entity).Id);
			buffer2[2] = ("TargetEntityConfigId", grapplingHookPointComponent.EntityConfigId);
			buffer2[3] = ("ServerEntityId", grapplingHookPointComponent.ServerEntityId);
			instance2.Info((ELogModule)76, (ELogAuthor)80, "[定点钩锁] 执行客户端阶段", (ReadOnlySpan<(string, object)>)buffer2);
			FixHookClientLevelEventExecutor.ExecuteHookActions(FixHookClientLevelEventExecutor.EHookPointStage.ClientMidway, ((ObjectBase)((EntityComponent)grapplingHookPointComponent).Entity).Id, clientActions);
		}
	}

	public void ExecuteClientEndpoint()
	{
		GrapplingHookPointComponent grapplingHookPointComponent = hookPoint;
		if (grapplingHookPointComponent == null || !((EntityComponent)grapplingHookPointComponent).Valid)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("State", "ClientEndpoint");
			buffer[1] = ("ServerEntityId", grapplingHookPointComponent?.ServerEntityId);
			instance.Warn((ELogModule)76, (ELogAuthor)80, "[定点钩锁] 跳过客户端阶段, backend 无效", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("State", "ClientEndpoint");
			buffer2[1] = ("TargetEntityId", ((ObjectBase)((EntityComponent)grapplingHookPointComponent).Entity).Id);
			buffer2[2] = ("TargetEntityConfigId", grapplingHookPointComponent.EntityConfigId);
			buffer2[3] = ("ServerEntityId", grapplingHookPointComponent.ServerEntityId);
			instance2.Info((ELogModule)76, (ELogAuthor)80, "[定点钩锁] 执行客户端阶段", (ReadOnlySpan<(string, object)>)buffer2);
			FixHookClientLevelEventExecutor.ExecuteHookActions(FixHookClientLevelEventExecutor.EHookPointStage.ClientEndpoint, ((ObjectBase)((EntityComponent)grapplingHookPointComponent).Entity).Id, clientActions);
		}
	}
}
