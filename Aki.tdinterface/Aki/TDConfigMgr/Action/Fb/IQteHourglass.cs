using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IQteHourglass : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IQteHourglass Instance;

	private List<int>? _QteIdsCache;

	private bool _QteIdsInited;

	private List<IQteHourglassConfig>? _QteConfigsCache;

	private bool _QteConfigsInited;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual List<int>? QteIds
	{
		get
		{
			if (_QteIdsInited)
			{
				return _QteIdsCache;
			}
			_QteIdsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int qteIdsLength = Instance.QteIdsLength;
			_QteIdsCache = new List<int>(qteIdsLength);
			for (int i = 0; i < qteIdsLength; i++)
			{
				_QteIdsCache.Add(Instance.QteIds(i));
			}
			return _QteIdsCache;
		}
	}

	public virtual List<IQteHourglassConfig>? QteConfigs
	{
		get
		{
			if (_QteConfigsInited)
			{
				return _QteConfigsCache;
			}
			_QteConfigsInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int qteConfigsLength = Instance.QteConfigsLength;
			_QteConfigsCache = new List<IQteHourglassConfig>(qteConfigsLength);
			for (int i = 0; i < qteConfigsLength; i++)
			{
				_QteConfigsCache.Add(IQteHourglassConfig.Create(Instance.QteConfigs(i)));
			}
			return _QteConfigsCache;
		}
	}

	public static IQteHourglass Create(Aki.UniverseEditor.Interface.Fbs.Action.IQteHourglass? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQteHourglass
		{
			Instance = instance.Value
		};
	}
}
