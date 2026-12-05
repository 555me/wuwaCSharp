using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IStateRotationConfigT
{
	public string State { get; set; }

	public bool IsLoop { get; set; }

	public IStartRotationConfigT StartRotationConfig { get; set; }

	public string RotatePoint { get; set; }

	public List<IRotationConfigT> RotationConfig { get; set; }

	public List<IKeyRotatorConfigT> KeyRotatorConfig { get; set; }

	public List<IAxisAngleMethodConfigT> AxisAngleMethodConfig { get; set; }

	public bool KeepLastRotation { get; set; }

	public byte NullMask { get; set; }

	public IStateRotationConfigT()
	{
		State = null;
		IsLoop = false;
		StartRotationConfig = null;
		RotatePoint = null;
		RotationConfig = null;
		KeyRotatorConfig = null;
		AxisAngleMethodConfig = null;
		KeepLastRotation = false;
		NullMask = 0;
	}
}
