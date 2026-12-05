using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRecallConditionByTemplate : IRecallConditionBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRecallConditionByTemplate Instance;

	private List<string> _TemplatesCache;

	private bool _TemplatesInited;

	private List<int> _AreaIdsCache;

	private bool _AreaIdsInited;

	public override ERecallConditionType Type => (ERecallConditionType)Instance.Type;

	public override ERecallOperation Operation => (ERecallOperation)Instance.Operation;

	public virtual List<string> Templates
	{
		get
		{
			if (_TemplatesInited)
			{
				return _TemplatesCache;
			}
			_TemplatesInited = true;
			int templatesLength = Instance.TemplatesLength;
			_TemplatesCache = new List<string>(templatesLength);
			for (int i = 0; i < templatesLength; i++)
			{
				_TemplatesCache.Add(Instance.Templates(i));
			}
			return _TemplatesCache;
		}
	}

	public virtual List<int> AreaIds
	{
		get
		{
			if (_AreaIdsInited)
			{
				return _AreaIdsCache;
			}
			_AreaIdsInited = true;
			int areaIdsLength = Instance.AreaIdsLength;
			_AreaIdsCache = new List<int>(areaIdsLength);
			for (int i = 0; i < areaIdsLength; i++)
			{
				_AreaIdsCache.Add(Instance.AreaIds(i));
			}
			return _AreaIdsCache;
		}
	}

	public static IRecallConditionByTemplate Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRecallConditionByTemplate? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRecallConditionByTemplate
		{
			Instance = instance.Value
		};
	}
}
