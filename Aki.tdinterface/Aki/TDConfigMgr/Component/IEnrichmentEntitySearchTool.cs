using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IEnrichmentEntitySearchTool
{
	protected Aki.TDConfigMgr.Component.Fb.IEnrichmentEntitySearchTool? FbInstance;

	protected IEnrichmentEntitySearchTool_SetValue? PocoInterface;

	public virtual int TargetType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetType;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TargetType;
		}
		set
		{
			GetOrCreatePoco().TargetType = value;
		}
	}

	public virtual float Radius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Radius;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Radius;
		}
		set
		{
			GetOrCreatePoco().Radius = value;
		}
	}

	public virtual float Height
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Height;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Height;
		}
		set
		{
			GetOrCreatePoco().Height = value;
		}
	}

	private IEnrichmentEntitySearchTool_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnrichmentEntitySearchTool 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnrichmentEntitySearchTool_SetValue());
	}

	public static IEnrichmentEntitySearchTool Create(Aki.TDConfigMgr.Component.Fb.IEnrichmentEntitySearchTool? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnrichmentEntitySearchTool
		{
			FbInstance = instance
		};
	}

	public static IEnrichmentEntitySearchTool CreateFromSetValue(IEnrichmentEntitySearchTool_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnrichmentEntitySearchTool
		{
			PocoInterface = value
		};
	}

	public IEnrichmentEntitySearchTool_SetValue ToSetValue()
	{
		return new IEnrichmentEntitySearchTool_SetValue
		{
			TargetType = TargetType,
			Radius = Radius,
			Height = Height
		};
	}
}
