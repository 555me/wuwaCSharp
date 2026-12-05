using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetHeadIconVisible : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetHeadIconVisible? FbInstance;

	protected SetHeadIconVisible_SetValue? PocoInterface;

	public virtual IHeadStyle HeadStyleConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HeadStyleConfig;
			}
			return PocoInterface?.HeadStyleConfig;
		}
		set
		{
			GetOrCreatePoco().HeadStyleConfig = value;
		}
	}

	public virtual bool Visible
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Visible;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.Visible;
		}
		set
		{
			GetOrCreatePoco().Visible = value;
		}
	}

	private SetHeadIconVisible_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetHeadIconVisible 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetHeadIconVisible_SetValue());
	}

	public static SetHeadIconVisible Create(Aki.TDConfigMgr.Action.Fb.SetHeadIconVisible? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetHeadIconVisible
		{
			FbInstance = instance
		};
	}

	public static SetHeadIconVisible CreateFromSetValue(SetHeadIconVisible_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetHeadIconVisible
		{
			PocoInterface = value
		};
	}

	public SetHeadIconVisible_SetValue ToSetValue()
	{
		return new SetHeadIconVisible_SetValue
		{
			HeadStyleConfig = HeadStyleConfig,
			Visible = Visible
		};
	}
}
