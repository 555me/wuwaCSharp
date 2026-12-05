using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISearchlightRotateT
{
	public EProceduralVisualType Type { get; set; }

	public IConditionGroupT Condition { get; set; }

	public string RotateNode { get; set; }

	public float MaxAngleSpeed { get; set; }

	public ESearchlightRotateAxis Axis { get; set; }

	public List<ISnapAngleConfigT> SnapConfigs { get; set; }

	public byte NullMask { get; set; }

	public ISearchlightRotateT()
	{
		Type = EProceduralVisualType.LookAt;
		Condition = null;
		RotateNode = null;
		MaxAngleSpeed = 0f;
		Axis = ESearchlightRotateAxis.Yaw;
		SnapConfigs = null;
		NullMask = 0;
	}
}
