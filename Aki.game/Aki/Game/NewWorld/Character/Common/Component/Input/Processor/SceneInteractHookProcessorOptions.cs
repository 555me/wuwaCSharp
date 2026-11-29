namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor;

public readonly record struct SceneInteractHookProcessorOptions(float SkillLaunchTimeoutMs, float SessionLifetimeWarningMs, ESceneInteractHookSkillLifetimeMode SkillLifetimeMode);
