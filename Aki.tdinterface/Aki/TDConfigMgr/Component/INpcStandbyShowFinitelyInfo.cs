using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcStandbyShowFinitelyInfo
{
	protected Aki.TDConfigMgr.Component.Fb.INpcStandbyShowFinitelyInfo? FbInstance;

	protected INpcStandbyShowFinitelyInfo_SetValue? PocoInterface;

	private IMontageId _RegisteredMontageIdCache;

	private bool _RegisteredMontageIdInited;

	private IIgnoreEntityIdsCollision _IgnoreEntityCollisionCache;

	private bool _IgnoreEntityCollisionInited;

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

	public virtual IMontageId? RegisteredMontageId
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
				_RegisteredMontageIdCache = IMontageId.Create(FbInstance.RegisteredMontageId);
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

	public virtual int Time
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Time;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Time;
		}
		set
		{
			GetOrCreatePoco().Time = value;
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

	private INpcStandbyShowFinitelyInfo_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcStandbyShowFinitelyInfo 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcStandbyShowFinitelyInfo_SetValue());
	}

	public static INpcStandbyShowFinitelyInfo Create(Aki.TDConfigMgr.Component.Fb.INpcStandbyShowFinitelyInfo? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcStandbyShowFinitelyInfo
		{
			FbInstance = instance
		};
	}

	public static INpcStandbyShowFinitelyInfo CreateFromSetValue(INpcStandbyShowFinitelyInfo_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcStandbyShowFinitelyInfo
		{
			PocoInterface = value
		};
	}

	public INpcStandbyShowFinitelyInfo_SetValue ToSetValue()
	{
		return new INpcStandbyShowFinitelyInfo_SetValue
		{
			Montage = Montage,
			RegisteredMontageId = RegisteredMontageId,
			FaceExpressionId = FaceExpressionId,
			Time = Time,
			IgnoreEntityCollision = IgnoreEntityCollision
		};
	}
}
