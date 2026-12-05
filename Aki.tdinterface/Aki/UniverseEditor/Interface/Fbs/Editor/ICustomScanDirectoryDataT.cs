using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class ICustomScanDirectoryDataT
{
	public bool IsEnable { get; set; }

	public bool IsEnableBaseDirs { get; set; }

	public List<string> DisabledBaseDirs { get; set; }

	public List<IScanDirectoryT> AppendDirs { get; set; }

	public bool IsSwarmDirs { get; set; }

	public ICustomScanDirectoryDataT()
	{
		IsEnable = false;
		IsEnableBaseDirs = false;
		DisabledBaseDirs = null;
		AppendDirs = null;
		IsSwarmDirs = false;
	}
}
