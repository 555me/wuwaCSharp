using System;
using Aki.Config;
using CSharpScript.Game.Ui;
using FilterDefine;

[Controller(0)]
public class FilterSortController : UiControllerBase
{
	private static FilterSortController? _Instance;

	public static FilterSortController Instance => _Instance;

	public void OpenFilterView(FilterViewData viewData)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		FilterResultData filterResultData = FilterModel.Instance.GetFilterResultData(viewData.UniqueId);
		Nullable filterConfig = FilterConfig.Instance.GetFilterConfig(filterResultData.ConfigId);
		if (!filterConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)149, (ELogAuthor)88, "找不到筛选配置", new ReadOnlySpan<(string, object)>(("ConfigId:", (object)filterResultData.ConfigId)));
			return;
		}
		Filter value = filterConfig.Value;
		if (value.DataType != 2)
		{
			value = filterConfig.Value;
			if (value.DataType != 4)
			{
				value = filterConfig.Value;
				if (value.DataType != 22)
				{
					value = filterConfig.Value;
					if (value.DataType != 21)
					{
						value = filterConfig.Value;
						if (value.DataType != 23)
						{
							value = filterConfig.Value;
							if (value.DataType == 24)
							{
								UiManager.Instance.OpenView(EUiViewName.DiceGameLoadoutSelectView, viewData);
							}
							else
							{
								UiManager.Instance.OpenView(EUiViewName.FilterView, viewData);
							}
							return;
						}
					}
				}
				UiManager.Instance.OpenView(EUiViewName.PinballFilterView, viewData);
				return;
			}
		}
		UiManager.Instance.OpenView(EUiViewName.VisionFilterView, viewData);
	}

	public void OpenPhantomFilterView(PhantomFilterViewData<IPhantomFilterData> viewData)
	{
		UiManager.Instance.OpenView(EUiViewName.PhantomFilterPopupView, viewData);
	}

	public void OpenSortView(SortViewData viewData)
	{
		UiManager.Instance.OpenView(EUiViewName.SortView, viewData);
	}

	public static FilterSortController GetOrCreateInstance()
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
		_Instance = new FilterSortController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FilterSortController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
