using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IWarningPreformActivateStateRecordEntity : IWarningPreformType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IWarningPreformActivateStateRecordEntity Instance;

	private List<int> _TargetEntityIdsCache;

	private bool _TargetEntityIdsInited;

	public override EWarningPreformType Type => (EWarningPreformType)Instance.Type;

	public virtual List<int> TargetEntityIds
	{
		get
		{
			if (_TargetEntityIdsInited)
			{
				return _TargetEntityIdsCache;
			}
			_TargetEntityIdsInited = true;
			int targetEntityIdsLength = Instance.TargetEntityIdsLength;
			_TargetEntityIdsCache = new List<int>(targetEntityIdsLength);
			for (int i = 0; i < targetEntityIdsLength; i++)
			{
				_TargetEntityIdsCache.Add(Instance.TargetEntityIds(i));
			}
			return _TargetEntityIdsCache;
		}
	}

	public static IWarningPreformActivateStateRecordEntity Create(Aki.UniverseEditor.Interface.Fbs.Quest.IWarningPreformActivateStateRecordEntity? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWarningPreformActivateStateRecordEntity
		{
			Instance = instance.Value
		};
	}
}
