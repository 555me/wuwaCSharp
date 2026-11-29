using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcTemplateSource : IPasserbyNpcSource
{
	protected new Aki.TDConfigMgr.Component.Fb.IPasserbyNpcTemplateSource? FbInstance;

	protected new IPasserbyNpcTemplateSource_SetValue? PocoInterface;

	public override EPasserbyNpcSource Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPasserbyNpcSource.Template;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<string> TemplateIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TemplateIds;
			}
			return PocoInterface?.TemplateIds;
		}
		set
		{
			GetOrCreatePoco().TemplateIds = value;
		}
	}

	private IPasserbyNpcTemplateSource_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPasserbyNpcTemplateSource 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcTemplateSource_SetValue());
	}

	public static IPasserbyNpcTemplateSource Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcTemplateSource? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcTemplateSource
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcTemplateSource CreateFromSetValue(IPasserbyNpcTemplateSource_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcTemplateSource
		{
			PocoInterface = value
		};
	}

	public new IPasserbyNpcTemplateSource_SetValue ToSetValue()
	{
		return new IPasserbyNpcTemplateSource_SetValue
		{
			Type = Type,
			TemplateIds = TemplateIds
		};
	}
}
