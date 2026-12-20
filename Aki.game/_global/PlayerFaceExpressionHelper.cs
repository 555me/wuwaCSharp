using Aki.TDConfigMgr.Action;
using UnrealEngine;

public static class PlayerFaceExpressionHelper
{
	private const float FACE_BLEND_TIME = 0.5f;

	public static string? ResolvePath(int expressionId, out bool closeBlink)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		closeBlink = false;
		IFaceExpressionConfigData val = FaceExpressionConfig.Instance?.GetFaceExpressionConfig(expressionId);
		if (val == null || (int)val.FaceExpression.Type != 2)
		{
			return null;
		}
		IFaceExpressionAnimSequenceConfig val2;
		if (val.MaleVariant != null)
		{
			PlayerInfoModel instance = PlayerInfoModel.Instance;
			if (instance == null || instance.GetPlayerGender() != EPlayerGender.Female)
			{
				IFaceExpressionConfig maleVariant = val.MaleVariant;
				val2 = (IFaceExpressionAnimSequenceConfig)(object)((maleVariant is IFaceExpressionAnimSequenceConfig) ? maleVariant : null);
				goto IL_0061;
			}
		}
		IFaceExpressionConfig faceExpression = val.FaceExpression;
		val2 = (IFaceExpressionAnimSequenceConfig)(object)((faceExpression is IFaceExpressionAnimSequenceConfig) ? faceExpression : null);
		goto IL_0061;
		IL_0061:
		closeBlink = val.CloseAutoBlink == true;
		if (val2 == null)
		{
			return null;
		}
		return val2.Path;
	}

	public static UAnimMontage? Play(CharacterAnimationComponent animComp, UAnimSequence anim, bool closeBlink, out bool blinkChanged)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		blinkChanged = false;
		UAnimInstance mainAnimInstance = animComp.MainAnimInstance;
		if (mainAnimInstance == null || !((UnrealObject)mainAnimInstance).IsValid())
		{
			return null;
		}
		mainAnimInstance.StopSlotAnimation(0.5f, CharacterNameDefines.Instance.FACE_SLOT);
		UAnimMontage val = mainAnimInstance.PlaySlotAnimationAsDynamicMontage((UAnimSequenceBase)(object)anim, CharacterNameDefines.Instance.FACE_SLOT, 0.5f, 0.5f, 1f, 1, -1f, 0f, false);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return null;
		}
		mainAnimInstance.Montage_SetNextSection(CharacterNameDefines.Instance.DEFAULT_SECTION_NAME, CharacterNameDefines.Instance.DEFAULT_SECTION_NAME, val);
		if (closeBlink && !animComp.DisableBlink)
		{
			animComp.DisableBlink = true;
			blinkChanged = true;
		}
		return val;
	}

	public static void Stop(CharacterAnimationComponent? animComp, UAnimMontage? montage, bool restoreBlink)
	{
		if (animComp != null)
		{
			UAnimInstance mainAnimInstance = animComp.MainAnimInstance;
			if (montage != null && mainAnimInstance != null && ((UnrealObject)mainAnimInstance).IsValid() && ((UnrealObject)montage).IsValid())
			{
				mainAnimInstance.Montage_Stop(0.5f, montage);
			}
			if (restoreBlink)
			{
				animComp.DisableBlink = false;
			}
		}
	}
}
