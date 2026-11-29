using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInformationViewConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IInformationViewConfig? FbInstance;

	protected IInformationViewConfig_SetValue? PocoInterface;

	public virtual int? InfoDisplayGroup
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InfoDisplayGroup;
			}
			return PocoInterface?.InfoDisplayGroup;
		}
		set
		{
			GetOrCreatePoco().InfoDisplayGroup = value;
		}
	}

	private IInformationViewConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInformationViewConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInformationViewConfig_SetValue());
	}

	public static IInformationViewConfig Create(Aki.TDConfigMgr.Action.Fb.IInformationViewConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInformationViewConfig
		{
			FbInstance = instance
		};
	}

	public static IInformationViewConfig CreateFromSetValue(IInformationViewConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInformationViewConfig
		{
			PocoInterface = value
		};
	}

	public IInformationViewConfig_SetValue ToSetValue()
	{
		return new IInformationViewConfig_SetValue
		{
			InfoDisplayGroup = InfoDisplayGroup
		};
	}
}
