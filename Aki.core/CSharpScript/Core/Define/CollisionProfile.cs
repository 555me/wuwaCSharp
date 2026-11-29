using UnrealEngine;

namespace CSharpScript.Core.Define;

public class CollisionProfile
{
	[StaticVariableRuleIgnore]
	public static readonly FName Custom = FNameUtil.GetDynamicFName("Custom").Value;

	[StaticVariableRuleIgnore]
	public static readonly FName NoCollision = FNameUtil.GetDynamicFName("NoCollision").Value;

	static CollisionProfile()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
	}
}
