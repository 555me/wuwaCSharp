using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ICommonBtPlaceholder_SetValue
{
	public int Id;

	public string Name;

	public ICommonBtOverrideTaskInfoBase Value;

	public List<int> RefTaskIds;
}
