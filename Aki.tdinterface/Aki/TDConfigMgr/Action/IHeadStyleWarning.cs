using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHeadStyleWarning : IHeadStyle
{
	protected new Aki.TDConfigMgr.Action.Fb.IHeadStyleWarning? FbInstance;

	protected new IHeadStyleWarning_SetValue? PocoInterface;

	public override EHeadStyle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EHeadStyle.Normal;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IHeadStyleWarning_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHeadStyleWarning 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHeadStyleWarning_SetValue());
	}

	public static IHeadStyleWarning Create(Aki.TDConfigMgr.Action.Fb.IHeadStyleWarning? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHeadStyleWarning
		{
			FbInstance = instance
		};
	}

	public static IHeadStyleWarning CreateFromSetValue(IHeadStyleWarning_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHeadStyleWarning
		{
			PocoInterface = value
		};
	}

	public new IHeadStyleWarning_SetValue ToSetValue()
	{
		return new IHeadStyleWarning_SetValue
		{
			Type = Type
		};
	}
}
