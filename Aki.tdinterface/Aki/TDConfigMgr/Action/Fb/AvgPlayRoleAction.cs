using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class AvgPlayRoleAction : ActionParams
{
	private IAvgPlayRoleAction Instance;

	private List<IAvgPlayRoleActionItem> _RoleActionListCache;

	private bool _RoleActionListInited;

	public virtual List<IAvgPlayRoleActionItem> RoleActionList
	{
		get
		{
			if (_RoleActionListInited)
			{
				return _RoleActionListCache;
			}
			_RoleActionListInited = true;
			int roleActionListLength = Instance.RoleActionListLength;
			_RoleActionListCache = new List<IAvgPlayRoleActionItem>(roleActionListLength);
			for (int i = 0; i < roleActionListLength; i++)
			{
				_RoleActionListCache.Add(IAvgPlayRoleActionItem.Create(Instance.RoleActionList(i)));
			}
			return _RoleActionListCache;
		}
	}

	public static AvgPlayRoleAction Create(IAvgPlayRoleAction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AvgPlayRoleAction
		{
			Instance = instance.Value
		};
	}
}
