using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteract;

namespace Aki.Game.LevelGamePlay.SceneInteractHook;

internal sealed class HookInteractionDefinition(HookSharedConfig sharedConfig, IReadOnlyList<HookInteractionCapability> capabilities)
{
	public HookSharedConfig SharedConfig { get; } = sharedConfig;

	public IReadOnlyList<HookInteractionCapability> Capabilities { get; } = capabilities;

	public HookInteractionCapability? GetCapability(ESceneInteractType interactType)
	{
		return NoLinq.FirstOrDefault<HookInteractionCapability>((IEnumerable<HookInteractionCapability>)Capabilities, (Func<HookInteractionCapability, bool>)((HookInteractionCapability capability) => capability.InteractType == interactType));
	}

	public HookInteractionCapability? GetCapability(EHookInteractorForm form)
	{
		return NoLinq.FirstOrDefault<HookInteractionCapability>((IEnumerable<HookInteractionCapability>)Capabilities, (Func<HookInteractionCapability, bool>)((HookInteractionCapability capability) => capability.RequiredForm == form));
	}

	public bool HasCapability(ESceneInteractType interactType)
	{
		return GetCapability(interactType) != null;
	}
}
