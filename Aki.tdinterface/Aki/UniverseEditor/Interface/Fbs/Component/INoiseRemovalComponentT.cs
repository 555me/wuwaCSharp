using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INoiseRemovalComponentT
{
	public bool Disabled { get; set; }

	public List<INoiseRemovalNodeT> Nodes { get; set; }

	public string CompleteState { get; set; }

	public TNoiseRemovalBoarderUnion NoiseRemovalBoarder { get; set; }

	public int RotationAngle { get; set; }

	public byte NullMask { get; set; }

	public INoiseRemovalComponentT()
	{
		Disabled = false;
		Nodes = null;
		CompleteState = null;
		NoiseRemovalBoarder = null;
		RotationAngle = 0;
		NullMask = 0;
	}
}
