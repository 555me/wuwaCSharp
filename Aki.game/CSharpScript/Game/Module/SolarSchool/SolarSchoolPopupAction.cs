using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.ActivityAction;
using CSharpScript.Game.Module.ActivityCondition;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolPopupAction : SolarSchoolActionBase
{
	private enum EPopupType
	{
		None,
		Tips,
		Favor,
		UnlockItem,
		Build,
		Confirm,
		BehaviorDone,
		BehaviorLevelUp,
		QuestUnlock,
		Event,
		AttrRankUp
	}

	private const string ParamKeyPopupType = "PopupType";

	private const string ParamKeyPopupId = "PopupId";

	private const string ParamKeyBehaviorId = "SolarSchoolBehaviorId";

	private const string ParamKeyAttributeCount = "AttributeCount";

	private const string ParamKeyTextKey = "TextKey";

	private const string ParamKeyShowAttrList = "ShowAttrList";

	private const string ParamKeyCycleMin = "CycleMin";

	private const string ParamKeyCycleMax = "CycleMax";

	private EPopupType PopupType;

	private int ItemId;

	private int Count;

	private int RoleId;

	private int PreviousLevel;

	private int FinalLevel;

	private int ConditionGroupId;

	private int ConfirmId;

	private int BehaviorId;

	private int QuestId;

	private int PopupId;

	private string TitleId = string.Empty;

	private string TipsKey = string.Empty;

	private string IconPath = string.Empty;

	private string TextKey = string.Empty;

	private bool ShowAttrList = true;

	private int CycleMin;

	private int CycleMax;

	private readonly List<SolarSchoolAttrRankUpInfo> AttributeRankUps = new List<SolarSchoolAttrRankUpInfo>();

	private EUiViewName? OpenedViewName;

	public static Dictionary<string, string> CreateEventPopupParams(ESolarSchoolPopupId popupId, int behaviorId)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string> { 
		{
			"PopupType",
			EPopupType.Event.ToString()
		} };
		int num = (int)popupId;
		dictionary.Add("PopupId", num.ToString());
		dictionary.Add("SolarSchoolBehaviorId", behaviorId.ToString());
		return dictionary;
	}

	public static Dictionary<string, string> CreateAttrRankUpPopupParams(IReadOnlyList<SolarSchoolAttrRankUpInfo> attributeRankUps)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			{
				"PopupType",
				EPopupType.AttrRankUp.ToString()
			},
			{
				"AttributeCount",
				attributeRankUps.Count.ToString()
			}
		};
		for (int i = 0; i < attributeRankUps.Count; i++)
		{
			SolarSchoolAttrRankUpInfo solarSchoolAttrRankUpInfo = attributeRankUps[i];
			string key = $"Attribute{i}";
			int attr = (int)solarSchoolAttrRankUpInfo.Attr;
			dictionary[key] = attr.ToString();
			dictionary[$"OldValue{i}"] = solarSchoolAttrRankUpInfo.OldValue.ToString();
			dictionary[$"NewValue{i}"] = solarSchoolAttrRankUpInfo.NewValue.ToString();
		}
		return dictionary;
	}

	public static Dictionary<string, string> CreateBehaviorDonePopupParams(int behaviorId, string textKey = "", bool showAttrList = true)
	{
		return new Dictionary<string, string>
		{
			{
				"PopupType",
				EPopupType.BehaviorDone.ToString()
			},
			{
				"SolarSchoolBehaviorId",
				behaviorId.ToString()
			},
			{ "TextKey", textKey },
			{
				"ShowAttrList",
				showAttrList ? "1" : "0"
			}
		};
	}

	public static Dictionary<string, string> CreateBehaviorLevelUpPopupParams(int behaviorId)
	{
		return new Dictionary<string, string>
		{
			{
				"PopupType",
				EPopupType.BehaviorLevelUp.ToString()
			},
			{
				"SolarSchoolBehaviorId",
				behaviorId.ToString()
			}
		};
	}

	protected override void OnParse(IReadOnlyDictionary<string, string> parameters)
	{
		PopupType = ParsePopupType(ActivityActionBase.GetParamString(parameters, "PopupType"));
		ItemId = ActivityActionBase.GetParamInt(parameters, "ItemId");
		Count = ActivityActionBase.GetParamInt(parameters, "Count");
		RoleId = ActivityActionBase.GetParamInt(parameters, "RoleId");
		PreviousLevel = ActivityActionBase.GetParamInt(parameters, "PreviousLevel");
		FinalLevel = ActivityActionBase.GetParamInt(parameters, "FinalLevel");
		ConditionGroupId = ActivityActionBase.GetParamInt(parameters, "ConditionGroupId");
		TitleId = ActivityActionBase.GetParamString(parameters, "TitleId");
		TipsKey = ActivityActionBase.GetParamString(parameters, "TipsKey");
		IconPath = ActivityActionBase.GetParamString(parameters, "IconPath");
		TextKey = ActivityActionBase.GetParamString(parameters, "TextKey");
		ShowAttrList = ActivityActionBase.GetParamInt(parameters, "ShowAttrList", 1) != 0;
		ConfirmId = ActivityActionBase.GetParamInt(parameters, "ConfirmId");
		BehaviorId = ActivityActionBase.GetParamInt(parameters, "SolarSchoolBehaviorId");
		QuestId = ActivityActionBase.GetParamInt(parameters, "QuestId");
		PopupId = ActivityActionBase.GetParamInt(parameters, "PopupId");
		CycleMin = ActivityActionBase.GetParamInt(parameters, "CycleMin", int.MinValue);
		CycleMax = ActivityActionBase.GetParamInt(parameters, "CycleMax", int.MaxValue);
		AttributeRankUps.Clear();
		int paramInt = ActivityActionBase.GetParamInt(parameters, "AttributeCount");
		for (int i = 0; i < paramInt; i++)
		{
			AttributeRankUps.Add(new SolarSchoolAttrRankUpInfo
			{
				Attr = (ESolarSchoolSecondAttr)ActivityActionBase.GetParamInt(parameters, $"Attribute{i}"),
				OldValue = ActivityActionBase.GetParamInt(parameters, $"OldValue{i}"),
				NewValue = ActivityActionBase.GetParamInt(parameters, $"NewValue{i}")
			});
		}
	}

	protected override void OnStart()
	{
		if (!IsCycleMatched())
		{
			MarkDone();
			return;
		}
		switch (PopupType)
		{
		case EPopupType.Tips:
			OpenTipsPopup();
			break;
		case EPopupType.Favor:
			OpenFavorPopup();
			break;
		case EPopupType.UnlockItem:
			OpenUnlockItemPopup();
			break;
		case EPopupType.Build:
			OpenBuildPopup();
			break;
		case EPopupType.Confirm:
			OpenConfirmPopup();
			break;
		case EPopupType.BehaviorDone:
			OpenBehaviorDonePopup();
			break;
		case EPopupType.BehaviorLevelUp:
			OpenBehaviorLevelUpPopup();
			break;
		case EPopupType.QuestUnlock:
			OpenQuestUnlockPopup();
			break;
		case EPopupType.Event:
			OpenEventPopup();
			break;
		case EPopupType.AttrRankUp:
			OpenAttrRankUpPopup();
			break;
		default:
			FailWithLog("[SolarSchool] PopupAction 参数非法");
			break;
		}
	}

	private bool IsCycleMatched()
	{
		int conditionCycleCount = SolarSchoolGamePlayModel.Instance.GetConditionCycleCount();
		if (conditionCycleCount >= CycleMin)
		{
			return conditionCycleCount <= CycleMax;
		}
		return false;
	}

	private void OpenTipsPopup()
	{
		if (ItemId <= 0 || Count < 0 || !SolarSchoolConfig.Instance.GetItem(ItemId).HasValue)
		{
			FailWithLog("[SolarSchool] TipsPopupAction 参数非法");
			return;
		}
		OpenedViewName = EUiViewName.SolarSchoolTipsPopupView;
		SolarSchoolUtils.ShowTipsPopup(ItemId, Count, MarkDone);
	}

	private void OpenFavorPopup()
	{
		if (RoleId <= 0 || PreviousLevel < 0 || FinalLevel <= PreviousLevel || !SolarSchoolConfig.Instance.GetRole(RoleId).HasValue || !SolarSchoolConfig.Instance.GetRoleFavorLevel(RoleId, FinalLevel).HasValue)
		{
			FailWithLog("[SolarSchool] FavorPopupAction 参数非法");
			return;
		}
		OpenedViewName = EUiViewName.SolarSchoolFavorLevelUpPopupView;
		SolarSchoolUtils.ShowFavorLevelUpPopup(RoleId, PreviousLevel, FinalLevel, MarkDone, () =>
		{
			OpenedViewName = null;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("roleId", RoleId);
			buffer[1] = ("previousLevel", PreviousLevel);
			buffer[2] = ("finalLevel", FinalLevel);
			instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 好感升级弹窗打开失败，按已完成跳过", (ReadOnlySpan<(string, object)>)buffer);
			MarkDone();
		});
	}

	private void OpenUnlockItemPopup()
	{
		if (ConditionGroupId <= 0 || !ActivityConditionCenter.Instance.TryGetGroupConditionIds(ConditionGroupId, out IReadOnlyList<int> _))
		{
			FailWithLog("[SolarSchool] UnlockItemPopupAction 参数非法");
			return;
		}
		OpenedViewName = EUiViewName.SolarSchoolUnlockItemPopupView;
		SolarSchoolUtils.ShowUnlockItemPopup(ConditionGroupId, TitleId, null, MarkDone);
	}

	private void OpenBuildPopup()
	{
		if (string.IsNullOrWhiteSpace(TipsKey) || string.IsNullOrWhiteSpace(IconPath))
		{
			FailWithLog("[SolarSchool] BuildPopupAction 参数非法");
			return;
		}
		OpenedViewName = EUiViewName.SolarSchoolBuildPopupView;
		SolarSchoolUtils.ShowBuildPopup(TipsKey, IconPath, null, MarkDone);
	}

	private void OpenConfirmPopup()
	{
		if (ConfirmId <= 0 || !ConfirmBoxConfig.Instance.GetConfirmBoxConfig(ConfirmId).HasValue)
		{
			FailWithLog("[SolarSchool] ConfirmPopupAction 参数非法");
			return;
		}
		ConfirmBoxDataNew param = new ConfirmBoxDataNew((EConfirmBoxConfigId)ConfirmId)
		{
			DestroyFunction = MarkDone
		};
		OpenedViewName = EUiViewName.SolarSchoolConfirmPopupView;
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolConfirmPopupView, param);
	}

	private void OpenQuestUnlockPopup()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		Nullable quest = SolarSchoolConfig.Instance.GetQuest(QuestId);
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SolarSchoolQuestUnlockTips)
		{
			DestroyFunction = MarkDone
		};
		string[] array = new string[1];
		SolarSchoolQuest value = quest.Value;
		array[0] = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null) ?? string.Empty;
		confirmBoxDataNew.SetTextArgs(array);
		OpenedViewName = EUiViewName.SolarSchoolConfirmPopupView;
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolConfirmPopupView, confirmBoxDataNew);
	}

	private void OpenBehaviorDonePopup()
	{
		if (BehaviorId <= 0 || !SolarSchoolGamePlayModel.Instance.PlayerData.GetCurrentLevelRow(BehaviorId).HasValue)
		{
			FailWithLog("[SolarSchool] BehaviorDonePopupAction 参数非法");
			return;
		}
		OpenedViewName = EUiViewName.SolarSchoolBehaviorDonePopupView;
		SolarSchoolUtils.ShowBehaviorDonePopup(BehaviorId, MarkDone, TextKey, ShowAttrList);
	}

	private void OpenBehaviorLevelUpPopup()
	{
		if (BehaviorId <= 0 || !SolarSchoolGamePlayModel.Instance.PlayerData.GetCurrentLevelRow(BehaviorId).HasValue)
		{
			FailWithLog("[SolarSchool] BehaviorLevelUpPopupAction 参数非法");
			return;
		}
		OpenedViewName = EUiViewName.SolarSchoolConfirmPopupView;
		SolarSchoolUtils.ShowBehaviorLevelUpPopup(BehaviorId, MarkDone);
	}

	private void OpenEventPopup()
	{
		ESolarSchoolPopupId popupId = (ESolarSchoolPopupId)PopupId;
		if (popupId == ESolarSchoolPopupId.None || !SolarSchoolConfig.Instance.GetSolarSchoolPopup(PopupId).HasValue)
		{
			FailWithLog("[SolarSchool] EventPopupAction 参数非法");
			return;
		}
		List<string> list = new List<string>();
		if (BehaviorId > 0)
		{
			list.Add(SolarSchoolGamePlayModel.Instance.PlayerData.GetBehaviorNameWithLevel(BehaviorId));
		}
		OpenedViewName = EUiViewName.SolarSchoolEventPopupView;
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolEventPopupView, new SolarSchoolEventPopupParam
		{
			PopupId = popupId,
			MainTitleParams = list,
			OnCloseCallback = MarkDone
		});
	}

	private void OpenAttrRankUpPopup()
	{
		if (AttributeRankUps.Count == 0)
		{
			FailWithLog("[SolarSchool] AttrRankUpPopupAction 参数非法");
			return;
		}
		foreach (SolarSchoolAttrRankUpInfo attributeRankUp in AttributeRankUps)
		{
			if (attributeRankUp.Attr == ESolarSchoolSecondAttr.None || attributeRankUp.NewValue <= attributeRankUp.OldValue || !SolarSchoolGamePlayModel.Instance.GetAttrConfig(attributeRankUp.Attr).HasValue)
			{
				FailWithLog("[SolarSchool] AttrRankUpPopupAction 参数非法");
				return;
			}
		}
		OpenedViewName = EUiViewName.SolarSchoolUpgradePopupView;
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolUpgradePopupView, new SolarSchoolUpgradePopupParam
		{
			AttrList = new List<SolarSchoolAttrRankUpInfo>(AttributeRankUps),
			CloseCallback = MarkDone
		}, (bool isSuccess, int _) =>
		{
			if (!isSuccess)
			{
				SolarSchoolGamePlayModel.Instance.RequeueAttrRankUps(AttributeRankUps);
				MarkDone();
			}
		});
	}

	private void FailWithLog(string message)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray19<(string, object)> buffer = default;
		buffer[0] = ("actionId", ActionId);
		buffer[1] = ("popupType", PopupType);
		buffer[2] = ("itemId", ItemId);
		buffer[3] = ("count", Count);
		buffer[4] = ("roleId", RoleId);
		buffer[5] = ("previousLevel", PreviousLevel);
		buffer[6] = ("finalLevel", FinalLevel);
		buffer[7] = ("conditionGroupId", ConditionGroupId);
		buffer[8] = ("titleId", TitleId);
		buffer[9] = ("tipsKey", TipsKey);
		buffer[10] = ("iconPath", IconPath);
		buffer[11] = ("textKey", TextKey);
		buffer[12] = ("confirmId", ConfirmId);
		buffer[13] = ("behaviorId", BehaviorId);
		buffer[14] = ("questId", QuestId);
		buffer[15] = ("popupId", PopupId);
		buffer[16] = ("cycleMin", CycleMin);
		buffer[17] = ("cycleMax", CycleMax);
		buffer[18] = ("attributeRankUpCount", AttributeRankUps.Count);
		instance.Error((ELogModule)355, (ELogAuthor)79, message, (ReadOnlySpan<(string, object)>)buffer);
		MarkFailed();
	}

	protected override void OnDelete()
	{
		CloseOpenedView();
	}

	private void CloseOpenedView()
	{
		if (OpenedViewName.HasValue)
		{
			EUiViewName value = OpenedViewName.Value;
			OpenedViewName = null;
			UiManager.Instance.CloseView(value);
		}
	}

	private EPopupType ParsePopupType(string value)
	{
		EPopupType[] values = Enum.GetValues<EPopupType>();
		for (int i = 0; i < values.Length; i++)
		{
			EPopupType ePopupType = values[i];
			if (ePopupType != EPopupType.None && string.Equals(value, ePopupType.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				return ePopupType;
			}
		}
		return EPopupType.None;
	}
}
