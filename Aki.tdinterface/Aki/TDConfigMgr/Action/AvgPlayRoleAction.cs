using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class AvgPlayRoleAction : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.AvgPlayRoleAction? FbInstance;

	protected AvgPlayRoleAction_SetValue? PocoInterface;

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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IAvgPlayRoleActionItem> roleActionList = FbInstance.RoleActionList;
				if (roleActionList != null)
				{
					_RoleActionListCache = new List<IAvgPlayRoleActionItem>(roleActionList.Count);
					for (int i = 0; i < roleActionList.Count; i++)
					{
						_RoleActionListCache.Add(IAvgPlayRoleActionItem.Create(roleActionList[i]));
					}
				}
			}
			else
			{
				_RoleActionListCache = PocoInterface?.RoleActionList;
			}
			return _RoleActionListCache;
		}
		set
		{
			GetOrCreatePoco().RoleActionList = value;
			_RoleActionListInited = false;
		}
	}

	private AvgPlayRoleAction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("AvgPlayRoleAction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new AvgPlayRoleAction_SetValue());
	}

	public static AvgPlayRoleAction Create(Aki.TDConfigMgr.Action.Fb.AvgPlayRoleAction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AvgPlayRoleAction
		{
			FbInstance = instance
		};
	}

	public static AvgPlayRoleAction CreateFromSetValue(AvgPlayRoleAction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new AvgPlayRoleAction
		{
			PocoInterface = value
		};
	}

	public AvgPlayRoleAction_SetValue ToSetValue()
	{
		return new AvgPlayRoleAction_SetValue
		{
			RoleActionList = RoleActionList
		};
	}
}
