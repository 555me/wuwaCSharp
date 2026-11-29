using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEffectSplineT
{
	public ESplineType Type { get; set; }

	public string Effect { get; set; }

	public TEffectSplineCreateOptionUnion CreateOption { get; set; }

	public List<ICommonSplinePointT> Points { get; set; }

	public IEffectSplineT()
	{
		Type = ESplineType.Common;
		Effect = null;
		CreateOption = null;
		Points = null;
	}
}
