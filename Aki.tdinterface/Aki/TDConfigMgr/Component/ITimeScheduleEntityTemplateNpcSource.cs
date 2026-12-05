using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITimeScheduleEntityTemplateNpcSource : ITimeScheduleNpcSource
{
	protected new Aki.TDConfigMgr.Component.Fb.ITimeScheduleEntityTemplateNpcSource? FbInstance;

	protected new ITimeScheduleEntityTemplateNpcSource_SetValue? PocoInterface;

	public override ETimeScheduleNpcSourceType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETimeScheduleNpcSourceType.EntityTemplate;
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

	private ITimeScheduleEntityTemplateNpcSource_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITimeScheduleEntityTemplateNpcSource 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITimeScheduleEntityTemplateNpcSource_SetValue());
	}

	public static ITimeScheduleEntityTemplateNpcSource Create(Aki.TDConfigMgr.Component.Fb.ITimeScheduleEntityTemplateNpcSource? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITimeScheduleEntityTemplateNpcSource
		{
			FbInstance = instance
		};
	}

	public static ITimeScheduleEntityTemplateNpcSource CreateFromSetValue(ITimeScheduleEntityTemplateNpcSource_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITimeScheduleEntityTemplateNpcSource
		{
			PocoInterface = value
		};
	}

	public new ITimeScheduleEntityTemplateNpcSource_SetValue ToSetValue()
	{
		return new ITimeScheduleEntityTemplateNpcSource_SetValue
		{
			Type = Type,
			TemplateIds = TemplateIds
		};
	}
}
