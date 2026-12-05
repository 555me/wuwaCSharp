using System.Collections.Generic;

public class UiModelInputDataComponent : UiModelComponentBase
{
	private readonly Dictionary<ERotateAxis, float> AxisInputMap = new Dictionary<ERotateAxis, float>
	{
		{
			ERotateAxis.Pitch,
			0f
		},
		{
			ERotateAxis.Yaw,
			0f
		},
		{
			ERotateAxis.Roll,
			0f
		}
	};

	public float GetAxisInput(ERotateAxis axis)
	{
		return AxisInputMap.GetValueOrDefault(axis, 0f);
	}

	public void UpdateAxisInput(ERotateAxis axis, float inputValue)
	{
		AxisInputMap[axis] = inputValue;
	}
}
