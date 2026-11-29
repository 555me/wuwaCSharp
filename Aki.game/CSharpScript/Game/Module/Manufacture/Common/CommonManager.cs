using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Cook;
using CSharpScript.Game.Module.Manufacture.Compose;
using CSharpScript.Game.Module.Manufacture.Forging;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Manufacture.Common;

public class CommonManager : Singleton
{
	private ESystemType CurrentSystem;

	private static CommonManager? _instance;

	public static CommonManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new CommonManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void SetCurrentSystem(ESystemType currentSystem)
	{
		CurrentSystem = currentSystem;
	}

	public ESystemType GetCurrentSystem()
	{
		return CurrentSystem;
	}

	public bool CheckIsBuff(int roleId, int itemId)
	{
		return CurrentSystem switch
		{
			ESystemType.ComposeSystem => ComposeController.Instance.CheckIsBuff(roleId, itemId), 
			ESystemType.ForgingSystem => ForgingController.Instance.CheckIsBuff(roleId, itemId), 
			_ => false, 
		};
	}

	public string GetInfoText(int roleId)
	{
		return CurrentSystem switch
		{
			ESystemType.ComposeSystem => ComposeController.Instance.GetComposeInfoText(roleId), 
			ESystemType.ForgingSystem => ForgingController.Instance.GetForgingInfoText(roleId), 
			_ => string.Empty, 
		};
	}

	public string GetDefaultRoleText()
	{
		return CurrentSystem switch
		{
			ESystemType.ComposeSystem => "DefaultComposeHelperText", 
			ESystemType.ForgingSystem => "DefaultForgingHelperText", 
			_ => "DefaultHelperText", 
		};
	}

	public List<ICommonPopItemData>? GetCommonItemList()
	{
		return CurrentSystem switch
		{
			ESystemType.ComposeSystem => ComposeController.Instance.GetComposeItemList(), 
			ESystemType.ForgingSystem => ForgingController.Instance.GetForgingItemList(), 
			_ => null, 
		};
	}

	public int GetCurrentFixId()
	{
		return CookController.Instance.GetCurrentFixId();
	}

	public bool CheckCanFix()
	{
		return CookController.Instance.CheckCanFix();
	}

	public void SendFixToolRequest()
	{
		CookController.Instance.SendFixToolRequest(CookController.Instance.GetCurrentFixId(), CookController.Instance.GetCurrentEntityId().Value);
	}

	public int? GetSelectedLevel()
	{
		if (CurrentSystem == ESystemType.ComposeSystem)
		{
			return ComposeController.Instance.GetSelectedComposeLevel();
		}
		return null;
	}

	public void SetSelectedLevel(int level)
	{
		if (CurrentSystem == ESystemType.ComposeSystem)
		{
			ComposeController.Instance.SetSelectedComposeLevel(level);
		}
	}

	public int? GetCurrentRewardLevel()
	{
		if (CurrentSystem == ESystemType.ComposeSystem)
		{
			return ComposeController.Instance.GetRewardLevelInfo().ComposeLevel;
		}
		return null;
	}

	public int? GetCurrentRewardTotalProficiency()
	{
		if (CurrentSystem == ESystemType.ComposeSystem)
		{
			return ComposeController.Instance.GetRewardLevelInfo().TotalProficiency;
		}
		return null;
	}

	public int? GetCurrentRewardAddExp()
	{
		if (CurrentSystem == ESystemType.ComposeSystem)
		{
			return ComposeController.Instance.GetRewardLevelInfo().AddExp;
		}
		return null;
	}

	public Nullable GetComposeLevelByLevel(int level)
	{
		if (CurrentSystem == ESystemType.ComposeSystem)
		{
			return ComposeController.Instance.GetComposeLevelByLevel(level);
		}
		return null;
	}

	public string? GetLevelUpgradeTypeTexture(int level)
	{
		if (CurrentSystem == ESystemType.ComposeSystem)
		{
			return $"T_ComposeTypeLevel{level}";
		}
		return null;
	}

	public int? GetSumExpByLevel(int level)
	{
		if (CurrentSystem == ESystemType.ComposeSystem)
		{
			return ComposeController.Instance.GetSumExpByLevel(level);
		}
		return null;
	}

	public int? GetDropIdByLevel(int level)
	{
		if (CurrentSystem == ESystemType.ComposeSystem)
		{
			return ComposeController.Instance.GetDropIdByLevel(level);
		}
		return null;
	}

	public int? GetComposeMaxLevel()
	{
		if (CurrentSystem == ESystemType.ComposeSystem)
		{
			return ComposeController.Instance.GetComposeMaxLevel();
		}
		return null;
	}

