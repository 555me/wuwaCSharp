using System;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public interface ISocketTrackingInfo
{
	WeakReference<USceneComponent> TargetComponent { get; set; }

	FName SocketName { get; set; }
}
