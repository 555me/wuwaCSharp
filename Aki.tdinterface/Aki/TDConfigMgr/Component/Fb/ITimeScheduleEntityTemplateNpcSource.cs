using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITimeScheduleEntityTemplateNpcSource : ITimeScheduleNpcSource
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITimeScheduleEntityTemplateNpcSource Instance;

	private List<string> _TemplateIdsCache;

	private bool _TemplateIdsInited;

	public override ETimeScheduleNpcSourceType Type => (ETimeScheduleNpcSourceType)Instance.Type;

	public virtual List<string> TemplateIds
	{
		get
		{
			if (_TemplateIdsInited)
			{
				return _TemplateIdsCache;
			}
			_TemplateIdsInited = true;
			int templateIdsLength = Instance.TemplateIdsLength;
			_TemplateIdsCache = new List<string>(templateIdsLength);
			for (int i = 0; i < templateIdsLength; i++)
			{
				_TemplateIdsCache.Add(Instance.TemplateIds(i));
			}
			return _TemplateIdsCache;
		}
	}

	public static ITimeScheduleEntityTemplateNpcSource Create(Aki.UniverseEditor.Interface.Fbs.Component.ITimeScheduleEntityTemplateNpcSource? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITimeScheduleEntityTemplateNpcSource
		{
			Instance = instance.Value
		};
	}
}
