using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.InputSetting;

[Controller(0)]
public class TouchUiEditController : ControllerBase
{
	private readonly Dictionary<string, ITouchUiEditDataFacade> DataFacadeMap = new Dictionary<string, ITouchUiEditDataFacade>();

	private static TouchUiEditController? _Instance;

	public static TouchUiEditController Instance => _Instance;

	protected override bool OnInit()
	{
		AddDataFacade(typeof(CommonTouchUiEditDataFacade));
		foreach (ITouchUiEditDataFacade value in DataFacadeMap.Values)
		{
			value.Init();
		}
		return true;
	}

	protected override bool OnClear()
	{
		foreach (ITouchUiEditDataFacade value in DataFacadeMap.Values)
		{
			value.Clear();
		}
		DataFacadeMap.Clear();
		return true;
	}

	private void AddDataFacade(Type type)
	{
		if (Activator.CreateInstance(type) is ITouchUiEditDataFacade value)
		{
			DataFacadeMap[type.Name] = value;
		}
	}

	public T? GetDataFacade<T>() where T : ITouchUiEditDataFacade
	{
		if (DataFacadeMap.TryGetValue(typeof(T).Name, out ITouchUiEditDataFacade value))
		{
			return (T)value;
		}
		return default;
	}

	public void OpenCommonTouchUiEditView(int group)
	{
		CommonTouchUiEditContainer container = new CommonTouchUiEditContainer();
		CommonTouchUiEditDataFacade dataFacade = GetDataFacade<CommonTouchUiEditDataFacade>();
		if (dataFacade != null)
		{
			dataFacade.SetGroup(group);
			TouchUiEditProxy param = new TouchUiEditProxy(container, dataFacade, (UUIItem item, ITouchUiEditData? data) => new CommonTouchUiEditItem(item, data));
			UiManager.Instance.OpenView(EUiViewName.CommonTouchUiEditView, param);
		}
	}

	public TouchUiEditProxy? CreateProxyForFunction(EFunction functionId)
	{
		if (functionId == EFunction.MotorMobileButtonCustom)
		{
			int num = 2;
			int? currentValue = GameSettingsManager.Instance.GetCurrentValue(EFunction.MotorMobileButtonLayout);
			if (currentValue.HasValue && currentValue == 0)
			{
				num = 3;
			}
			return CreateCommonProxy(num);
		}
		return null;
	}

	private TouchUiEditProxy? CreateCommonProxy(int group)
	{
		CommonTouchUiEditContainer container = new CommonTouchUiEditContainer();
		CommonTouchUiEditDataFacade dataFacade = GetDataFacade<CommonTouchUiEditDataFacade>();
		if (dataFacade == null)
		{
			return null;
		}
		dataFacade.SetGroup(group);
		return new TouchUiEditProxy(container, dataFacade, (UUIItem item, ITouchUiEditData? data) => new CommonTouchUiEditItem(item, data));
	}

	public static TouchUiEditController GetOrCreateInstance()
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
		_Instance = new TouchUiEditController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TouchUiEditController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
