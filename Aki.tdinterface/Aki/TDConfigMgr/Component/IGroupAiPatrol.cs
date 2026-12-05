using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IGroupAiPatrol : IGroupAiMode
{
	protected new Aki.TDConfigMgr.Component.Fb.IGroupAiPatrol? FbInstance;

	protected new IGroupAiPatrol_SetValue? PocoInterface;

	private IGroupAiEcologyGameplayAbp _EcologyGameplayAbpCache;

	private bool _EcologyGameplayAbpInited;

	public override EGroupAiMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EGroupAiMode.Default;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int Leader
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Leader;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Leader;
		}
		set
		{
			GetOrCreatePoco().Leader = value;
		}
	}

	public virtual int SplineEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SplineEntityId;
		}
		set
		{
			GetOrCreatePoco().SplineEntityId = value;
		}
	}

	public virtual int? PlayerPlaceholderEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PlayerPlaceholderEntityId;
			}
			return PocoInterface?.PlayerPlaceholderEntityId;
		}
		set
		{
			GetOrCreatePoco().PlayerPlaceholderEntityId = value;
		}
	}

	public virtual EGroupAiFormationBasis? FormationBasis
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FormationBasis;
			}
			return PocoInterface?.FormationBasis;
		}
		set
		{
			GetOrCreatePoco().FormationBasis = value;
		}
	}

	public virtual bool? IsPreciseFormation
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsPreciseFormation;
			}
			return PocoInterface?.IsPreciseFormation;
		}
		set
		{
			GetOrCreatePoco().IsPreciseFormation = value;
		}
	}

	public virtual IGroupAiEcologyGameplayAbp? EcologyGameplayAbp
	{
		get
		{
			if (_EcologyGameplayAbpInited)
			{
				return _EcologyGameplayAbpCache;
			}
			_EcologyGameplayAbpInited = true;
			if (FbInstance != null)
			{
				_EcologyGameplayAbpCache = IGroupAiEcologyGameplayAbp.Create(FbInstance.EcologyGameplayAbp);
			}
			else
			{
				_EcologyGameplayAbpCache = PocoInterface?.EcologyGameplayAbp;
			}
			return _EcologyGameplayAbpCache;
		}
		set
		{
			GetOrCreatePoco().EcologyGameplayAbp = value;
			_EcologyGameplayAbpInited = false;
		}
	}

	private IGroupAiPatrol_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGroupAiPatrol 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGroupAiPatrol_SetValue());
	}

	public static IGroupAiPatrol Create(Aki.TDConfigMgr.Component.Fb.IGroupAiPatrol? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGroupAiPatrol
		{
			FbInstance = instance
		};
	}

	public static IGroupAiPatrol CreateFromSetValue(IGroupAiPatrol_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGroupAiPatrol
		{
			PocoInterface = value
		};
	}

	public new IGroupAiPatrol_SetValue ToSetValue()
	{
		return new IGroupAiPatrol_SetValue
		{
			Type = Type,
			Leader = Leader,
			SplineEntityId = SplineEntityId,
			PlayerPlaceholderEntityId = PlayerPlaceholderEntityId,
			FormationBasis = FormationBasis,
			IsPreciseFormation = IsPreciseFormation,
			EcologyGameplayAbp = EcologyGameplayAbp
		};
	}
}
