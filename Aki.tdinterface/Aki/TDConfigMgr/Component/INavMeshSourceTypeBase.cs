using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INavMeshSourceTypeBase
{
	protected Aki.TDConfigMgr.Component.Fb.INavMeshSourceTypeBase? FbInstance;

	protected INavMeshSourceTypeBase_SetValue? PocoInterface;

	public virtual ENavMeshSourceType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENavMeshSourceType.AkiEntitySource;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private INavMeshSourceTypeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new INavMeshSourceTypeBase_SetValue());
	}

	public static INavMeshSourceTypeBase Create(Aki.TDConfigMgr.Component.Fb.INavMeshSourceTypeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INavMeshSourceTypeBase
		{
			FbInstance = instance
		};
	}

	public static INavMeshSourceTypeBase CreateFromSetValue(INavMeshSourceTypeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INavMeshSourceTypeBase
		{
			PocoInterface = value
		};
	}

	public INavMeshSourceTypeBase_SetValue ToSetValue()
	{
		return new INavMeshSourceTypeBase_SetValue
		{
			Type = Type
		};
	}
}
