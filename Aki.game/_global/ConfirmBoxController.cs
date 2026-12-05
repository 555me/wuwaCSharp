using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using CSharpScript.Typing;
using UnrealEngine;

[Controller(0)]
public class ConfirmBoxController : ControllerBase
{
	private readonly Dictionary<EConfirmBoxType, EUiViewName> ConfirmBoxMapNameMap = new Dictionary<EConfirmBoxType, EUiViewName>
	{
		{
			EConfirmBoxType.Small,
			EUiViewName.ConfirmBoxView
		},
		{
			EConfirmBoxType.Middle,
			EUiViewName.ConfirmBoxMiddleView
		},
		{
			EConfirmBoxType.MiddleWithoutItem,
			EUiViewName.ConfirmBoxMiddleWithoutItemView
		},
		{
			EConfirmBoxType.RacingBets,
			EUiViewName.RacingBetsConfirmBoxView
		},
		{
			EConfirmBoxType.FloroRanch,
			EUiViewName.FloroRanchConfirmBoxView
		},
		{
			EConfirmBoxType.MatchThree,
			EUiViewName.MatchThreeConfirmBoxView
		},
		{
			EConfirmBoxType.Cyberpunk,
			EUiViewName.CyberpunkConfirmBoxView
		},
		{
			EConfirmBoxType.KurotatoSave,
			EUiViewName.KurotatoPopupSaveView
		},
		{
			EConfirmBoxType.DangoBrawl,
			EUiViewName.DangoBrawlConfirmBoxView
		},
		{
			EConfirmBoxType.SolarSchool,
			EUiViewName.SolarSchoolConfirmPopupView
		}
	};

	private static ConfirmBoxController? _Instance;

	public static ConfirmBoxController Instance => _Instance;

	public bool ShowConfirmBoxNew(ConfirmBoxDataNew confirmBoxDataNew)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Nullable confirmBoxConfig = ConfirmBoxConfig.Instance.GetConfirmBoxConfig((int)confirmBoxDataNew.ConfigId);
		if (confirmBoxConfig.HasValue)
		{
			ConfirmBox valueOrDefault = confirmBoxConfig.GetValueOrDefault();
			if (valueOrDefault.ToggleType == 1)
			{
				ConfirmBoxModel instance = ConfirmBoxModel.Instance;
				if (instance != null && instance.NotShowAgainSet.Contains(confirmBoxDataNew.ConfigId))
				{
					if (confirmBoxDataNew.FunctionMap.TryGetValue(2, out Action value))
					{
						value?.Invoke();
					}
					return false;
				}
			}
		}
		EUiViewName? uiViewName = GetUiViewName((int)confirmBoxDataNew.ConfigId);
		if (confirmBoxDataNew.FunctionMap.Count > 0)
		{
			confirmBoxDataNew.IsMultipleView = true;
		}
		if (uiViewName.HasValue)
		{
			UiManager.Instance.OpenView(uiViewName.Value, confirmBoxDataNew, confirmBoxDataNew.FinishOpenFunction);
			return true;
		}
		return false;
	}

	public bool CheckIsConfirmBoxOpen()
	{
		foreach (EUiViewName value in ConfirmBoxMapNameMap.Values)
		{
			if (UiManager.Instance.IsViewOpen(value))
			{
				return true;
			}
		}
		return false;
	}

	public void CloseConfirmBoxView()
	{
		foreach (EUiViewName value in ConfirmBoxMapNameMap.Values)
		{
			UiManager.Instance.CloseView(value);
		}
	}

	public void ShowNetWorkConfirmBoxView(ConfirmBoxDataNew confirmBoxDataNew, TOpenViewCallBack? finishCallback = null)
	{
		confirmBoxDataNew.NotAddChildToTopStackView = true;
		UiManager.Instance.OpenView(EUiViewName.NetWorkConfirmBoxView, confirmBoxDataNew, finishCallback);
	}

	public void CloseNetWorkConfirmBoxView(int viewId, Action<bool>? finishCallback = null)
	{
		UiManager.Instance.CloseViewById(viewId, finishCallback);
	}

	public void ShowFirstCurrencyConfirm()
	{
		int? num = GachaConfig.Instance.PrimaryCurrency();
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.FirstCurrency);
		if (num.HasValue)
		{
			string itemName = ItemConfig.Instance.GetItemName(num.Value);
			confirmBoxDataNew.SetTextArgs(itemName);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				PayShopController.Instance.OpenPayShopViewToRecharge();
			};
			ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	public void ShowExitGameConfirmBox()
	{
		if (KuroSdkController.Instance.CanUseSdk())
		{
			KuroSdkController.Instance.PostKuroSdkEvent(EKuroSdkEventKey.KUROSDKEXIT);
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ExitGame);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			if (GlobalData.IsPlayInEditor)
			{
				UKismetSystemLibrary.QuitGame((UObject)(object)GlobalData.World, (APlayerController)null, (EQuitPreference)0, false);
			}
			else
			{
				KuroApplication.ExitWithReason(false, "ExitGameConfirmBox");
			}
		};
		ShowConfirmBoxNew(confirmBoxDataNew);
	}

	public void ShowReturnLoginConfirmBox()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ExitGameOrReturnLogin);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			ReConnectController.Instance.Logout(ELogoutReason.ExitGameConfirmBox);
		};
		confirmBoxDataNew.FunctionMap[1] = () =>
		{
			KuroSdkController.Instance.PostKuroSdkEvent(EKuroSdkEventKey.KUROSDKEXIT);
		};
		ShowConfirmBoxNew(confirmBoxDataNew);
	}

	public EUiViewName? GetUiViewName(int configId)
	{
		EConfirmBoxType valueOrDefault = (EConfirmBoxType)ConfirmBoxConfig.Instance.GetUiShowType(configId).GetValueOrDefault();
		if (!ConfirmBoxMapNameMap.TryGetValue(valueOrDefault, out var value))
		{
			return null;
		}
		return value;
	}

	public static ConfirmBoxController GetOrCreateInstance()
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
		_Instance = new ConfirmBoxController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ConfirmBoxController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
