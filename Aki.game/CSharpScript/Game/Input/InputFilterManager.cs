using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Input;

public class InputFilterManager : IStaticVariableResetter
{
	[StaticVariableRuleIgnore]
	public static readonly HashSet<EInputAction> CharacterActions;

	public static Dictionary<EInputAction, EUiViewName> CharacterSystemActions;

	public static Dictionary<EUiViewName, HashSet<EInputAction>> CharacterSystemViewActions;

	[StaticVariableRuleIgnore]
	public static readonly HashSet<EInputAxis> CharacterAxes;

	static InputFilterManager()
	{
		CharacterActions = new HashSet<EInputAction>
		{
			EInputAction.跳跃,
			EInputAction.攀爬,
			EInputAction.走跑切换,
			EInputAction.攻击,
			EInputAction.闪避,
			EInputAction.技能1,
			EInputAction.幻象1,
			EInputAction.大招,
			EInputAction.幻象2,
			EInputAction.切换角色1,
			EInputAction.切换角色2,
			EInputAction.切换角色3,
			EInputAction.锁定目标,
			EInputAction.瞄准,
			EInputAction.通用交互,
			EInputAction.下降,
			EInputAction.移动输入按键事件
		};
		CharacterAxes = new HashSet<EInputAxis>
		{
			EInputAxis.MoveForward,
			EInputAxis.MoveRight,
			EInputAxis.LookUp,
			EInputAxis.Turn,
			EInputAxis.Zoom
		};
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void UpdateCharacterSystemActions(EInputAction inputAction, EUiViewName uiViewName)
	{
		CharacterSystemActions[inputAction] = uiViewName;
	}

	public static void CreateStaticDefaultValue()
	{
		CharacterSystemActions = new Dictionary<EInputAction, EUiViewName>();
		CharacterSystemViewActions = new Dictionary<EUiViewName, HashSet<EInputAction>> { [EUiViewName.PlotSubtitleView] = new HashSet<EInputAction>() };
	}

	public static void ResetStaticDefaultValue()
	{
		CharacterSystemActions = null;
		CharacterSystemViewActions = null;
	}
}
