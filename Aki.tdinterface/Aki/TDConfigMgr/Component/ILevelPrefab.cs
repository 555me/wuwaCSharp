using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ILevelPrefab : IModelConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.ILevelPrefab? FbInstance;

	protected new ILevelPrefab_SetValue? PocoInterface;

	private List<IPrefabStateConfig> _PrefabStateListCache;

	private bool _PrefabStateListInited;

	private List<IPrefabEffectConfig> _EffectStateListCache;

	private bool _EffectStateListInited;

	public override EModelType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EModelType.LevelPrefab;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ELevelPrefabBpType BlueprintPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BlueprintPath;
			}
			if (PocoInterface == null)
			{
				return ELevelPrefabBpType.Item;
			}
			return PocoInterface.BlueprintPath;
		}
		set
		{
			GetOrCreatePoco().BlueprintPath = value;
		}
	}

	public virtual string PrefabPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PrefabPath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.PrefabPath;
		}
		set
		{
			GetOrCreatePoco().PrefabPath = value;
		}
	}

	public virtual int? NameOffsetZ
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NameOffsetZ;
			}
			return PocoInterface?.NameOffsetZ;
		}
		set
		{
			GetOrCreatePoco().NameOffsetZ = value;
		}
	}

	public virtual List<IPrefabStateConfig> PrefabStateList
	{
		get
		{
			if (_PrefabStateListInited)
			{
				return _PrefabStateListCache;
			}
			_PrefabStateListInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IPrefabStateConfig> prefabStateList = FbInstance.PrefabStateList;
				if (prefabStateList != null)
				{
					_PrefabStateListCache = new List<IPrefabStateConfig>(prefabStateList.Count);
					for (int i = 0; i < prefabStateList.Count; i++)
					{
						_PrefabStateListCache.Add(IPrefabStateConfig.Create(prefabStateList[i]));
					}
				}
			}
			else
			{
				_PrefabStateListCache = PocoInterface?.PrefabStateList;
			}
			return _PrefabStateListCache;
		}
		set
		{
			GetOrCreatePoco().PrefabStateList = value;
			_PrefabStateListInited = false;
		}
	}

	public virtual List<IPrefabEffectConfig> EffectStateList
	{
		get
		{
			if (_EffectStateListInited)
			{
				return _EffectStateListCache;
			}
			_EffectStateListInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IPrefabEffectConfig> effectStateList = FbInstance.EffectStateList;
				if (effectStateList != null)
				{
					_EffectStateListCache = new List<IPrefabEffectConfig>(effectStateList.Count);
					for (int i = 0; i < effectStateList.Count; i++)
					{
						_EffectStateListCache.Add(IPrefabEffectConfig.Create(effectStateList[i]));
					}
				}
			}
			else
			{
				_EffectStateListCache = PocoInterface?.EffectStateList;
			}
			return _EffectStateListCache;
		}
		set
		{
			GetOrCreatePoco().EffectStateList = value;
			_EffectStateListInited = false;
		}
	}

	private ILevelPrefab_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILevelPrefab 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILevelPrefab_SetValue());
	}

	public static ILevelPrefab Create(Aki.TDConfigMgr.Component.Fb.ILevelPrefab? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILevelPrefab
		{
			FbInstance = instance
		};
	}

	public static ILevelPrefab CreateFromSetValue(ILevelPrefab_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILevelPrefab
		{
			PocoInterface = value
		};
	}

	public new ILevelPrefab_SetValue ToSetValue()
	{
		return new ILevelPrefab_SetValue
		{
			Type = Type,
			BlueprintPath = BlueprintPath,
			PrefabPath = PrefabPath,
			NameOffsetZ = NameOffsetZ,
			PrefabStateList = PrefabStateList,
			EffectStateList = EffectStateList
		};
	}
}
