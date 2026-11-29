using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWuWaGoLevelCenter : IWuWaGoEntityBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoLevelCenter Instance;

	private List<int> _LevelEntityIdsCache;

	private bool _LevelEntityIdsInited;

	public override EWuWaGoEntityType Type => (EWuWaGoEntityType)Instance.Type;

	public virtual string LevelKey => Instance.LevelKey;

	public virtual List<int> LevelEntityIds
	{
		get
		{
			if (_LevelEntityIdsInited)
			{
				return _LevelEntityIdsCache;
			}
			_LevelEntityIdsInited = true;
			int levelEntityIdsLength = Instance.LevelEntityIdsLength;
			_LevelEntityIdsCache = new List<int>(levelEntityIdsLength);
			for (int i = 0; i < levelEntityIdsLength; i++)
			{
				_LevelEntityIdsCache.Add(Instance.LevelEntityIds(i));
			}
			return _LevelEntityIdsCache;
		}
	}

	public virtual string? EdActorPath => null;

	public static IWuWaGoLevelCenter Create(Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoLevelCenter? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWuWaGoLevelCenter
		{
			Instance = instance.Value
		};
	}
}
