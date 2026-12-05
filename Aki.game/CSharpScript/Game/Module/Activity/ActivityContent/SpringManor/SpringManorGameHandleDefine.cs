using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorGameHandleDefine : IStaticVariableResetter
{
	public static Dictionary<ESpringFunctionType, SpringManorGameHandleBase>? springManorGameHandleDefine;

	static SpringManorGameHandleDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		springManorGameHandleDefine = new Dictionary<ESpringFunctionType, SpringManorGameHandleBase>
		{
			{
				ESpringFunctionType.Card,
				new SpringManorGuessJokerHandle()
			},
			{
				ESpringFunctionType.Drink,
				new SpringManorDrinkHandle()
			},
			{
				ESpringFunctionType.Publicity,
				new SpringManorBrochureHandle()
			},
			{
				ESpringFunctionType.Draw,
				new SpringManorDrawHandle()
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		springManorGameHandleDefine = null;
	}
}
