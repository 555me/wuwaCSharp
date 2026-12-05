using UnrealEngine;

namespace CSharpScript.Game.Render;

public class EffectConstParameter
{
	public FName Name;

	public object Value;

	public EffectConstParameter(FName name, object value)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Name = name;
		Value = value;
	}
}
