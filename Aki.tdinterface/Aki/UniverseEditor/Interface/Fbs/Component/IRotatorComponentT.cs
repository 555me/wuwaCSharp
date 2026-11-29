using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRotatorComponentT
{
	public bool Disabled { get; set; }

	public string Content { get; set; }

	public string Icon { get; set; }

	public IVectorInfoT RotatorSpeed { get; set; }

	public IVectorInfoT LocationOffset { get; set; }

	public IVectorInfoT RotationOffset { get; set; }

	public IVectorInfoT RotationMapping { get; set; }

	public bool IsLocalSpace { get; set; }

	public int EntityId { get; set; }

	public bool IsRotatorSelf { get; set; }

	public IEventRotatorT InteractAction { get; set; }

	public bool IsLockZ { get; set; }

	public bool IsRecovery { get; set; }

	public byte NullMask { get; set; }

	public IRotatorComponentT()
	{
		Disabled = false;
		Content = null;
		Icon = null;
		RotatorSpeed = null;
		LocationOffset = null;
		RotationOffset = null;
		RotationMapping = null;
		IsLocalSpace = false;
		EntityId = 0;
		IsRotatorSelf = false;
		InteractAction = null;
		IsLockZ = false;
		IsRecovery = false;
		NullMask = 0;
	}
}
