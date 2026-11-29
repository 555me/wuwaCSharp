using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INpcSitDown : INpcLeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.INpcSitDown? FbInstance;

	protected new INpcSitDown_SetValue? PocoInterface;

	private IMontageId _MontageIdCache;

	private bool _MontageIdInited;

	public override ENpcLeisureInteract Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENpcLeisureInteract.SitDown;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override bool? KeepState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.KeepState;
			}
			return PocoInterface?.KeepState;
		}
		set
		{
			GetOrCreatePoco().KeepState = value;
		}
	}

	public virtual IMontageId MontageId
	{
		get
		{
			if (_MontageIdInited)
			{
				return _MontageIdCache;
			}
			_MontageIdInited = true;
			if (FbInstance != null)
			{
				_MontageIdCache = IMontageId.Create(FbInstance.MontageId);
			}
			else
			{
				_MontageIdCache = PocoInterface?.MontageId;
			}
			return _MontageIdCache;
		}
		set
		{
			GetOrCreatePoco().MontageId = value;
			_MontageIdInited = false;
		}
	}

	public virtual int PosEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PosEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PosEntityId;
		}
		set
		{
			GetOrCreatePoco().PosEntityId = value;
		}
	}

	public virtual float Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
		}
	}

	private INpcSitDown_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcSitDown 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcSitDown_SetValue());
	}

	public static INpcSitDown Create(Aki.TDConfigMgr.Action.Fb.INpcSitDown? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcSitDown
		{
			FbInstance = instance
		};
	}

	public static INpcSitDown CreateFromSetValue(INpcSitDown_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcSitDown
		{
			PocoInterface = value
		};
	}

	public new INpcSitDown_SetValue ToSetValue()
	{
		return new INpcSitDown_SetValue
		{
			Type = Type,
			KeepState = KeepState,
			MontageId = MontageId,
			PosEntityId = PosEntityId,
			Duration = Duration
		};
	}
}
