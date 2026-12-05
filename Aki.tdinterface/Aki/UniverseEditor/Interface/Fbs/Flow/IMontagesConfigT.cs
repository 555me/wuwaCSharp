using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Flow;

public class IMontagesConfigT
{
	public List<IMontageConfigT> Montages { get; set; }

	public IMontagesConfigT()
	{
		Montages = null;
	}
}
