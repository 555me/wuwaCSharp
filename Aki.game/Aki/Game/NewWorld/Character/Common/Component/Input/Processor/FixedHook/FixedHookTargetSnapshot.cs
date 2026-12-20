using Aki.TDConfigMgr.Component;
using UnrealEngine;

namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor.FixedHook;

public readonly record struct FixedHookTargetSnapshot(FVectorDouble HookLocation, FVectorDouble BurrowTargetPos, int OwnerEntityId, int EntityId, long SessionToken, IMechHookAcceleration? MechHookAcceleration, long? HookEffectBuffId = null, int SkillId = 0);
