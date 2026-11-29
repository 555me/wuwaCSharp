using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IWarningPreform
{
	protected Aki.TDConfigMgr.Quest.Fb.IWarningPreform? FbInstance;

	protected IWarningPreform_SetValue? PocoInterface;

	public virtual IWarningPreformType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			return PocoInterface?.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IWarningPreform_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWarningPreform 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWarningPreform_SetValue());
	}

	public static IWarningPreform Create(Aki.TDConfigMgr.Quest.Fb.IWarningPreform? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWarningPreform
		{
			FbInstance = instance
		};
	}

	public static IWarningPreform CreateFromSetValue(IWarningPreform_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWarningPreform
		{
			PocoInterface = value
		};
	}

	public IWarningPreform_SetValue ToSetValue()
	{
		return new IWarningPreform_SetValue
		{
			Type = Type
		};
	}
}
