using System;
using UnrealEngine;

namespace CSharpScript.Game.Ui.Base;

public static class UiComponentActionBinder
{
	private static bool TryGetCompatibleDelegate(int name, Delegate fn, out Action? callBack)
	{
		callBack = fn as Action;
		if (callBack != null)
		{
			return true;
		}
		ReportTypeMismatch(name, fn, typeof(Action));
		return false;
	}

	private static bool TryGetCompatibleDelegate<T>(int name, Delegate fn, out Action<T>? callBack)
	{
		callBack = fn as Action<T>;
		if (callBack != null)
		{
			return true;
		}
		ReportTypeMismatch(name, fn, typeof(Action<T>));
		return false;
	}

	private static void ReportTypeMismatch(int componentName, Delegate actualDelegate, Type expectedDelegateType)
	{
		string text = $"UI组件(#{componentName})委托类型不匹配 实际类型: ({actualDelegate.GetType()}) 期望类型: ({expectedDelegateType})";
		Log.Instance.Error((ELogModule)17, (ELogAuthor)64, text, default(ReadOnlySpan<(string, object)>));
	}

	public static bool BindClickEvent(int name, UUIButtonComponent component, Delegate fn)
	{
		if (!TryGetCompatibleDelegate(name, fn, out Action callBack))
		{
			return false;
		}
		component.OnClickCallBack.Bind(callBack);
		return true;
	}

	public static bool BindClickEvent(int name, UUIToggleComponent component, Delegate fn)
	{
		if (!TryGetCompatibleDelegate(name, fn, out Action<bool> callBack))
		{
			return false;
		}
		component.OnToggleEvent.Bind(callBack);
		return true;
	}

	public static bool BindClickEvent(int name, UUIExtendToggle component, Delegate fn)
	{
		if (!TryGetCompatibleDelegate(name, fn, out Action<EToggleState> callBack))
		{
			return false;
		}
		component.OnStateChange.Add(callBack);
		return true;
	}

	public static bool BindClickEvent(int name, UUISliderComponent component, Delegate fn)
	{
		if (!TryGetCompatibleDelegate(name, fn, out Action<float> callBack))
		{
			return false;
		}
		component.OnValueChangeCb.Bind(callBack);
		return true;
	}

	public static bool BindClickEvent(int name, UUITextInputComponent component, Delegate fn)
	{
		if (!TryGetCompatibleDelegate(name, fn, out Action<bool> callBack))
		{
			return false;
		}
		component.OnInputActivateDelegate.Bind(callBack);
		return true;
	}
}
