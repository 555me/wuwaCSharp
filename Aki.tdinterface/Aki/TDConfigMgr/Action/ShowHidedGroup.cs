using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ShowHidedGroup : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ShowHidedGroup? FbInstance;

	protected ShowHidedGroup_SetValue? PocoInterface;

	public virtual string GroupKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GroupKey;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.GroupKey;
		}
		set
		{
			GetOrCreatePoco().GroupKey = value;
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

	private ShowHidedGroup_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ShowHidedGroup 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ShowHidedGroup_SetValue());
	}

	public static ShowHidedGroup Create(Aki.TDConfigMgr.Action.Fb.ShowHidedGroup? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ShowHidedGroup
		{
			FbInstance = instance
		};
	}

	public static ShowHidedGroup CreateFromSetValue(ShowHidedGroup_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ShowHidedGroup
		{
			PocoInterface = value
		};
	}

	public ShowHidedGroup_SetValue ToSetValue()
	{
		return new ShowHidedGroup_SetValue
		{
			GroupKey = GroupKey,
			DelayShow = DelayShow
		};
	}
}
