using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICubeMapBinding
{
	protected Aki.TDConfigMgr.Component.Fb.ICubeMapBinding? FbInstance;

	protected ICubeMapBinding_SetValue? PocoInterface;

	public virtual string CubeMapActorKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CubeMapActorKey;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.CubeMapActorKey;
		}
		set
		{
			GetOrCreatePoco().CubeMapActorKey = value;
		}
	}

	public virtual string CubeMapPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CubeMapPath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.CubeMapPath;
		}
		set
		{
			GetOrCreatePoco().CubeMapPath = value;
		}
	}

	private ICubeMapBinding_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICubeMapBinding 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICubeMapBinding_SetValue());
	}

	public static ICubeMapBinding Create(Aki.TDConfigMgr.Component.Fb.ICubeMapBinding? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICubeMapBinding
		{
			FbInstance = instance
		};
	}

	public static ICubeMapBinding CreateFromSetValue(ICubeMapBinding_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICubeMapBinding
		{
			PocoInterface = value
		};
	}

	public ICubeMapBinding_SetValue ToSetValue()
	{
		return new ICubeMapBinding_SetValue
		{
			CubeMapActorKey = CubeMapActorKey,
			CubeMapPath = CubeMapPath
		};
	}
}
