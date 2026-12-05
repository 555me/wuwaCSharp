using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Ui;

public class UiViewStorage : Singleton
{
	private readonly Dictionary<EUiViewName, UiTsInfo> UiTsInfoMap = new Dictionary<EUiViewName, UiTsInfo>();

	private static UiViewStorage? _instance;

	public static UiViewStorage Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new UiViewStorage();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public UiTsInfo? GetUiTsInfo(EUiViewName viewName)
	{
		if (UiTsInfoMap.TryGetValue(viewName, out UiTsInfo value))
		{
			return value;
		}
		return null;
	}

	public void RegisterUiTsInfo(TUiTsInfo[] uiViewTsInfoList)
	{
		foreach (TUiTsInfo tUiTsInfo in uiViewTsInfoList)
		{
			EUiViewName viewName = tUiTsInfo.ViewName;
			try
			{
				UiTsInfo value = new UiTsInfo
				{
					Ctor = tUiTsInfo.CreateUiView,
					ResourceId = tUiTsInfo.ResourceId,
					SourceType = tUiTsInfo.SourceType
				};
				UiTsInfoMap[viewName] = value;
			}
			catch (Exception ex)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("error", ex.Message);
				buffer[1] = ("ViewName", viewName);
				instance.ErrorWithStack((ELogModule)191, (ELogAuthor)16, "[RegisterUiTsInfo]流程执行异常 1", ex, (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	public void RegisterUiViewInfoDynamicData((EUiViewName ViewName, TViewInfoDynamicData DynamicDataCtor)[] uiViewAbilitiesList)
	{
		for (int i = 0; i < uiViewAbilitiesList.Length; i++)
		{
			(EUiViewName, TViewInfoDynamicData) tuple = uiViewAbilitiesList[i];
			var (eUiViewName, _) = tuple;
			if (!UiTsInfoMap.TryGetValue(eUiViewName, out UiTsInfo value))
			{
				Log.Instance.Error((ELogModule)17, (ELogAuthor)16, "[RegisterUiViewAbilities]界面信息不存在", new ReadOnlySpan<(string, object)>(("ViewName", (object)eUiViewName)));
			}
			else
			{
				value.DynamicDataCtor = tuple.Item2;
			}
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		UiViewStorage? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static UiViewStorage()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
