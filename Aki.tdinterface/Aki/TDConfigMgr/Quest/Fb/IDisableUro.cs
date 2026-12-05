using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IDisableUro : ILogicProgramSpecialProcessOperation
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IDisableUro Instance;

	private List<int> _EntityIdsCache;

	private bool _EntityIdsInited;

	public override ELogicProgramSpecialProcess Type => (ELogicProgramSpecialProcess)Instance.Type;

	public virtual List<int> EntityIds
	{
		get
		{
			if (_EntityIdsInited)
			{
				return _EntityIdsCache;
			}
			_EntityIdsInited = true;
			int entityIdsLength = Instance.EntityIdsLength;
			_EntityIdsCache = new List<int>(entityIdsLength);
			for (int i = 0; i < entityIdsLength; i++)
			{
				_EntityIdsCache.Add(Instance.EntityIds(i));
			}
			return _EntityIdsCache;
		}
	}

	public static IDisableUro Create(Aki.UniverseEditor.Interface.Fbs.Quest.IDisableUro? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDisableUro
		{
			Instance = instance.Value
		};
	}
}
