using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleEntranceRoleButton : BattleEntranceButton
{
	private enum EComponent
	{
		SpriteIcon = 2
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((2, typeof(UUISprite)));
	}

	public override void Initialize(object? parameter = null)
	{
		base.Initialize(parameter);
		RefreshSpriteIconByFunctionType();
	}

	private void RefreshSpriteIconByFunctionType()
	{
		if (FunctionType == EFunctionType.Role)
		{
			string fightIconResonancePath = FunctionConfig.Instance.GetFightIconResonancePath();
			SetSpriteByPath(fightIconResonancePath, GetSprite(2), setSize: true);
		}
	}
}
