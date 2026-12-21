using System;
using System.Collections.Generic;
using CSharpScript.Game.Input;

namespace CSharpScript.Game.Module.SkillButtonUi;

public class SkillButtonUiGamepadDataBase
{
	public ESkillButtonGamepadDataType GamepadDataType;

	public List<string> ButtonKeyList = new List<string>();

	public string NoneIcon = "";

	public List<int?> CurButtonTypeList = new List<int?>();

	public List<int?> LastButtonTypeList = new List<int?>();

	public string CombineButtonKey = "";

	public int[] MainSkillButtonTypeList = Array.Empty<int>();

	public int[] MainSkillCombineButtonTypeList = Array.Empty<int>();

	public int[] DpadSkillButtonTypeList = Array.Empty<int>();

	public int[] DpadSkillCombineButtonTypeList = Array.Empty<int>();

	public int[] SubSkillButtonTypeList = Array.Empty<int>();

	public int[] SubSkillCombineButtonTypeList = Array.Empty<int>();

	public int[] SubAimSkillButtonTypeList = Array.Empty<int>();

	public bool ControlCameraByMoveAxis;

	public float ControlCameraByMoveAxisScale = 1f;

	public bool ControlCameraByMoveAxisXUseRevert;

	public bool ControlCameraByMoveAxisYUseRevert;

	public string? RouletteKey;

	public string? RouletteMainKey;

	public string? RouletteSecondKey;

	public GamepadSwitchInteractData SwitchInteractData = new GamepadSwitchInteractData();

	public virtual void Init()
	{
	}

	public virtual void Clear()
	{
	}

	public virtual IReadOnlyList<string> GetAllActionNameList()
	{
		return Array.Empty<string>();
	}

	public virtual IReadOnlyList<string> GetAllAxisNameList()
	{
		return Array.Empty<string>();
	}

	public virtual void RefreshBaseConfigByUserSetting()
	{
	}

	public virtual void RefreshSwitchInteractOpen(bool isInit = false)
	{
		SwitchInteractData.RefreshSwitchInteractOpen(isInit);
	}

	public virtual bool RefreshButtonData()
	{
		return false;
	}

	public virtual int GetButtonTypeByActionName(string actionName)
	{
		return 0;
	}

	public virtual int GetButtonTypeByAxisName(string axisName, float value)
	{
		return 0;
	}

	public virtual bool IsAim()
	{
		return false;
	}

	public virtual void SetIsPressCombineButton(bool value)
	{
	}

	public virtual bool GetIsPressCombineButton()
	{
		return false;
	}

	public virtual void RefreshSkillButtonData(ESkillButtonRefreshReason refreshReason)
	{
	}

	public virtual bool RefreshAimState()
	{
		return false;
	}

	public virtual void RefreshInteractBehaviorData()
	{
	}

	public virtual void OnActionKeyChanged(string actionName)
	{
	}

	public virtual void AddChangeKeyReason(EGamepadChangeKeyReason reason)
	{
	}

	public virtual void RemoveChangeKeyReason(EGamepadChangeKeyReason reason)
	{
	}

	public virtual void ForceRefreshBaseConfigOnRemoveReason()
	{
	}

	public virtual void AddAllowChangeKeyReason(string reason)
	{
	}

	public virtual void RemoveAllowChangeKeyReason(string reason)
	{
	}

	public virtual void CacheInputAxis(in EInputAxis axis, float value)
	{
	}

	public virtual float GetInputAxis(in EInputAxis axis)
	{
		return 0f;
	}

	public virtual void ClearInputAxis()
	{
	}
}
