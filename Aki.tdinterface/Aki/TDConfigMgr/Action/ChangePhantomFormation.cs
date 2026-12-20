using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ChangePhantomFormation : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ChangePhantomFormation? FbInstance;

	protected ChangePhantomFormation_SetValue? PocoInterface;

	public virtual int FormationId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FormationId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.FormationId;
		}
		set
		{
			GetOrCreatePoco().FormationId = value;
		}
	}

	public virtual bool? RetainRole
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RetainRole;
			}
			return PocoInterface?.RetainRole;
		}
		set
		{
			GetOrCreatePoco().RetainRole = value;
		}
	}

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

	public virtual int? TeleportRuntimeEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TeleportRuntimeEntityId;
			}
			return PocoInterface?.TeleportRuntimeEntityId;
		}
		set
		{
			GetOrCreatePoco().TeleportRuntimeEntityId = value;
		}
	}

	public virtual List<long>? AppendBuffIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AppendBuffIds;
			}
			return PocoInterface?.AppendBuffIds;
		}
		set
		{
			GetOrCreatePoco().AppendBuffIds = value;
		}
	}

	private ChangePhantomFormation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ChangePhantomFormation_SetValue());
	}

	public static ChangePhantomFormation Create(Aki.TDConfigMgr.Action.Fb.ChangePhantomFormation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ChangePhantomFormation
		{
			FbInstance = instance
		};
	}

	public static ChangePhantomFormation CreateFromSetValue(ChangePhantomFormation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ChangePhantomFormation
		{
			PocoInterface = value
		};
	}

	public ChangePhantomFormation_SetValue ToSetValue()
	{
		return new ChangePhantomFormation_SetValue
		{
			FormationId = FormationId,
			RetainRole = RetainRole,
			TeleportEntityId = TeleportEntityId,
			TeleportRuntimeEntityId = TeleportRuntimeEntityId,
			AppendBuffIds = AppendBuffIds
		};
	}
}
