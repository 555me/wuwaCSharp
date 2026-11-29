using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class HideGroup : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.HideGroup? FbInstance;

	protected HideGroup_SetValue? PocoInterface;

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

	public virtual IHideGroupType HideConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HideConfig;
			}
			return PocoInterface?.HideConfig;
		}
		set
		{
			GetOrCreatePoco().HideConfig = value;
		}
	}

	public virtual bool? IsHidePasserByNpc
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsHidePasserByNpc;
			}
			return PocoInterface?.IsHidePasserByNpc;
		}
		set
		{
			GetOrCreatePoco().IsHidePasserByNpc = value;
		}
	}

	private HideGroup_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("HideGroup 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new HideGroup_SetValue());
	}

	public static HideGroup Create(Aki.TDConfigMgr.Action.Fb.HideGroup? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new HideGroup
		{
			FbInstance = instance
		};
	}

	public static HideGroup CreateFromSetValue(HideGroup_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new HideGroup
		{
			PocoInterface = value
		};
	}

	public HideGroup_SetValue ToSetValue()
	{
		return new HideGroup_SetValue
		{
			GroupKey = GroupKey,
			HideConfig = HideConfig,
			IsHidePasserByNpc = IsHidePasserByNpc
		};
	}
}
