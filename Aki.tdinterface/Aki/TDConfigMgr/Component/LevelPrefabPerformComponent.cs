using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class LevelPrefabPerformComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.LevelPrefabPerformComponent? FbInstance;

	protected new LevelPrefabPerformComponent_SetValue? PocoInterface;

	private List<ITowardEntityConfig>? _TowardEntityCache;

	private bool _TowardEntityInited;

	private ILevelPrefabParamsConfig _PrefabParamsCache;

	private bool _PrefabParamsInited;

	private List<IPrefabCompTransform>? _CompTransformCache;

	private bool _CompTransformInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual List<ITowardEntityConfig>? TowardEntity
	{
		get
		{
			if (_TowardEntityInited)
			{
				return _TowardEntityCache;
			}
			_TowardEntityInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.ITowardEntityConfig> towardEntity = FbInstance.TowardEntity;
				if (towardEntity != null)
				{
					_TowardEntityCache = new List<ITowardEntityConfig>(towardEntity.Count);
					for (int i = 0; i < towardEntity.Count; i++)
					{
						_TowardEntityCache.Add(ITowardEntityConfig.Create(towardEntity[i]));
					}
				}
			}
			else
			{
				_TowardEntityCache = PocoInterface?.TowardEntity;
			}
			return _TowardEntityCache;
		}
		set
		{
			GetOrCreatePoco().TowardEntity = value;
			_TowardEntityInited = false;
		}
	}

	public virtual ILevelPrefabParamsConfig? PrefabParams
	{
		get
		{
			if (_PrefabParamsInited)
			{
				return _PrefabParamsCache;
			}
			_PrefabParamsInited = true;
			if (FbInstance != null)
			{
				_PrefabParamsCache = ILevelPrefabParamsConfig.Create(FbInstance.PrefabParams);
			}
			else
			{
				_PrefabParamsCache = PocoInterface?.PrefabParams;
			}
			return _PrefabParamsCache;
		}
		set
		{
			GetOrCreatePoco().PrefabParams = value;
			_PrefabParamsInited = false;
		}
	}

	public virtual List<IPrefabCompTransform>? CompTransform
	{
		get
		{
			if (_CompTransformInited)
			{
				return _CompTransformCache;
			}
			_CompTransformInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IPrefabCompTransform> compTransform = FbInstance.CompTransform;
				if (compTransform != null)
				{
					_CompTransformCache = new List<IPrefabCompTransform>(compTransform.Count);
					for (int i = 0; i < compTransform.Count; i++)
					{
						_CompTransformCache.Add(IPrefabCompTransform.Create(compTransform[i]));
					}
				}
			}
			else
			{
				_CompTransformCache = PocoInterface?.CompTransform;
			}
			return _CompTransformCache;
		}
		set
		{
			GetOrCreatePoco().CompTransform = value;
			_CompTransformInited = false;
		}
	}

	private LevelPrefabPerformComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("LevelPrefabPerformComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new LevelPrefabPerformComponent_SetValue());
	}

	public static LevelPrefabPerformComponent Create(Aki.TDConfigMgr.Component.Fb.LevelPrefabPerformComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new LevelPrefabPerformComponent
		{
			FbInstance = instance
		};
	}

	public static LevelPrefabPerformComponent CreateFromSetValue(LevelPrefabPerformComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new LevelPrefabPerformComponent
		{
			PocoInterface = value
		};
	}

	public new LevelPrefabPerformComponent_SetValue ToSetValue()
	{
		return new LevelPrefabPerformComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			TowardEntity = TowardEntity,
			PrefabParams = PrefabParams,
			CompTransform = CompTransform
		};
	}
}
