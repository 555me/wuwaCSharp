using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ShowSpecificEntities : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ShowSpecificEntities? FbInstance;

	protected ShowSpecificEntities_SetValue? PocoInterface;

	public virtual List<int> EntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityIds;
			}
			return PocoInterface?.EntityIds;
		}
		set
		{
			GetOrCreatePoco().EntityIds = value;
		}
	}

	public virtual bool DelayShow
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayShow;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.DelayShow;
		}
		set
		{
			GetOrCreatePoco().DelayShow = value;
		}
	}

	private ShowSpecificEntities_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ShowSpecificEntities 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ShowSpecificEntities_SetValue());
	}

	public static ShowSpecificEntities Create(Aki.TDConfigMgr.Action.Fb.ShowSpecificEntities? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ShowSpecificEntities
		{
			FbInstance = instance
		};
	}

	public static ShowSpecificEntities CreateFromSetValue(ShowSpecificEntities_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ShowSpecificEntities
		{
			PocoInterface = value
		};
	}

	public ShowSpecificEntities_SetValue ToSetValue()
	{
		return new ShowSpecificEntities_SetValue
		{
			EntityIds = EntityIds,
			DelayShow = DelayShow
		};
	}
}
