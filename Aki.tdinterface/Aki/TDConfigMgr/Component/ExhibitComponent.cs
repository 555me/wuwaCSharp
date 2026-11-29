using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ExhibitComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ExhibitComponent? FbInstance;

	protected new ExhibitComponent_SetValue? PocoInterface;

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

	public virtual IExhibitItemType ExhibitConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ExhibitConfig;
			}
			return PocoInterface?.ExhibitConfig;
		}
		set
		{
			GetOrCreatePoco().ExhibitConfig = value;
		}
	}

	private ExhibitComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ExhibitComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ExhibitComponent_SetValue());
	}

	public static ExhibitComponent Create(Aki.TDConfigMgr.Component.Fb.ExhibitComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ExhibitComponent
		{
			FbInstance = instance
		};
	}

	public static ExhibitComponent CreateFromSetValue(ExhibitComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ExhibitComponent
		{
			PocoInterface = value
		};
	}

	public new ExhibitComponent_SetValue ToSetValue()
	{
		return new ExhibitComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			ExhibitConfig = ExhibitConfig
		};
	}
}
