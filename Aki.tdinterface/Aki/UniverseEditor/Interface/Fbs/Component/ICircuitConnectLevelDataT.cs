using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICircuitConnectLevelDataT
{
	public TCircuitConnectModeUnion Mode { get; set; }

	public float RotationSpeed { get; set; }

	public float ConnectTolerance { get; set; }

	public List<ICircuitConnectLinkageGroupT> LinkageGroups { get; set; }

	public List<ICircuitConnectLayoutT> Layout { get; set; }

	public ICircuitConnectLevelDataT()
	{
		Mode = null;
		RotationSpeed = 0f;
		ConnectTolerance = 0f;
		LinkageGroups = null;
		Layout = null;
	}
}