	public void SendLevelRewardRequest()
	{
		if (CurrentSystem == ESystemType.ComposeSystem)
		{
			ComposeController.Instance.SendSynthesisLevelRewardRequest();
		}
	}

	public bool CheckIsBuffEx(int roleId, int itemId)
	{
		return CurrentSystem switch
		{
			ESystemType.ComposeSystem => ComposeController.Instance.CheckIsBuffEx(roleId, itemId), 
			ESystemType.ForgingSystem => ForgingController.Instance.CheckIsBuffEx(roleId, itemId), 
			_ => false, 
		};
	}

	public string? GetCommonManufactureText(int itemId)
	{
		return CurrentSystem switch
		{
			ESystemType.ComposeSystem => ComposeController.Instance.GetComposeText(itemId), 
			ESystemType.ForgingSystem => ForgingController.Instance.GetForgingText(itemId), 
			_ => null, 
		};
	}

	public int? GetCommonManufactureId(int id)
	{
		return CurrentSystem switch
		{
			ESystemType.ComposeSystem => (int?)ComposeController.Instance.GetComposeId(id), 
			ESystemType.ForgingSystem => ForgingController.Instance.GetForgingId(id), 
			_ => null, 
		};
	}

	public bool? CheckShowRoleView()
	{
		return CurrentSystem switch
		{
			ESystemType.ComposeSystem => (bool?)ComposeController.Instance.CheckShowRoleView(), 
			ESystemType.ForgingSystem => ForgingController.Instance.CheckShowRoleView(), 
			_ => null, 
		};
	}

	public int GetMaxCreateCount(int itemId)
	{
		if (CurrentSystem == ESystemType.ComposeSystem)
		{
			return ComposeController.Instance.GetMaxCreateCount(itemId);
		}
		return ForgingController.Instance.GetMaxCreateCount(itemId);
	}

	public bool? CheckCanManufacture(int itemId)
	{
		if (CurrentSystem == ESystemType.ForgingSystem)
		{
			return ForgingController.Instance.CheckCanForging(itemId);
		}
		return null;
	}

	public void SendManufacture(int itemId, int count)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		switch (CurrentSystem)
		{
		case ESystemType.ComposeSystem:
			UniTaskExtensions.Forget(ComposeController.Instance.SendManufacture(itemId, count));
			break;
		case ESystemType.ForgingSystem:
			ForgingController.Instance.SendManufacture(itemId, count);
			break;
		}
	}

	public int? GetCurrentRoleId()
	{
		return CurrentSystem switch
		{
			ESystemType.ComposeSystem => (int?)ComposeController.Instance.GetCurrentRoleId(), 
			ESystemType.ForgingSystem => ForgingController.Instance.GetCurrentRoleId(), 
			_ => null, 
		};
	}

	public void SetCurrentRoleId(int roleId)
	{
		switch (CurrentSystem)
		{
		case ESystemType.ComposeSystem:
			ComposeController.Instance.SetCurrentRoleId(roleId);
			break;
		case ESystemType.ForgingSystem:
			ForgingController.Instance.SetCurrentRoleId(roleId);
			break;
		}
	}

	public int? GetManufactureRoleId(int itemId)
	{
		return CurrentSystem switch
		{
			ESystemType.ComposeSystem => (int?)ComposeController.Instance.GetComposeRoleId(itemId), 
			ESystemType.ForgingSystem => ForgingController.Instance.GetForgingRoleId(itemId), 
			_ => null, 
		};
	}

	public List<ISingleItemInfo>? GetManufactureMaterialList(int itemId)
	{
		return CurrentSystem switch
		{
			ESystemType.ComposeSystem => ComposeController.Instance.GetManufactureMaterialList(itemId), 
			ESystemType.ForgingSystem => ForgingController.Instance.GetForgingMaterialList(itemId), 
			_ => null, 
		};
	}

	public List<ICommonRoleItemData>? GetHelpRoleItemDataList(int itemId)
	{
		return CurrentSystem switch
		{
			ESystemType.ComposeSystem => ComposeController.Instance.GetHelpRoleItemDataList(itemId), 
			ESystemType.ForgingSystem => ForgingController.Instance.GetHelpRoleItemDataList(itemId), 
			_ => null, 
		};
	}

	public bool? CheckCanShowExpItem()
	{
		if (CurrentSystem == ESystemType.ComposeSystem)
		{
			return ComposeController.Instance.CheckCanShowExpItem();
		}
		return null;
	}

	public bool? CheckShowAmountItem()
	{
		return CurrentSystem switch
		{
			ESystemType.ComposeSystem => (bool?)true, 
			ESystemType.ForgingSystem => false, 
			_ => null, 
		};
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		CommonManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static CommonManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
