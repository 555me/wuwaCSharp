using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class LeisureInteract : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.LeisureInteract? FbInstance;

	protected LeisureInteract_SetValue? PocoInterface;

	public virtual ILeisureInteractType Option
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

	public virtual int? SceneEntity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SceneEntity;
			}
			return PocoInterface?.SceneEntity;
		}
		set
		{
			GetOrCreatePoco().SceneEntity = value;
		}
	}

	private LeisureInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("LeisureInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new LeisureInteract_SetValue());
	}

	public static LeisureInteract Create(Aki.TDConfigMgr.Action.Fb.LeisureInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new LeisureInteract
		{
			FbInstance = instance
		};
	}

	public static LeisureInteract CreateFromSetValue(LeisureInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new LeisureInteract
		{
			PocoInterface = value
		};
	}

	public LeisureInteract_SetValue ToSetValue()
	{
		return new LeisureInteract_SetValue
		{
			Option = Option,
			SceneEntity = SceneEntity
		};
	}
}
