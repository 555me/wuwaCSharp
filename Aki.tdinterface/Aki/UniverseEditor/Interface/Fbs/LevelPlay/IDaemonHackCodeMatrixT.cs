using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IDaemonHackCodeMatrixT
{
	public int MatrixSize { get; set; }

	public List<IDaemonHackPresetCodeT> PresetCodes { get; set; }

	public IDaemonHackCodeMatrixT()
	{
		MatrixSize = 0;
		PresetCodes = null;
	}
}
