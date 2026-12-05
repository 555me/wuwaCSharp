using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IInformationViewConfig
{
	protected Aki.TDConfigMgr.Quest.Fb.IInformationViewConfig? FbInstance;

	protected IInformationViewConfig_SetValue? PocoInterface;

	public virtual IInformationViewType? InformationView
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InformationView;
			}
			return PocoInterface?.InformationView;
		}
		set
		{
			GetOrCreatePoco().InformationView = value;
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

	public static IInformationViewConfig Create(Aki.TDConfigMgr.Quest.Fb.IInformationViewConfig? instance)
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
			InformationView = InformationView
		};
	}
}
