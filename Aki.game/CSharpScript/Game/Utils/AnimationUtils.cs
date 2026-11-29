using UnrealEngine;

namespace CSharpScript.Game.Utils;

public class AnimationUtils
{
	public static void GetRootLocationCurveValue(Entity entity, Vector outV)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		outV.Reset();
		if (((ObjectBase)entity).Valid)
		{
			UAnimInstance val = entity.GetComponent<CharacterAnimationComponent>()?.MainAnimInstance;
			if (val != null)
			{
				float curveValue = val.GetCurveValue(CharacterNameDefines.Instance.ROOT_X);
				float curveValue2 = val.GetCurveValue(CharacterNameDefines.Instance.ROOT_Y);
				float curveValue3 = val.GetCurveValue(CharacterNameDefines.Instance.ROOT_Z);
				outV.Set((double)curveValue, (double)curveValue2, (double)curveValue3);
			}
		}
	}

	public static void GetRootLocationCurveValueWithDelta(Entity entity, float deltaTime, Vector outV)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		outV.Reset();
		if (((ObjectBase)entity).Valid)
		{
			UAnimInstance val = entity.GetComponent<CharacterAnimationComponent>()?.MainAnimInstance;
			if (val != null)
			{
				float mainAnimsCurveValueWithDelta = val.GetMainAnimsCurveValueWithDelta(CharacterNameDefines.Instance.ROOT_X, deltaTime, false, false);
				float mainAnimsCurveValueWithDelta2 = val.GetMainAnimsCurveValueWithDelta(CharacterNameDefines.Instance.ROOT_Y, deltaTime, false, false);
				float mainAnimsCurveValueWithDelta3 = val.GetMainAnimsCurveValueWithDelta(CharacterNameDefines.Instance.ROOT_Z, deltaTime, false, false);
				outV.Set((double)mainAnimsCurveValueWithDelta, (double)mainAnimsCurveValueWithDelta2, (double)mainAnimsCurveValueWithDelta3);
			}
		}
	}
}
