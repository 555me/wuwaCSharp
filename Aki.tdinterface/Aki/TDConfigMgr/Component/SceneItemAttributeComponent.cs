using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class SceneItemAttributeComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.SceneItemAttributeComponent? FbInstance;

	protected new SceneItemAttributeComponent_SetValue? PocoInterface;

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

	public virtual string AttributeType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AttributeType;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.AttributeType;
		}
		set
		{
			GetOrCreatePoco().AttributeType = value;
		}
	}

	public virtual List<int>? DefaultTags
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DefaultTags;
			}
			return PocoInterface?.DefaultTags;
		}
		set
		{
			GetOrCreatePoco().DefaultTags = value;
		}
	}

	private SceneItemAttributeComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SceneItemAttributeComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SceneItemAttributeComponent_SetValue());
	}

	public static SceneItemAttributeComponent Create(Aki.TDConfigMgr.Component.Fb.SceneItemAttributeComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SceneItemAttributeComponent
		{
			FbInstance = instance
		};
	}

	public static SceneItemAttributeComponent CreateFromSetValue(SceneItemAttributeComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SceneItemAttributeComponent
		{
			PocoInterface = value
		};
	}

	public new SceneItemAttributeComponent_SetValue ToSetValue()
	{
		return new SceneItemAttributeComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			AttributeType = AttributeType,
			DefaultTags = DefaultTags
		};
	}
}
