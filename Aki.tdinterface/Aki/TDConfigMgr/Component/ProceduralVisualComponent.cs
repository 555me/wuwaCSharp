using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ProceduralVisualComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ProceduralVisualComponent? FbInstance;

	protected new ProceduralVisualComponent_SetValue? PocoInterface;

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

	public virtual List<IProceduralVisualBase> Configs
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Configs;
			}
			return PocoInterface?.Configs;
		}
		set
		{
			GetOrCreatePoco().Configs = value;
		}
	}

	private ProceduralVisualComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ProceduralVisualComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ProceduralVisualComponent_SetValue());
	}

	public static ProceduralVisualComponent Create(Aki.TDConfigMgr.Component.Fb.ProceduralVisualComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ProceduralVisualComponent
		{
			FbInstance = instance
		};
	}

	public static ProceduralVisualComponent CreateFromSetValue(ProceduralVisualComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ProceduralVisualComponent
		{
			PocoInterface = value
		};
	}

	public new ProceduralVisualComponent_SetValue ToSetValue()
	{
		return new ProceduralVisualComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Configs = Configs
		};
	}
}
