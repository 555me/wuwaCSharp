using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ReignsSetPropertyVisible : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ReignsSetPropertyVisible? FbInstance;

	protected ReignsSetPropertyVisible_SetValue? PocoInterface;

	public virtual int PropertyId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PropertyId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PropertyId;
		}
		set
		{
			GetOrCreatePoco().PropertyId = value;
		}
	}

	public virtual bool IsVisible
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsVisible;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsVisible;
		}
		set
		{
			GetOrCreatePoco().IsVisible = value;
		}
	}

	private ReignsSetPropertyVisible_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ReignsSetPropertyVisible 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ReignsSetPropertyVisible_SetValue());
	}

	public static ReignsSetPropertyVisible Create(Aki.TDConfigMgr.Action.Fb.ReignsSetPropertyVisible? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ReignsSetPropertyVisible
		{
			FbInstance = instance
		};
	}

	public static ReignsSetPropertyVisible CreateFromSetValue(ReignsSetPropertyVisible_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ReignsSetPropertyVisible
		{
			PocoInterface = value
		};
	}

	public ReignsSetPropertyVisible_SetValue ToSetValue()
	{
		return new ReignsSetPropertyVisible_SetValue
		{
			PropertyId = PropertyId,
			IsVisible = IsVisible
		};
	}
}
