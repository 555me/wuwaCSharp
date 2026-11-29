using System;
using CSharpScript.Game.Module.BattleUi;

internal class MotorcycleCountDownDefine : IStaticVariableResetter
{
	public static EBattleUiChild[] hideBattleUiChildren;

	static MotorcycleCountDownDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		hideBattleUiChildren = new EBattleUiChild[4]
		{
			EBattleUiChild.HomeButton,
			EBattleUiChild.TopButton,
			EBattleUiChild.MiniMap,
			EBattleUiChild.MotorcycleControlTop
		};
	}

	public static void ResetStaticDefaultValue()
	{
		hideBattleUiChildren = null;
	}
}
