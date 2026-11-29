using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;

public class ConfirmBoxDataNew : UiPopViewData, IViewOpenParamMultipleView
{
	public EConfirmBoxConfigId ConfigId = EConfirmBoxConfigId.Default;

	public string? CustomResourceId;

	public EUiBehaviourPopType? CustomPopType;

	public Dictionary<int, int> ItemIdMap = new Dictionary<int, int>();

	public Dictionary<int, Action?> FunctionMap = new Dictionary<int, Action>();

	public Dictionary<int, bool> InteractionMap = new Dictionary<int, bool>();

	public ELayerType CanvasLayer = ELayerType.Pop;

	public Func<int, bool>? CanExecuteCloseFunc;

	protected string Title = "";

	public string? CustomContentText;

	protected Dictionary<int, string> BtnTextMap = new Dictionary<int, string>();

	public bool HasToggle;

	public string ToggleText = "";

	public string ToggleTextKey = "";

	public string? Tip;

	public string[]? TextArgs;

	public TableTextArgNew? TableTxtArgNew;

	public int? ErrorCode;

	public bool SetTipsBgRed;

	public bool CanClickDuringTimer = true;

	public bool IsEscViewTriggerCallBack = true;

	public bool ShowPowerItem;

	public UiViewBase? AttachView;

	private Action? CloseFunction;

	private Action? AfterShowFunction;

	private Action<bool>? ToggleFunction;

	public TOpenViewCallBack? FinishOpenFunction;

	public Action? DestroyFunction;

	public Action? BeforePlayCloseFunction;

	public bool IsMultipleView { get; set; }

	public ConfirmBoxDataNew(EConfirmBoxConfigId configId)
	{
		ConfigId = configId;
	}

	public void SetTitle(string title)
	{
		Title = title;
	}

	public string GetTitle()
	{
		return Title;
	}

	public void SetBtnText(int index, string text)
	{
		BtnTextMap[index] = text;
	}

	public string GetBtnText(int index)
	{
		if (BtnTextMap.ContainsKey(index))
		{
			return BtnTextMap[index];
		}
		return "";
	}

	public void SetTableTextArgNew(string id, params object[] args)
	{
		TableTxtArgNew = new TableTextArgNew(id, args);
	}

	public void SetTextArgs(params string[] args)
	{
		TextArgs = args;
	}

	public void SetCloseFunction(Action closeFunction)
	{
		CloseFunction = closeFunction;
	}

	public Action? GetCloseFunction()
	{
		return CloseFunction;
	}

	public void SetToggleFunction(Action<bool> toggleFunction)
	{
		ToggleFunction = toggleFunction;
	}

	public Action<bool>? GetToggleFunction()
	{
		return ToggleFunction;
	}

	public void SetAfterShowFunction(Action afterShowFunction)
	{
		AfterShowFunction = afterShowFunction;
	}

	public Action? GetAfterShowFunction()
	{
		return AfterShowFunction;
	}

	public string? GetContentText()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(CustomContentText))
		{
			return CustomContentText;
		}
		Nullable confirmBoxConfig = ConfirmBoxConfig.Instance.GetConfirmBoxConfig((int)ConfigId);
		if (!confirmBoxConfig.HasValue)
		{
			return null;
		}
		ConfirmBoxConfig instance = ConfirmBoxConfig.Instance;
		ConfirmBox value = confirmBoxConfig.Value;
		string text = instance.GetContent(value.Content);
		if (TextArgs != null)
		{
			text = StringUtils.Format(text, TextArgs);
		}
		return text;
	}
}
