using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ILevelPrefab : IModelConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ILevelPrefab Instance;

	private List<IPrefabStateConfig> _PrefabStateListCache;

	private bool _PrefabStateListInited;

	private List<IPrefabEffectConfig> _EffectStateListCache;

	private bool _EffectStateListInited;

	public override EModelType Type => (EModelType)Instance.Type;

	public virtual ELevelPrefabBpType BlueprintPath => (ELevelPrefabBpType)Instance.BlueprintPath;

	public virtual string PrefabPath => Instance.PrefabPath;

	public virtual int? NameOffsetZ
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.NameOffsetZ;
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
			int prefabStateListLength = Instance.PrefabStateListLength;
			_PrefabStateListCache = new List<IPrefabStateConfig>(prefabStateListLength);
			for (int i = 0; i < prefabStateListLength; i++)
			{
				_PrefabStateListCache.Add(IPrefabStateConfig.Create(Instance.PrefabStateList(i)));
			}
			return _PrefabStateListCache;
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
			int effectStateListLength = Instance.EffectStateListLength;
			_EffectStateListCache = new List<IPrefabEffectConfig>(effectStateListLength);
			for (int i = 0; i < effectStateListLength; i++)
			{
				_EffectStateListCache.Add(IPrefabEffectConfig.Create(Instance.EffectStateList(i)));
			}
			return _EffectStateListCache;
		}
	}

	public static ILevelPrefab Create(Aki.UniverseEditor.Interface.Fbs.Component.ILevelPrefab? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILevelPrefab
		{
			Instance = instance.Value
		};
	}
}
