using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPatrolSplineT
{
	public ESplineType Type { get; set; }

	public TPatrolCycleOptionUnion CycleOption { get; set; }

	public bool IsNavigation { get; set; }

	public float TurnSpeed { get; set; }

	public bool IsFloating { get; set; }

	public List<IPatrolPositionRefreshConfigT> PositionRefreshConfigs { get; set; }

	public List<IPatrolSplinePointT> Points { get; set; }

	public IPatrolRangeT PatrolRange { get; set; }

	public byte NullMask { get; set; }

	public IPatrolSplineT()
	{
		Type = ESplineType.Common;
		CycleOption = null;
		IsNavigation = false;
		TurnSpeed = 0f;
		IsFloating = false;
		PositionRefreshConfigs = null;
		Points = null;
		PatrolRange = null;
		NullMask = 0;
	}
}
