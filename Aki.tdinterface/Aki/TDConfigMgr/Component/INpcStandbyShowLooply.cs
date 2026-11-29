using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcStandbyShowLooply : INpcStandbyShowMode
{
	protected new Aki.TDConfigMgr.Component.Fb.INpcStandbyShowLooply? FbInstance;

	protected new INpcStandbyShowLooply_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.INpcLookAtConfig>? _LookAtConfigsCache;

	private bool _LookAtConfigsInited;

	private Aki.TDConfigMgr.Action.IMontageId _RegisteredMontageIdCache;

	private bool _RegisteredMontageIdInited;

	private IIgnoreEntityIdsCollision _IgnoreEntityCollisionCache;

	private bool _IgnoreEntityCollisionInited;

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

	public virtual IIgnoreEntityIdsCollision? IgnoreEntityCollision
	{
		get
		{
			if (_IgnoreEntityCollisionInited)
			{
				return _IgnoreEntityCollisionCache;
			}
			_IgnoreEntityCollisionInited = true;
			if (FbInstance != null)
			{
				_IgnoreEntityCollisionCache = IIgnoreEntityIdsCollision.Create(FbInstance.IgnoreEntityCollision);
			}
			else
			{
				_IgnoreEntityCollisionCache = PocoInterface?.IgnoreEntityCollision;
			}
			return _IgnoreEntityCollisionCache;
		}
		set
		{
			GetOrCreatePoco().IgnoreEntityCollision = value;
			_IgnoreEntityCollisionInited = false;
		}
	}

	public virtual bool? SetFadeInTimeToZero
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SetFadeInTimeToZero;
			}
			return PocoInterface?.SetFadeInTimeToZero;
		}
		set
		{
			GetOrCreatePoco().SetFadeInTimeToZero = value;
		}
	}

	private INpcStandbyShowLooply_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcStandbyShowLooply 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcStandbyShowLooply_SetValue());
	}

	public static INpcStandbyShowLooply Create(Aki.TDConfigMgr.Component.Fb.INpcStandbyShowLooply? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcStandbyShowLooply
		{
			FbInstance = instance
		};
	}

	public static INpcStandbyShowLooply CreateFromSetValue(INpcStandbyShowLooply_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcStandbyShowLooply
		{
			PocoInterface = value
		};
	}

	public new INpcStandbyShowLooply_SetValue ToSetValue()
	{
		return new INpcStandbyShowLooply_SetValue
		{
			Type = Type,
			LookAtConfigs = LookAtConfigs,
			Montage = Montage,
			RegisteredMontageId = RegisteredMontageId,
			FaceExpressionId = FaceExpressionId,
			IgnoreEntityCollision = IgnoreEntityCollision,
			SetFadeInTimeToZero = SetFadeInTimeToZero
		};
	}
}
