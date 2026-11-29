using AkiClient.Game.Aki.Data.Fight.Struct;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public interface IFollowShooterAttachStrategy
{
	void OnAttach(USceneComponent sceneComponent, SLockOnFollowShooterAttachmentRule attachmentRule, USceneComponent targetComponent);

	void OnDetach(USceneComponent sceneComponent, SLockOnFollowShooterAttachmentRule attachmentRule);

	float? UpdateTransform(USceneComponent sceneComponent, IUpdateRotationParams @params);
}
