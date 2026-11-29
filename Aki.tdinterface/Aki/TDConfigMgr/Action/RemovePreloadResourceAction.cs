using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RemovePreloadResourceAction : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RemovePreloadResourceAction? FbInstance;

	protected RemovePreloadResourceAction_SetValue? PocoInterface;

	public virtual IRemovePreloadResourceCharacterType RemovePreloadResourceObjectType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RemovePreloadResourceObjectType;
			}
			return PocoInterface?.RemovePreloadResourceObjectType;
		}
		set
		{
			GetOrCreatePoco().RemovePreloadResourceObjectType = value;
		}
	}

	private RemovePreloadResourceAction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RemovePreloadResourceAction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RemovePreloadResourceAction_SetValue());
	}

	public static RemovePreloadResourceAction Create(Aki.TDConfigMgr.Action.Fb.RemovePreloadResourceAction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RemovePreloadResourceAction
		{
			FbInstance = instance
		};
	}

	public static RemovePreloadResourceAction CreateFromSetValue(RemovePreloadResourceAction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RemovePreloadResourceAction
		{
			PocoInterface = value
		};
	}

	public RemovePreloadResourceAction_SetValue ToSetValue()
	{
		return new RemovePreloadResourceAction_SetValue
		{
			RemovePreloadResourceObjectType = RemovePreloadResourceObjectType
		};
	}
}
