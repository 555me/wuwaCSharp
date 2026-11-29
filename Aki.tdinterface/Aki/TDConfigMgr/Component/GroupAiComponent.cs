using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class GroupAiComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.GroupAiComponent? FbInstance;

	protected new GroupAiComponent_SetValue? PocoInterface;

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

	public virtual IGroupAiMode Option
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Option;
			}
			return PocoInterface?.Option;
		}
		set
		{
			GetOrCreatePoco().Option = value;
		}
	}

	public virtual List<string>? SyncTags
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SyncTags;
			}
			return PocoInterface?.SyncTags;
		}
		set
		{
			GetOrCreatePoco().SyncTags = value;
		}
	}

	private GroupAiComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("GroupAiComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new GroupAiComponent_SetValue());
	}

	public static GroupAiComponent Create(Aki.TDConfigMgr.Component.Fb.GroupAiComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new GroupAiComponent
		{
			FbInstance = instance
		};
	}

	public static GroupAiComponent CreateFromSetValue(GroupAiComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new GroupAiComponent
		{
			PocoInterface = value
		};
	}

	public new GroupAiComponent_SetValue ToSetValue()
	{
		return new GroupAiComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Entities = Entities,
			Option = Option,
			SyncTags = SyncTags
		};
	}
}
