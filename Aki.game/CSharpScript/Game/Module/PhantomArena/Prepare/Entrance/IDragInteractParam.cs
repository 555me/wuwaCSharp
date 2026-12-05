using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public interface IDragInteractParam
{
	UUIDraggableComponent Draggable { get; set; }

	Action<Vector2D>? CallbackOnDrag { get; set; }

	Action? CallbackOnDown { get; set; }

	Action<Vector2D>? CallbackOnInertia { get; set; }
}
