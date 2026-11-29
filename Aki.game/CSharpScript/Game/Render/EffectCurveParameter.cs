using UnrealEngine;

namespace CSharpScript.Game.Render;

public class EffectCurveParameter
{
	public FName Name;

	public object Value;

	public EffectCurveParameter(FName name, object parameter)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Name = name;
		Value = parameter;
	}
}
