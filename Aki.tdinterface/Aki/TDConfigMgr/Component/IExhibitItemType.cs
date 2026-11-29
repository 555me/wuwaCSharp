using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IExhibitItemType
{
	protected Aki.TDConfigMgr.Component.Fb.IExhibitItemType? FbInstance;

	protected IExhibitItemType_SetValue? PocoInterface;

	public virtual EExhibitItemType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EExhibitItemType.Phantom;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IExhibitItemType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IExhibitItemType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IExhibitItemType_SetValue());
	}

	public static IExhibitItemType Create(Aki.TDConfigMgr.Component.Fb.IExhibitItemType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExhibitItemType
		{
			FbInstance = instance
		};
	}

	public static IExhibitItemType CreateFromSetValue(IExhibitItemType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExhibitItemType
		{
			PocoInterface = value
		};
	}

	public IExhibitItemType_SetValue ToSetValue()
	{
		return new IExhibitItemType_SetValue
		{
			Type = Type
		};
	}
}
