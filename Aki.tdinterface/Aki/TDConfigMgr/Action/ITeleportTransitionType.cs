using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITeleportTransitionType
{
	protected Aki.TDConfigMgr.Action.Fb.ITeleportTransitionType? FbInstance;

	protected ITeleportTransitionType_SetValue? PocoInterface;

	public virtual ETeleportTransitionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETeleportTransitionType.PlayMp4;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITeleportTransitionType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ITeleportTransitionType_SetValue());
	}

	public static ITeleportTransitionType Create(Aki.TDConfigMgr.Action.Fb.ITeleportTransitionType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITeleportTransitionType
		{
			FbInstance = instance
		};
	}

	public static ITeleportTransitionType CreateFromSetValue(ITeleportTransitionType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITeleportTransitionType
		{
			PocoInterface = value
		};
	}

	public ITeleportTransitionType_SetValue ToSetValue()
	{
		return new ITeleportTransitionType_SetValue
		{
			Type = Type
		};
	}
}
