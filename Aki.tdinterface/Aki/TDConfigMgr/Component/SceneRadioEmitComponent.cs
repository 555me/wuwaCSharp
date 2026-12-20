using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class SceneRadioEmitComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.SceneRadioEmitComponent? FbInstance;

	protected new SceneRadioEmitComponent_SetValue? PocoInterface;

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

	public virtual string EmitterId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EmitterId;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.EmitterId;
		}
		set
		{
			GetOrCreatePoco().EmitterId = value;
		}
	}

	public virtual bool? UseBubble
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UseBubble;
			}
			return PocoInterface?.UseBubble;
		}
		set
		{
			GetOrCreatePoco().UseBubble = value;
		}
	}

	private SceneRadioEmitComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new SceneRadioEmitComponent_SetValue());
	}

	public static SceneRadioEmitComponent Create(Aki.TDConfigMgr.Component.Fb.SceneRadioEmitComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SceneRadioEmitComponent
		{
			FbInstance = instance
		};
	}

	public static SceneRadioEmitComponent CreateFromSetValue(SceneRadioEmitComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SceneRadioEmitComponent
		{
			PocoInterface = value
		};
	}

	public new SceneRadioEmitComponent_SetValue ToSetValue()
	{
		return new SceneRadioEmitComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			EmitterId = EmitterId,
			UseBubble = UseBubble
		};
	}
}
