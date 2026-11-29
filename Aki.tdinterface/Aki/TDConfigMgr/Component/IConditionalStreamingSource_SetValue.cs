using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IConditionalStreamingSource_SetValue
{
	public EStreamingSourceMode Type;

	public List<IConditionalStreamingSourceConfig> StreamingSourceConfigs;
}
