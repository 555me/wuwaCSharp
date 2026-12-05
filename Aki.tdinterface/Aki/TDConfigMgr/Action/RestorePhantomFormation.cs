using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RestorePhantomFormation : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RestorePhantomFormation? FbInstance;

	protected RestorePhantomFormation_SetValue? PocoInterface;

	public virtual int? TeleportEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TeleportEntityId;
			}
			return PocoInterface?.TeleportEntityId;
		}
		set
		{
			GetOrCreatePoco().TeleportEntityId = value;
		}
	}

	public virtual bool? RetainPhantom
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RetainPhantom;
			}
			return PocoInterface?.RetainPhantom;
		}
		set
		{
			GetOrCreatePoco().RetainPhantom = value;
		}
	}

	private RestorePhantomFormation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RestorePhantomFormation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RestorePhantomFormation_SetValue());
	}

	public static RestorePhantomFormation Create(Aki.TDConfigMgr.Action.Fb.RestorePhantomFormation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RestorePhantomFormation
		{
			FbInstance = instance
		};
	}

	public static RestorePhantomFormation CreateFromSetValue(RestorePhantomFormation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RestorePhantomFormation
		{
			PocoInterface = value
		};
	}

	public RestorePhantomFormation_SetValue ToSetValue()
	{
		return new RestorePhantomFormation_SetValue
		{
			TeleportEntityId = TeleportEntityId,
			RetainPhantom = RetainPhantom
		};
	}
}
