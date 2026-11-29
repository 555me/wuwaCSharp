using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class NavMeshComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.NavMeshComponent? FbInstance;

	protected new NavMeshComponent_SetValue? PocoInterface;

	private INavMeshAkiEntitySource _SourceCache;

	private bool _SourceInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual INavMeshAkiEntitySource Source
	{
		get
		{
			if (_SourceInited)
			{
				return _SourceCache;
			}
			_SourceInited = true;
			if (FbInstance != null)
			{
				_SourceCache = INavMeshAkiEntitySource.Create(FbInstance.Source);
			}
			else
			{
				_SourceCache = PocoInterface?.Source;
			}
			return _SourceCache;
		}
		set
		{
			GetOrCreatePoco().Source = value;
			_SourceInited = false;
		}
	}

	private NavMeshComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("NavMeshComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new NavMeshComponent_SetValue());
	}

	public static NavMeshComponent Create(Aki.TDConfigMgr.Component.Fb.NavMeshComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new NavMeshComponent
		{
			FbInstance = instance
		};
	}

	public static NavMeshComponent CreateFromSetValue(NavMeshComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new NavMeshComponent
		{
			PocoInterface = value
		};
	}

	public new NavMeshComponent_SetValue ToSetValue()
	{
		return new NavMeshComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Source = Source
		};
	}
}
