using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INavMeshAkiEntitySource : INavMeshSourceTypeBase
{
	protected new Aki.TDConfigMgr.Component.Fb.INavMeshAkiEntitySource? FbInstance;

	protected new INavMeshAkiEntitySource_SetValue? PocoInterface;

	public override ENavMeshSourceType Type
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

	public virtual int SourceId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SourceId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SourceId;
		}
		set
		{
			GetOrCreatePoco().SourceId = value;
		}
	}

	private INavMeshAkiEntitySource_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INavMeshAkiEntitySource 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INavMeshAkiEntitySource_SetValue());
	}

	public static INavMeshAkiEntitySource Create(Aki.TDConfigMgr.Component.Fb.INavMeshAkiEntitySource? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INavMeshAkiEntitySource
		{
			FbInstance = instance
		};
	}

	public static INavMeshAkiEntitySource CreateFromSetValue(INavMeshAkiEntitySource_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INavMeshAkiEntitySource
		{
			PocoInterface = value
		};
	}

	public new INavMeshAkiEntitySource_SetValue ToSetValue()
	{
		return new INavMeshAkiEntitySource_SetValue
		{
			Type = Type,
			SourceId = SourceId
		};
	}
}
