using CSharpScript.Game.Module.BattleUi;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickHack;

public abstract class QuickHackTargetSelector
{
	protected int SelectRange;

	protected int ScreenRadiusSquared;

	private FVector2D RefScreenPosition;

	public virtual void Init(int selectRange, int selectScreenRadius)
	{
		SelectRange = selectRange;
		if (selectScreenRadius < 0)
		{
			ScreenRadiusSquared = int.MaxValue;
		}
		else
		{
			ScreenRadiusSquared = selectScreenRadius * selectScreenRadius;
		}
	}

	public virtual void Clear()
	{
	}

	public virtual void OnExecuteExtraEffect(EQuickHackSkillExtraEffect type)
	{
	}

	public abstract bool UpdateTargetInfo(float delta);

	public abstract IQuickHackLockTargetInfo GetLockTargetInfo();

	public abstract IQuickHackOnScreenTargetInfo GetOnScreenTargetInfo();

	protected bool ProjectWorldToScreen(FVectorDouble worldLocation, Vector2D outScreenPosition, float extend = 0.1f)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		TsCharacterController characterController = Global.CharacterController;
		if (characterController == null)
		{
			return false;
		}
		if (!UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref worldLocation, ref RefScreenPosition, false))
		{
			return false;
		}
		FVector2D refScreenPosition = RefScreenPosition;
		outScreenPosition.Set((double)refScreenPosition.X, (double)refScreenPosition.Y);
		BattleUiModel instance = BattleUiModel.Instance;
		Vector2D viewportSize = instance.ViewportSize;
		double num = viewportSize.X * (double)extend;
		double num2 = viewportSize.Y * (double)extend;
		if (outScreenPosition.X < 0.0 - num || outScreenPosition.X > viewportSize.X + num || outScreenPosition.Y < 0.0 - num2 || outScreenPosition.Y > viewportSize.Y + num2)
		{
			return false;
		}
		outScreenPosition.MultiplyEqual((double)instance.ScreenPositionScale).AdditionEqual(instance.ScreenPositionOffset);
		outScreenPosition.Y = 0.0 - outScreenPosition.Y;
		return true;
	}
}
