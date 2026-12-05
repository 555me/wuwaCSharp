using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.Input.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.BattleUi;

[Model(0)]
public class BattleInputModel : ModelBase
{
	private readonly List<int> EnableStateList = new List<int>(18);

	private readonly List<int> VisibleStateList = new List<int>(18);

	private static BattleInputModel? _Instance;

	public static BattleInputModel Instance => _Instance;

	protected override bool OnInit()
	{
		EnableStateList.Clear();
		VisibleStateList.Clear();
		for (int i = 0; i < 18; i++)
		{
			EnableStateList.Add(0);
			VisibleStateList.Add(0);
		}
		return true;
	}

	public bool GetInputEnable(CSharpScript.Game.Input.EInputAction inputAction)
	{
		return EnableStateList[(byte)inputAction] == 0;
	}

	public bool GetInputVisible(CSharpScript.Game.Input.EInputAction inputAction)
	{
		return VisibleStateList[(byte)inputAction] == 0;
	}

	public void SetInputEnable(CSharpScript.Game.Input.EInputAction inputAction, bool enable, EBattleInputReason reason)
	{
		int num = EnableStateList[(byte)inputAction];
		if (!enable && num == 0 && InputController.Instance.IsKeyDown(inputAction))
		{
			InputController.Instance.InputAction(inputAction, EInputState.Release);
		}
		int num2 = VisibleStateUtil.SetVisible(num, enable, (int)reason);
		EnableStateList[(byte)inputAction] = num2;
		if (num != num2)
		{
			DispatchEnableChangeEvent(inputAction, num2 == 0);
		}
	}

	public void SetInputVisible(CSharpScript.Game.Input.EInputAction inputAction, bool visible, EBattleInputReason reason)
	{
		int num = VisibleStateList[(byte)inputAction];
		int num2 = VisibleStateUtil.SetVisible(num, visible, (int)reason);
		VisibleStateList[(byte)inputAction] = num2;
		if (num != num2)
		{
			DispatchVisibleChangeEvent(inputAction, num2 == 0);
		}
	}

	public void SetAllInputEnable(bool enable, EBattleInputReason reason)
	{
		for (int i = 0; i < 18; i++)
		{
			SetInputEnable((CSharpScript.Game.Input.EInputAction)(byte)i, enable, reason);
		}
	}

	public void SetAllInputVisible(bool visible, EBattleInputReason reason)
	{
		for (int i = 0; i < 18; i++)
		{
			SetInputVisible((CSharpScript.Game.Input.EInputAction)(byte)i, visible, reason);
		}
	}

	public void SetAllInputEnableWithIgnoreSet(bool enable, HashSet<int> ignoreSet, EBattleInputReason reason)
	{
		for (int i = 0; i < 18; i++)
		{
			SetInputEnable((CSharpScript.Game.Input.EInputAction)(byte)i, ignoreSet.Contains(i) != enable, reason);
		}
	}

	private static void DispatchEnableChangeEvent(CSharpScript.Game.Input.EInputAction inputAction, bool enable)
	{
		EventSystem.Instance.Emit(EEventName.BattleInputEnableChanged, inputAction, enable);
	}

	private static void DispatchVisibleChangeEvent(CSharpScript.Game.Input.EInputAction inputAction, bool visible)
	{
		EventSystem.Instance.Emit(EEventName.BattleInputVisibleChanged, inputAction, visible);
	}

	public static BattleInputModel GetOrCreateInstance()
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
		_Instance = new BattleInputModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BattleInputModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
