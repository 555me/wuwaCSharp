using Aki.UniverseEditor.Interface.Fbs.Physics;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPhysicsConstraintComponentT
{
	public bool Disabled { get; set; }

	public string EffectPath { get; set; }

	public TPhysicsAttachTargetUnion AttachTarget { get; set; }

	public IPhysicsAngularLimitT AngularLimit { get; set; }

	public float DampingCoefficient { get; set; }

	public byte NullMask { get; set; }

	public IPhysicsConstraintComponentT()
	{
		Disabled = false;
		EffectPath = null;
		AttachTarget = null;
		AngularLimit = null;
		DampingCoefficient = 0f;
		NullMask = 0;
	}
}
