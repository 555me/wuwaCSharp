using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

[Controller(0)]
public class HelpController : UiControllerBase
{
	public int? HelpGroupId;

	private static HelpController? _Instance;

	public static HelpController Instance => _Instance;

	protected override bool OnInit()
	{
		FLGUIDelegateForHelpClick val = DelegateUtils.ToManualReleaseDelegate<FLGUIDelegateForHelpClick>((Delegate)new Action<int>(OnHelpClick));
		UUIExtendButtonComponent.SetDelegateForHelpClick(ref val);
		return true;
	}

	private void OnHelpClick(int helpGroupId)
	{
		OpenHelpById(helpGroupId);
	}

	public void OpenHelpById(int helpGroupId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<HelpText> helpContentInfoByGroupId = HelpConfig.Instance.GetHelpContentInfoByGroupId(helpGroupId);
		if (helpContentInfoByGroupId != null && helpContentInfoByGroupId.Count != 0)
		{
			HelpGroupId = helpGroupId;
			HelpText val = helpContentInfoByGroupId[0];
			EHelpStylizeType style = (EHelpStylizeType)val.Style;
			val = helpContentInfoByGroupId[0];
			switch (val.Type)
			{
			case 0:
				UiManager.Instance.OpenView(HelpStylizeDefine.helpPopUpViewStylizeMap[style], HelpGroupId, OpenViewCallback);
				break;
			case 1:
				UiManager.Instance.OpenView(EUiViewName.HelpGuideView, HelpGroupId, OpenViewCallback);
				break;
			}
		}
	}

	private static void OpenViewCallback(bool success, int viewId)
	{
		if (success)
		{
			Instance.HelpGroupId = null;
		}
	}

	protected override bool OnClear()
	{
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<int>(OnHelpClick));
		return true;
	}

	public static HelpController GetOrCreateInstance()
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
		_Instance = new HelpController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static HelpController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
