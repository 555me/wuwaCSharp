using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ProceduralMaterialComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ProceduralMaterialComponent? FbInstance;

	protected new ProceduralMaterialComponent_SetValue? PocoInterface;

	private List<ICustomPrimitiveDataConfig> _ProceduralMaterialConfigsCache;

	private bool _ProceduralMaterialConfigsInited;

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

	public virtual List<ICustomPrimitiveDataConfig> ProceduralMaterialConfigs
	{
		get
		{
			if (_ProceduralMaterialConfigsInited)
			{
				return _ProceduralMaterialConfigsCache;
			}
			_ProceduralMaterialConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.ICustomPrimitiveDataConfig> proceduralMaterialConfigs = FbInstance.ProceduralMaterialConfigs;
				if (proceduralMaterialConfigs != null)
				{
					_ProceduralMaterialConfigsCache = new List<ICustomPrimitiveDataConfig>(proceduralMaterialConfigs.Count);
					for (int i = 0; i < proceduralMaterialConfigs.Count; i++)
					{
						_ProceduralMaterialConfigsCache.Add(ICustomPrimitiveDataConfig.Create(proceduralMaterialConfigs[i]));
					}
				}
			}
			else
			{
				_ProceduralMaterialConfigsCache = PocoInterface?.ProceduralMaterialConfigs;
			}
			return _ProceduralMaterialConfigsCache;
		}
		set
		{
			GetOrCreatePoco().ProceduralMaterialConfigs = value;
			_ProceduralMaterialConfigsInited = false;
		}
	}

	private ProceduralMaterialComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ProceduralMaterialComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ProceduralMaterialComponent_SetValue());
	}

	public static ProceduralMaterialComponent Create(Aki.TDConfigMgr.Component.Fb.ProceduralMaterialComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ProceduralMaterialComponent
		{
			FbInstance = instance
		};
	}

	public static ProceduralMaterialComponent CreateFromSetValue(ProceduralMaterialComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ProceduralMaterialComponent
		{
			PocoInterface = value
		};
	}

	public new ProceduralMaterialComponent_SetValue ToSetValue()
	{
		return new ProceduralMaterialComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			ProceduralMaterialConfigs = ProceduralMaterialConfigs
		};
	}
}
