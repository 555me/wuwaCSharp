using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class EditCustomAoiComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.EditCustomAoiComponent? FbInstance;

	protected new EditCustomAoiComponent_SetValue? PocoInterface;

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

	public virtual List<int> Entities
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Entities;
			}
			return PocoInterface?.Entities;
		}
		set
		{
			GetOrCreatePoco().Entities = value;
		}
	}

	private EditCustomAoiComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EditCustomAoiComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EditCustomAoiComponent_SetValue());
	}

	public static EditCustomAoiComponent Create(Aki.TDConfigMgr.Component.Fb.EditCustomAoiComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EditCustomAoiComponent
		{
			FbInstance = instance
		};
	}

	public static EditCustomAoiComponent CreateFromSetValue(EditCustomAoiComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EditCustomAoiComponent
		{
			PocoInterface = value
		};
	}

	public new EditCustomAoiComponent_SetValue ToSetValue()
	{
		return new EditCustomAoiComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Entities = Entities
		};
	}
}
