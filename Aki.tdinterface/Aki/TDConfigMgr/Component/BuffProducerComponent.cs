using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class BuffProducerComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.BuffProducerComponent? FbInstance;

	protected new BuffProducerComponent_SetValue? PocoInterface;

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

	public virtual IAddBuffMode AddBuffMode
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AddBuffMode;
			}
			return PocoInterface?.AddBuffMode;
		}
		set
		{
			GetOrCreatePoco().AddBuffMode = value;
		}
	}

	public virtual long BuffId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BuffId;
			}
			if (PocoInterface == null)
			{
				return 0L;
			}
			return PocoInterface.BuffId;
		}
		set
		{
			GetOrCreatePoco().BuffId = value;
		}
	}

	private BuffProducerComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("BuffProducerComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new BuffProducerComponent_SetValue());
	}

	public static BuffProducerComponent Create(Aki.TDConfigMgr.Component.Fb.BuffProducerComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new BuffProducerComponent
		{
			FbInstance = instance
		};
	}

	public static BuffProducerComponent CreateFromSetValue(BuffProducerComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new BuffProducerComponent
		{
			PocoInterface = value
		};
	}

	public new BuffProducerComponent_SetValue ToSetValue()
	{
		return new BuffProducerComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			AddBuffMode = AddBuffMode,
			BuffId = BuffId
		};
	}
}
