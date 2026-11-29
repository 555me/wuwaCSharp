using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcStandbySit : INpcStandbyShowMode
{
	protected new Aki.TDConfigMgr.Component.Fb.INpcStandbySit? FbInstance;

	protected new INpcStandbySit_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.INpcLookAtConfig>? _LookAtConfigsCache;

	private bool _LookAtConfigsInited;

	private Aki.TDConfigMgr.Action.IMontageId _RegisteredMontageIdCache;

	private bool _RegisteredMontageIdInited;

	public override ENpcStandbyShowMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENpcStandbyShowMode.Finite;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override List<Aki.TDConfigMgr.Action.INpcLookAtConfig>? LookAtConfigs
	{
		get
		{
			if (_LookAtConfigsInited)
			{
				return _LookAtConfigsCache;
			}
			_LookAtConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.INpcLookAtConfig> lookAtConfigs = FbInstance.LookAtConfigs;
				if (lookAtConfigs != null)
				{
					_LookAtConfigsCache = new List<Aki.TDConfigMgr.Action.INpcLookAtConfig>(lookAtConfigs.Count);
					for (int i = 0; i < lookAtConfigs.Count; i++)
					{
						_LookAtConfigsCache.Add(Aki.TDConfigMgr.Action.INpcLookAtConfig.Create(lookAtConfigs[i]));
					}
				}
			}
			else
			{
				_LookAtConfigsCache = PocoInterface?.LookAtConfigs;
			}
			return _LookAtConfigsCache;
		}
		set
		{
			GetOrCreatePoco().LookAtConfigs = value;
			_LookAtConfigsInited = false;
		}
	}

	public virtual string? Montage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Montage;
			}
			return PocoInterface?.Montage;
		}
		set
		{
			GetOrCreatePoco().Montage = value;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IMontageId? RegisteredMontageId
	{
		get
		{
			if (_RegisteredMontageIdInited)
			{
				return _RegisteredMontageIdCache;
			}
			_RegisteredMontageIdInited = true;
			if (FbInstance != null)
			{
				_RegisteredMontageIdCache = Aki.TDConfigMgr.Action.IMontageId.Create(FbInstance.RegisteredMontageId);
			}
			else
			{
				_RegisteredMontageIdCache = PocoInterface?.RegisteredMontageId;
			}
			return _RegisteredMontageIdCache;
		}
		set
		{
			GetOrCreatePoco().RegisteredMontageId = value;
			_RegisteredMontageIdInited = false;
		}
	}

	public virtual int? FaceExpressionId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FaceExpressionId;
			}
			return PocoInterface?.FaceExpressionId;
		}
		set
		{
			GetOrCreatePoco().FaceExpressionId = value;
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

	private INpcStandbySit_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcStandbySit 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcStandbySit_SetValue());
	}

	public static INpcStandbySit Create(Aki.TDConfigMgr.Component.Fb.INpcStandbySit? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcStandbySit
		{
			FbInstance = instance
		};
	}

	public static INpcStandbySit CreateFromSetValue(INpcStandbySit_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcStandbySit
		{
			PocoInterface = value
		};
	}

	public new INpcStandbySit_SetValue ToSetValue()
	{
		return new INpcStandbySit_SetValue
		{
			Type = Type,
			LookAtConfigs = LookAtConfigs,
			Montage = Montage,
			RegisteredMontageId = RegisteredMontageId,
			FaceExpressionId = FaceExpressionId,
			PosEntityId = PosEntityId
		};
	}
}
