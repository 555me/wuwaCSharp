using System;
using CSharpScript.Game.Ui;

[Model(0)]
public class LevelUpModel : ModelBase
{
	public bool CanBreakTipsShowFlag = true;

	private ILevelUpViewViedData? CacheData;

	private static LevelUpModel? _Instance;

	public static LevelUpModel Instance => _Instance;

	public void SetExpChange(int currentLevel, int currentExp, int lastExp, int maxExp, int differenceExp)
	{
		ILevelUpViewViedData data = new LevelUpViewViedData
		{
			AddExp = true,
			PreLevel = currentLevel,
			PreExp = lastExp,
			CurLevel = currentLevel,
			CurExp = currentExp
		};
		TryOpenLevelUpView(data);
	}

	public void SetLevelUp(int lastLevel, int currentLevel, int currentExp, int lastExp, int addExp, int currentMaxExp, int lastMaxExp, int differenceExp)
	{
		ILevelUpViewViedData data = new LevelUpViewViedData
		{
			AddExp = (differenceExp > 0),
			PreLevel = lastLevel,
			PreExp = lastExp,
			CurLevel = currentLevel,
			CurExp = currentExp
		};
		TryOpenLevelUpView(data);
	}

	public void SetShowLevelOnly(int currentLevel)
	{
		int valueOrDefault = FunctionModel.Instance.GetPlayerExp().GetValueOrDefault();
		ILevelUpViewViedData data = new LevelUpViewViedData
		{
			AddExp = false,
			PreLevel = currentLevel,
			PreExp = valueOrDefault,
			CurLevel = currentLevel,
			CurExp = valueOrDefault
		};
		TryOpenLevelUpView(data);
	}

	private void RefreshCacheData(ILevelUpViewViedData data)
	{
		if (CacheData != null)
		{
			if (data.AddExp)
			{
				CacheData.AddExp = data.AddExp;
			}
			if (data.PreLevel < CacheData.PreLevel)
			{
				CacheData.PreLevel = data.PreLevel;
				CacheData.PreExp = data.PreExp;
			}
			else if (data.PreLevel == CacheData.PreLevel && data.PreExp <= CacheData.PreExp)
			{
				CacheData.PreExp = data.PreExp;
			}
			if (data.CurLevel > CacheData.CurLevel)
			{
				CacheData.CurLevel = data.CurLevel;
				CacheData.CurExp = data.CurExp;
			}
			else if (data.CurLevel == CacheData.CurLevel && data.CurExp >= CacheData.CurExp)
			{
				CacheData.CurExp = data.CurExp;
			}
		}
	}

	private void TryOpenLevelUpView(ILevelUpViewViedData data)
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.LevelUpView) && CacheData != null)
		{
			RefreshCacheData(data);
			return;
		}
		CacheData = data;
		if (UiManager.Instance.GetViewByName(EUiViewName.LevelUpView) == null)
		{
			UiManager.Instance.OpenView(EUiViewName.LevelUpView, CacheData);
		}
	}

	public ILevelUpViewViedData GetCacheData()
	{
		return CacheData;
	}

	public void ClearCacheData()
	{
		CacheData = null;
	}

	public static LevelUpModel GetOrCreateInstance()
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
		_Instance = new LevelUpModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LevelUpModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
