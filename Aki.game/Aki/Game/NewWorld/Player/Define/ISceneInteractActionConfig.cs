using System.Collections.Generic;
using CSharpScript.Game.Input;

namespace Aki.Game.NewWorld.Player.Define;

internal class ISceneInteractActionConfig
{
	public readonly EInputAction InputAction;

	public readonly string DefaultActionName;

	public readonly IReadOnlyDictionary<EPlayerInteractType, string>? PlayerStateOverrides;

	public ISceneInteractActionConfig(EInputAction inputAction, string defaultActionName, IReadOnlyDictionary<EPlayerInteractType, string>? playerStateOverrides = null)
	{
		InputAction = inputAction;
		DefaultActionName = defaultActionName;
		PlayerStateOverrides = playerStateOverrides;
	}
}
