using System.Collections.Generic;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.SkillButtonUi;

namespace CSharpScript.Game.Module.FirstPersonTurret.View;

public class FirstPersonTurretSkillItem : BattleSkillItem
{
	private ESkillButtonType? TurretButtonType;

	private readonly HashSet<string> DisabledActionNameSet = new HashSet<string>();

	public override void Initialize(object? param = null)
	{
		if (param is FirstPersonTurretSkillItemParam firstPersonTurretSkillItemParam)
		{
			TurretButtonType = firstPersonTurretSkillItemParam.ButtonType;
			base.Initialize(firstPersonTurretSkillItemParam.InputIndex);
		}
		else
		{
			TurretButtonType = null;
			base.Initialize(param);
		}
	}

	public override void Refresh(ISkillButtonData? skillButtonData)
	{
		base.Refresh(skillButtonData);
		DisableActionInput();
	}

	public override void RefreshKey()
	{
		KeyItem?.SetActive(visibility: false);
	}

	public override void Reset()
	{
		RestoreActionInput();
		base.Reset();
	}

	public ESkillButtonType? GetTurretButtonType()
	{
		return TurretButtonType;
	}

	public void RestoreActionInput()
	{
		TsCharacterController characterController = Global.CharacterController;
		if (characterController != null)
		{
			foreach (string item in DisabledActionNameSet)
			{
				characterController.SetActionEnable(item, bEnable: true);
			}
		}
		DisabledActionNameSet.Clear();
	}

	private void DisableActionInput()
	{
		string text = SkillButtonData?.GetActionName();
		if (!string.IsNullOrEmpty(text))
		{
			Global.CharacterController?.SetActionEnable(text, bEnable: false);
			DisabledActionNameSet.Add(text);
		}
	}
}
