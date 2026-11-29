namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPhysHandleConfigT
{
	public int PhysHandleLinearDamping { get; set; }

	public int PhysHandleAngularStiffness { get; set; }

	public int PhysHandleLinearStiffness { get; set; }

	public int PhysHandleAngularDamping { get; set; }

	public IPhysHandleConfigT()
	{
		PhysHandleLinearDamping = 0;
		PhysHandleAngularStiffness = 0;
		PhysHandleLinearStiffness = 0;
		PhysHandleAngularDamping = 0;
	}
}
