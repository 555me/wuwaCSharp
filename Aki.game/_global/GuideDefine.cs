using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;

public class GuideDefine : IStaticVariableResetter
{
	public interface ICustomTabViewForGuide
	{
		string GetViewName();
	}

	public class CustomTabViewForGuide : ICustomTabViewForGuide
	{
		public string GetViewName()
		{
			throw new NotImplementedException();
		}
	}

	public static List<EUiViewName> guideTipsAllowedViews;

	static GuideDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		guideTipsAllowedViews = new List<EUiViewName>
		{
			EUiViewName.BattleView,
			EUiViewName.CommonGameMainView,
			EUiViewName.DiceGameBattleMainView
		};
	}

	public static void ResetStaticDefaultValue()
	{
		guideTipsAllowedViews = null;
	}

	public static bool isCustomTabViewForGuide(object viewObj)
	{
		if (viewObj is ICustomTabViewForGuide customTabViewForGuide)
		{
			return new Func<string>(customTabViewForGuide.GetViewName) != null;
		}
		return false;
	}
}
