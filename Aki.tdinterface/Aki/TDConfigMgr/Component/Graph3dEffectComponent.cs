using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class Graph3dEffectComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.Graph3dEffectComponent? FbInstance;

	protected new Graph3dEffectComponent_SetValue? PocoInterface;

	private IFireBoxFishEffect _EffectTypeCache;

	private bool _EffectTypeInited;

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

	public virtual int Graph3dEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Graph3dEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Graph3dEntityId;
		}
		set
		{
			GetOrCreatePoco().Graph3dEntityId = value;
		}
	}

	public virtual IFireBoxFishEffect EffectType
	{
		get
		{
			if (_EffectTypeInited)
			{
				return _EffectTypeCache;
			}
			_EffectTypeInited = true;
			if (FbInstance != null)
			{
				_EffectTypeCache = IFireBoxFishEffect.Create(FbInstance.EffectType);
			}
			else
			{
				_EffectTypeCache = PocoInterface?.EffectType;
			}
			return _EffectTypeCache;
		}
		set
		{
			GetOrCreatePoco().EffectType = value;
			_EffectTypeInited = false;
		}
	}

	private Graph3dEffectComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("Graph3dEffectComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new Graph3dEffectComponent_SetValue());
	}

	public static Graph3dEffectComponent Create(Aki.TDConfigMgr.Component.Fb.Graph3dEffectComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new Graph3dEffectComponent
		{
			FbInstance = instance
		};
	}

	public static Graph3dEffectComponent CreateFromSetValue(Graph3dEffectComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new Graph3dEffectComponent
		{
			PocoInterface = value
		};
	}

	public new Graph3dEffectComponent_SetValue ToSetValue()
	{
		return new Graph3dEffectComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Graph3dEntityId = Graph3dEntityId,
			EffectType = EffectType
		};
	}
}
