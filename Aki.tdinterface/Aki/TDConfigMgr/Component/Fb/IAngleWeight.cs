using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAngleWeight : IExploreSkillSearchTargetCfg
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAngleWeight Instance;

	private List<IEntityAngleWeight> _AngleWeightCache;

	private bool _AngleWeightInited;

	public override EExploreSkillSearchTargetCfg Type => (EExploreSkillSearchTargetCfg)Instance.Type;

	public virtual List<IEntityAngleWeight> AngleWeight
	{
		get
		{
			if (_AngleWeightInited)
			{
				return _AngleWeightCache;
			}
			_AngleWeightInited = true;
			int angleWeightLength = Instance.AngleWeightLength;
			_AngleWeightCache = new List<IEntityAngleWeight>(angleWeightLength);
			for (int i = 0; i < angleWeightLength; i++)
			{
				_AngleWeightCache.Add(IEntityAngleWeight.Create(Instance.AngleWeight(i)));
			}
			return _AngleWeightCache;
		}
	}

	public static IAngleWeight Create(Aki.UniverseEditor.Interface.Fbs.Component.IAngleWeight? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAngleWeight
		{
			Instance = instance.Value
		};
	}
}
