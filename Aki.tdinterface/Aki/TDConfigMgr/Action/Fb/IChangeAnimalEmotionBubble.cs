using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IChangeAnimalEmotionBubble : IExecClientBattleActionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IChangeAnimalEmotionBubble Instance;

	private List<int> _AnimalEntityIdsCache;

	private bool _AnimalEntityIdsInited;

	public override EExecClientBattleActionType Type => (EExecClientBattleActionType)Instance.Type;

	public virtual List<int> AnimalEntityIds
	{
		get
		{
			if (_AnimalEntityIdsInited)
			{
				return _AnimalEntityIdsCache;
			}
			_AnimalEntityIdsInited = true;
			int animalEntityIdsLength = Instance.AnimalEntityIdsLength;
			_AnimalEntityIdsCache = new List<int>(animalEntityIdsLength);
			for (int i = 0; i < animalEntityIdsLength; i++)
			{
				_AnimalEntityIdsCache.Add(Instance.AnimalEntityIds(i));
			}
			return _AnimalEntityIdsCache;
		}
	}

	public virtual string MontagePath => Instance.MontagePath;

	public virtual string EmotionName => Instance.EmotionName;

	public static IChangeAnimalEmotionBubble Create(Aki.UniverseEditor.Interface.Fbs.Action.IChangeAnimalEmotionBubble? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IChangeAnimalEmotionBubble
		{
			Instance = instance.Value
		};
	}
}
