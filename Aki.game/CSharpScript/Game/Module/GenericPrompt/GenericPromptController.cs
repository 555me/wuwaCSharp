using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.GenericPrompt;

[Controller(0)]
public class GenericPromptController : UiControllerBase
{
	private static GenericPromptController? _Instance;

	public static GenericPromptController Instance => _Instance;

	public void ShowPromptByCode(string promptId, params object[] param)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		Nullable promptInfoByRawId = GenericPromptConfig.Instance.GetPromptInfoByRawId(promptId);
		if (!promptInfoByRawId.HasValue)
		{
			Log.Instance.Error((ELogModule)102, (ELogAuthor)10, "配置不存在，请检查\"t.通用提示.xlsx\"", new ReadOnlySpan<(string, object)>(("Id", (object)promptId)));
			return;
		}
		TableTextArgNew promptMainTextObjByRawId = GenericPromptConfig.Instance.GetPromptMainTextObjByRawId(promptId);
		GenericPrompt value = promptInfoByRawId.Value;
		ShowPromptByItsType<object>((EPromptSubViewType)value.TypeId, promptMainTextObjByRawId, null, param);
	}

	public void ShowPromptByCodeWithCallback(string promptId, Action callback, params object[] param)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		Nullable promptInfoByRawId = GenericPromptConfig.Instance.GetPromptInfoByRawId(promptId);
		if (!promptInfoByRawId.HasValue)
		{
			Log.Instance.Error((ELogModule)102, (ELogAuthor)10, "配置不存在，请检查\"t.通用提示.xlsx\"", new ReadOnlySpan<(string, object)>(("Id", (object)promptId)));
			return;
		}
		TableTextArgNew promptMainTextObjByRawId = GenericPromptConfig.Instance.GetPromptMainTextObjByRawId(promptId);
		GenericPrompt value = promptInfoByRawId.Value;
		ShowPromptByItsType<object>((EPromptSubViewType)value.TypeId, promptMainTextObjByRawId, null, param, null, int.Parse(promptId), callback);
	}

	public void ShowPromptByItsType(EPromptSubViewType typeId, TableTextArgNew? mainTextObj = null, TableTextArgNew? extraTextObj = null, object[]? mainTextParams = null, object[]? extraTextParams = null, int? promptId = null, Action? callback = null)
	{
		ShowPromptByItsType<object>(typeId, mainTextObj, extraTextObj, mainTextParams, extraTextParams, promptId, callback);
	}

	public void ShowPromptByItsType<T>(EPromptSubViewType typeId, TableTextArgNew? mainTextObj = null, TableTextArgNew? extraTextObj = null, IReadOnlyList<object>? mainTextParams = null, IReadOnlyList<object>? extraTextParams = null, int? promptId = null, Action? callback = null, T? extraParam = default(T?), int? duration = null, bool inPlot = false, string? promptKey = null)
	{
		PromptParamHub<T> promptParamHub = new PromptParamHub<T>
		{
			TypeId = (int)typeId,
			PromptId = promptId,
			MainTextObj = mainTextObj,
			ExtraTextObj = extraTextObj,
			MainTextParams = mainTextParams,
			ExtraTextParams = extraTextParams,
			CloseCallback = callback,
			Duration = duration,
			ExtraParam = extraParam,
			PromptKey = promptKey
		};
		EUiViewName value;
		if (typeId == EPromptSubViewType.FloatLinePrompt)
		{
			GenericPromptModel.Instance.ApplyPromptParamHub(promptParamHub);
		}
		else if (!GenericPromptDefine.genericPromptView.TryGetValue((int)typeId, out value))
		{
			Log.Instance.Error((ELogModule)102, (ELogAuthor)75, "genericPromptView 缺少映射", new ReadOnlySpan<(string, object)>(("TypeId", (object)(int)typeId)));
		}
		else if (inPlot)
		{
			UiManager.Instance.OpenViewByPlot(value, promptParamHub);
		}
		else
		{
			UiManager.Instance.OpenView(value, promptParamHub);
		}
	}

	public EUiViewName? GetViewNameByPromptId(string promptId)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		Nullable promptInfoByRawId = GenericPromptConfig.Instance.GetPromptInfoByRawId(promptId);
		if (!promptInfoByRawId.HasValue)
		{
			Log.Instance.Error((ELogModule)102, (ELogAuthor)10, "配置不存在，请检查\"t.通用提示.xlsx\"", new ReadOnlySpan<(string, object)>(("Id", (object)promptId)));
			return null;
		}
		IReadOnlyDictionary<int, EUiViewName> genericPromptView = GenericPromptDefine.genericPromptView;
		GenericPrompt value = promptInfoByRawId.Value;
		if (!genericPromptView.TryGetValue(value.TypeId, out var value2))
		{
			Log instance = Log.Instance;
			value = promptInfoByRawId.Value;
			(string, object) reference = ("TypeId", value.TypeId);
			instance.Error((ELogModule)102, (ELogAuthor)75, "genericPromptView 缺少映射", new ReadOnlySpan<(string, object)>(in reference));
			return null;
		}
		return value2;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.UiManagerInit, (Action)CreateGenericPromptView);
		EventSystem.Instance.Add(EEventName.AfterLoadMap, (Action)CreateGenericPromptView);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.UiManagerInit, (Action)CreateGenericPromptView);
		EventSystem.Instance.Remove(EEventName.AfterLoadMap, (Action)CreateGenericPromptView);
	}

	private void CreateGenericPromptView()
	{
		if (!UiManager.Instance.IsViewOpen(EUiViewName.GenericPromptView))
		{
			UiManager.Instance.OpenView(EUiViewName.GenericPromptView);
		}
	}

	public static void CancelPromptByPromptKey(string promptKey)
	{
		GenericPromptModel.Instance.RemovePromptParamHubByKey(promptKey);
	}

	public static GenericPromptController GetOrCreateInstance()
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
		_Instance = new GenericPromptController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GenericPromptController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
