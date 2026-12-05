using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Actor;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDragActorPlayConfigT
{
	public IActorRefT DraggableActor { get; set; }

	public string DragAkEvent { get; set; }

	public int EffectSplineEntityId { get; set; }

	public int SplineEntityId { get; set; }

	public string Sequence { get; set; }

	public float MaxPlaySpeed { get; set; }

	public float Stiffness { get; set; }

	public float Damping { get; set; }

	public List<IDragActorPlayKeyPointConfigT> KeyPoints { get; set; }

	public string DraggableActorEffectDa { get; set; }

	public bool IgnoreRotation { get; set; }

	public IConditionGroupT Condition { get; set; }

	public EDragHintType DragHintType { get; set; }

	public byte NullMask { get; set; }

	public IDragActorPlayConfigT()
	{
		DraggableActor = null;
		DragAkEvent = null;
		EffectSplineEntityId = 0;
		SplineEntityId = 0;
		Sequence = null;
		MaxPlaySpeed = 0f;
		Stiffness = 0f;
		Damping = 0f;
		KeyPoints = null;
		DraggableActorEffectDa = null;
		IgnoreRotation = false;
		Condition = null;
		DragHintType = EDragHintType.Horizontal;
		NullMask = 0;
	}
}
