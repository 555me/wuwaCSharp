using CSharpScript.Game.Input;
using CSharpScript.Game.Module.SkillButtonUi;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MotorcycleSkillItem : BattleSkillItem
{
	private bool IsPress;

	private float InputValue;

	public override void Refresh(ISkillButtonData? skillButtonData)
	{
		if (skillButtonData == null)
		{
			InputValue = 0f;
		}
		else if (skillButtonData.GetButtonType() == ESkillButtonType.前进)
		{
			InputValue = 1f;
		}
		else if (skillButtonData.GetButtonType() == ESkillButtonType.刹车)
		{
			InputValue = -1f;
		}
		else
		{
			InputValue = 0f;
		}
		base.Refresh(skillButtonData);
	}

	public void RefreshSkillIconByResId(string resourceId)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetSkillIcon(resourcePath);
	}

	protected override void OnSkillButtonPressed()
	{
		if (InputValue == 0f)
		{
			base.OnSkillButtonPressed();
			return;
		}
		IsPress = true;
		ClickEffect?.Play();
		InputController.Instance.InputAxis(EInputAxis.MoveForward, InputValue);
	}

	protected override void OnSkillButtonReleased()
	{
		if (InputValue == 0f)
		{
			base.OnSkillButtonReleased();
			return;
		}
		IsPress = false;
		InputController.Instance.InputAxis(EInputAxis.MoveForward, 0f);
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		if (IsPress)
		{
			InputController.Instance.InputAxis(EInputAxis.MoveForward, InputValue);
		}
	}

	protected override void OnBeforeHide()
	{
		base.OnBeforeHide();
		IsPress = false;
	}

	public override void OnInputAction(bool bForcePlayClickEffect = false)
	{
		if (InputValue == 0f)
		{
			base.OnInputAction(bForcePlayClickEffect);
		}
		else
		{
			ClickEffect?.Play();
		}
	}
}
