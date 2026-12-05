using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class DragInteractParam : IDragInteractParam
{
	public UUIDraggableComponent Draggable { get; set; }

	public Action<Vector2D>? CallbackOnDrag { get; set; }

	public Action? CallbackOnDown { get; set; }

	public Action<Vector2D>? CallbackOnInertia { get; set; }
}
