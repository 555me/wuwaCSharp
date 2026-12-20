using System;
using Aki.Config;

public class GuideTestUtil : IStaticVariableResetter
{
	private enum ETestType
	{
		GuideHook,
		GuideMark,
		ExtraParam,
		MockStep
	}

	private const int TEST_GROUP_ID = 90036;

	private const int TEST_STEP_ID = 1090028005;

	private const string GM_TEST_PARAM = "GuideTestFocus";

	public static GuideTestParam? GuideTestParams;

	static GuideTestUtil()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		GuideTestParams = new GuideTestParam();
	}

	public static void ResetStaticDefaultValue()
	{
		GuideTestParams = null;
	}

	public static void Debug(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
	}

	public static void Error(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		Log.Instance.Error((ELogModule)52, (ELogAuthor)96, message, pairs);
	}

	public static bool CheckIsTestGroup(int groupId)
	{
		return false;
	}

	public static bool CheckIsTestStep(int stepId)
	{
		return false;
	}

	public static string GetGuideFocusTargetViewName(string configViewName, int stepId)
	{
		if (CheckIsTestStep(stepId) && GuideTestParams != null && !string.IsNullOrEmpty(GuideTestParams.ViewName))
		{
			return GuideTestParams.ViewName;
		}
		return configViewName;
	}

	public static bool CheckIsGmTest(GuideFocusNew focusConfig)
	{
		return false;
	}

	public static bool TestGuideFocus(string[] gmArgs)
	{
		return false;
	}
}
