using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;

public class HelpStylizeDefine : IStaticVariableResetter
{
	public static Dictionary<EHelpStylizeType, EUiViewName> helpPopUpViewStylizeMap;

	public static Dictionary<EHelpStylizeType, EUiBehaviourPopType?> helpStylizeType2PopFrameType;

	static HelpStylizeDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		helpPopUpViewStylizeMap = new Dictionary<EHelpStylizeType, EUiViewName>
		{
			{
				EHelpStylizeType.None,
				EUiViewName.HelpView
			},
			{
				EHelpStylizeType.FloroRanch,
				EUiViewName.FloroRanchHelpView
			},
			{
				EHelpStylizeType.Pinball,
				EUiViewName.PinballMainHelpView
			}
		};
		helpStylizeType2PopFrameType = new Dictionary<EHelpStylizeType, EUiBehaviourPopType?>
		{
			{
				EHelpStylizeType.None,
				null
			},
			{
				EHelpStylizeType.FloroRanch,
				null
			},
			{
				EHelpStylizeType.Pinball,
				EUiBehaviourPopType.PinballMiddle
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		helpPopUpViewStylizeMap = null;
		helpStylizeType2PopFrameType = null;
	}
}
