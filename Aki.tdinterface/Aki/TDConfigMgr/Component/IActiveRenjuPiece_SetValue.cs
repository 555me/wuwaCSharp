using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IActiveRenjuPiece_SetValue
{
	public EJigsawCompleteCondition Type;

	public List<IRenjuConfig> RenjuConfig;

	public List<IJigsawItemMatchedConfig>? ExitMatchedConfig;
}
