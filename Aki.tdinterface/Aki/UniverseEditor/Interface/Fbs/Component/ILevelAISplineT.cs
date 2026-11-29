using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILevelAISplineT
{
	public ESplineType Type { get; set; }

	public int EntityId { get; set; }

	public ILevelAiCycleLooplyT CycleOption { get; set; }

	public bool UsePathFinding { get; set; }

	public bool IsPassEveryKeyPoint { get; set; }

	public List<ILevelAISplinePointT> Points { get; set; }

	public byte NullMask { get; set; }

	public ILevelAISplineT()
	{
		Type = ESplineType.Common;
		EntityId = 0;
		CycleOption = null;
		UsePathFinding = false;
		IsPassEveryKeyPoint = false;
		Points = null;
		NullMask = 0;
	}
}
