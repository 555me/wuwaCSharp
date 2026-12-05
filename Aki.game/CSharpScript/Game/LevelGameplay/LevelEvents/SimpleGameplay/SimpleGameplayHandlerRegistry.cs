using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.LevelEvents.SimpleGameplay.Handlers;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents.SimpleGameplay;

public class SimpleGameplayHandlerRegistry : IStaticVariableResetter
{
	public static SimpleGameplayHandlerMap<ISimpleGameplayOpenHandler>? Open;

	private static void RegisterAllGenerated()
	{
		Open.Register(new DragActorOpenHandler());
	}

	static SimpleGameplayHandlerRegistry()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Open = new SimpleGameplayHandlerMap<ISimpleGameplayOpenHandler>();
		RegisterAllGenerated();
	}

	public static void ResetStaticDefaultValue()
	{
		Open = null;
	}

	public static void RegisterOpen<TConfig>(ISimpleGameplayOpenHandler<TConfig> handler) where TConfig : IUiGame
	{
		Open?.Register(handler);
	}
}
