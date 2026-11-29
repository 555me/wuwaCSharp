using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcPerformStateT
{
	public IInitNpcPerformStateT InitState { get; set; }

	public List<INpcPerformStateConfigT> Configs { get; set; }

	public INpcPerformStateT()
	{
		InitState = null;
		Configs = null;
	}
}
