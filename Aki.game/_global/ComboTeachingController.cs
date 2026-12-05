using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

[Controller(0)]
public class ComboTeachingController : UiControllerBase
{
	private static ComboTeachingController? _Instance;

	public static ComboTeachingController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int>(EEventName.ComboTeachingViewOpen, OnOpenComboTeachingView);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.ComboTeachingViewOpen, (Delegate)new Action<int>(OnOpenComboTeachingView));
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
	}

	private void OnOpenComboTeachingView(int comboId)
	{
		ComboTeachingModel.Instance.RecoveryComboId = comboId;
		UiManager.Instance.OpenView(EUiViewName.ComboTeachingView, comboId);
	}

	private void OnWorldDone()
	{
		ComboTeachingModel.Instance.InitStart = true;
	}

	protected override void OnAddOpenViewCheckFunction()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.ComboTeachingView, CheckOpenComboTeachingView, "ComboTeachingController.CheckOpenComboTeachingView");
	}

	private bool CheckOpenComboTeachingView(EUiViewName viewName, object param)
	{
		return GameModeController.Instance.IsInInstance();
	}

	protected override void OnRemoveOpenViewCheckFunction()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.ComboTeachingView, CheckOpenComboTeachingView);
	}

	public BaseCheckCondition GetSuccessChecker(int type, string conditionString)
	{
		switch (type)
		{
		case 0:
			return new CheckSkillIdSuccessCondition(conditionString, isSuccessNode: true);
		case 5:
			return new CheckTagAddCondition(conditionString, isSuccessNode: true);
		case 4:
			return new CheckBuffAddCondition(conditionString, isSuccessNode: true);
		case 2:
			return new CheckSkillEnterNextAttrCondition(conditionString, isSuccessNode: true);
		case 6:
			return new CheckIsJumpCondition(conditionString, isSuccessNode: true);
		case 1:
			return new CheckSkillHitSuccessCondition(conditionString, isSuccessNode: true);
		case 3:
			return new CheckEnergyCondition(conditionString, isSuccessNode: true);
		case 7:
			return new CheckBuffNotHaveCondition(conditionString, isSuccessNode: true);
		case 8:
			return new CheckTagNotHaveCondition(conditionString, isSuccessNode: true);
		case 9:
			return new CheckBulletHitCondition(conditionString, isSuccessNode: true);
		case 10:
			return new CheckKeyInputCondition(conditionString, isSuccessNode: true);
		case 11:
			return new CheckKeyHoldingCondition(conditionString, isSuccessNode: true);
		default:
			Log.Instance.Error((ELogModule)198, (ELogAuthor)35, "角色出招教学，成功条件检查未实现", new ReadOnlySpan<(string, object)>(("type", (object)type)));
			return new BaseCheckCondition(conditionString, isSuccessNode: true);
		}
	}

	public BaseCheckCondition GetFailChecker(int type, string conditionString)
	{
		switch (type)
		{
		case 0:
			return new CheckSkillIdFailCondition(conditionString, isSuccessNode: false, EComboTeachingFailCondition.SkillIdChecker);
		case 9:
			return new CheckSkillIdFailCondition(conditionString, isSuccessNode: false, EComboTeachingFailCondition.HoldSkillIdChecker);
		case 2:
			return new CheckNotInSkillCondition(conditionString, isSuccessNode: false);
		case 1:
			return new CheckSkillExitNextAttrCondition(conditionString, isSuccessNode: false);
		case 4:
			return new CheckBuffNotHaveCondition(conditionString, isSuccessNode: false);
		case 5:
			return new CheckTagNotHaveCondition(conditionString, isSuccessNode: false);
		case 6:
			return new CheckIsInJumpCondition(conditionString, isSuccessNode: false);
		case 3:
			return new CheckEnergyCondition(conditionString, isSuccessNode: false);
		case 7:
			return new CheckKeyInputCondition(conditionString, isSuccessNode: false);
		case 8:
			return new CheckKeyHoldingCondition(conditionString, isSuccessNode: false);
		default:
			Log.Instance.Error((ELogModule)198, (ELogAuthor)35, "角色出招教学，失败条件检查未实现", new ReadOnlySpan<(string, object)>(("type", (object)type)));
			return new BaseCheckCondition(conditionString, isSuccessNode: false);
		}
	}

	public static ComboTeachingController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ComboTeachingController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ComboTeachingController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
