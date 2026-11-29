using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRandomNpcRule : IRefreshRule
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRandomNpcRule Instance;

	private List<IFixedDateTime> _DateTimeListCache;

	private bool _DateTimeListInited;

	private IProbabilityRefreshGroup? _ProbabilityRefreshGroupCache;

	private bool _ProbabilityRefreshGroupInited;

	public override ERefreshRule Type => (ERefreshRule)Instance.Type;

	public virtual List<IFixedDateTime> DateTimeList
	{
		get
		{
			if (_DateTimeListInited)
			{
				return _DateTimeListCache;
			}
			_DateTimeListInited = true;
			int dateTimeListLength = Instance.DateTimeListLength;
			_DateTimeListCache = new List<IFixedDateTime>(dateTimeListLength);
			for (int i = 0; i < dateTimeListLength; i++)
			{
				_DateTimeListCache.Add(IFixedDateTime.Create(Instance.DateTimeList(i)));
			}
			return _DateTimeListCache;
		}
	}

	public virtual IProbabilityRefreshGroup ProbabilityRefreshGroup
	{
		get
		{
			if (_ProbabilityRefreshGroupInited)
			{
				return _ProbabilityRefreshGroupCache;
			}
			_ProbabilityRefreshGroupInited = true;
			_ProbabilityRefreshGroupCache = IProbabilityRefreshGroup.Create(Instance.ProbabilityRefreshGroup);
			return _ProbabilityRefreshGroupCache;
		}
	}

	public static IRandomNpcRule Create(Aki.UniverseEditor.Interface.Fbs.Component.IRandomNpcRule? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRandomNpcRule
		{
			Instance = instance.Value
		};
	}
}
