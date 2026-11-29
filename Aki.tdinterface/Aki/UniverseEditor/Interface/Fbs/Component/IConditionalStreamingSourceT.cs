using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IConditionalStreamingSourceT
{
	public EStreamingSourceMode Type { get; set; }

	public List<IConditionalStreamingSourceConfigT> StreamingSourceConfigs { get; set; }

	public IConditionalStreamingSourceT()
	{
		Type = EStreamingSourceMode.Fixed;
		StreamingSourceConfigs = null;
	}
}
