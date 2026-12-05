using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.UiComponent.UiHomeButton;

[Model(0)]
public class HomeBtnModel : ModelBase
{
	private bool EnableHomeBtnFunctionInternal = true;

	private readonly Dictionary<EUiViewName, bool> GmViewNameToHomeBtnShow = new Dictionary<EUiViewName, bool>();

	private readonly HashSet<string> ViewNameNoFindComponent = new HashSet<string>();

	private static HomeBtnModel? _Instance;

	public bool EnableHomeBtnLogic
	{
		get
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			if (!EnableHomeBtnFunctionInternal)
			{
				return false;
			}
			UiShow valueOrDefault;
			foreach (UiViewBase item in UiModel.Instance.NormalStack)
			{
				Nullable uiShowConfig = UiViewConfig.Instance.GetUiShowConfig(item.ViewInfo.Name);
				int? num;
				if (!uiShowConfig.HasValue)
				{
					num = null;
				}
				else
				{
					valueOrDefault = uiShowConfig.GetValueOrDefault();
					num = valueOrDefault.HomeBtnShowType;
				}
				if (num == 0)
				{
					Log.Instance.Info((ELogModule)287, (ELogAuthor)88, "当前有UI界面不支持显示Home键", new ReadOnlySpan<(string, object)>(("ViewName:", (object)item.ViewInfo.Name)));
					return false;
				}
			}
			foreach (UiViewBase pop in UiModel.Instance.PopList)
			{
				Nullable uiShowConfig2 = UiViewConfig.Instance.GetUiShowConfig(pop.ViewInfo.Name);
				int? num2;
				if (!uiShowConfig2.HasValue)
				{
					num2 = null;
				}
				else
				{
					valueOrDefault = uiShowConfig2.GetValueOrDefault();
					num2 = valueOrDefault.HomeBtnShowType;
				}
				if (num2 == 0)
				{
					Log.Instance.Info((ELogModule)287, (ELogAuthor)88, "当前有UI界面不支持返回主界面", new ReadOnlySpan<(string, object)>(("ViewName:", (object)pop.ViewInfo.Name)));
					return false;
				}
			}
			return true;
		}
	}

	public bool EnableHomeBtnFunction
	{
		get
		{
			return EnableHomeBtnFunctionInternal;
		}
		set
		{
			EnableHomeBtnFunctionInternal = value;
		}
	}

	public static HomeBtnModel Instance => _Instance;

	protected override bool OnInit()
	{
		EventSystem.Instance.AddWithTarget<bool>(this, EEventName.BtnStateUpdate, OnHomeBtnStateUpdate);
		return true;
	}

	private void OnHomeBtnStateUpdate(bool enable)
	{
		EnableHomeBtnFunctionInternal = enable;
	}

	public bool GetShowHomeBtn(EUiViewName viewName)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (!EnableHomeBtnFunctionInternal)
		{
			return false;
		}
		if (GmViewNameToHomeBtnShow.TryGetValue(viewName, out var value))
		{
			return value;
		}
		Nullable uiShowConfig = UiViewConfig.Instance.GetUiShowConfig(viewName);
		if (!uiShowConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)287, (ELogAuthor)88, "未找到UI界面配置", new ReadOnlySpan<(string, object)>(("ViewName:", (object)viewName)));
			return false;
		}
		UiShow value2 = uiShowConfig.Value;
		return value2.HomeBtnShowType == 1;
	}

	public void GmSetHomeBtnShow(EUiViewName viewName, bool value)
	{
		GmViewNameToHomeBtnShow[viewName] = value;
	}

	public void AddViewNameToNoFindComponent(string viewName)
	{
		ViewNameNoFindComponent.Add(viewName);
	}

	public bool GetNeedFindComponent(string viewName)
	{
		return !ViewNameNoFindComponent.Contains(viewName);
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.RemoveWithTarget<bool>(this, EEventName.BtnStateUpdate, OnHomeBtnStateUpdate);
		GmViewNameToHomeBtnShow.Clear();
		ViewNameNoFindComponent.Clear();
		return true;
	}

	public static HomeBtnModel GetOrCreateInstance()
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
		_Instance = new HomeBtnModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static HomeBtnModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
