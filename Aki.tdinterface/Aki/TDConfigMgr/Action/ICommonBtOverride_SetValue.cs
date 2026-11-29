using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ICommonBtOverride_SetValue
{
	public int CommonBtId;

	public List<ICommonBtPlaceholder> OverridePlaceholders;

	public List<ICommonBtClientOverrideData> ClientOverrideData;
}
