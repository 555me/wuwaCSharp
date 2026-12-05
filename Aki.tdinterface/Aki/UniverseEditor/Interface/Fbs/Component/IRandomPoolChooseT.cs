using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRandomPoolChooseT
{
	public EMonsterChooseType Type { get; set; }

	public List<IRandomPoolConfigT> RandomPoolConfigs { get; set; }

	public IRandomPoolChooseT()
	{
		Type = EMonsterChooseType.RandomPoolChoose;
		RandomPoolConfigs = null;
	}
}
