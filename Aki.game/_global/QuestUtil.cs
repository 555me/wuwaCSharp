using System;
using Aki.Config;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.PhoneMessage;
using CSharpScript.Game.Module.QuestMultiLine;
using CSharpScript.Game.Module.Sheriff;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class QuestUtil : Singleton
{
	private static QuestUtil? _instance;

	public static QuestUtil Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new QuestUtil();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public bool SetTrackDistanceText(UUIText? uiText, Vector inLocation)
	{
		if (uiText == null || !ObjectUtils.IsValid((UObject)(object)uiText))
		{
			return false;
		}
		if (inLocation == null)
		{
			return false;
		}
		Vector playerLocation = GeneralLogicTreeUtil.Instance.GetPlayerLocation();
		if (playerLocation == null)
		{
			return false;
		}
		double a = Vector.Dist(inLocation, playerLocation) * 0.009999999776482582;
		a = Math.Round(a);
		double num = inLocation.Z - playerLocation.Z;
		string item = a.ToString();
		LguiUtil.Instance.SetLocalText(uiText, "Meter", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
		string text = uiText.GetText();
		if (num > 300.0)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_YellowArrowUp");
			text = text + "<texture=" + resourcePath + "/>";
		}
		else if (num < -300.0)
		{
			string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("T_YellowArrowDown");
			text = text + "<texture=" + resourcePath2 + "/>";
		}
		uiText.SetText(text, true);
		return true;
	}

	public bool SetTrackDistanceText(UUIText? uiText, FVector inLocation)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (uiText == null || !ObjectUtils.IsValid((UObject)(object)uiText))
		{
			return false;
		}
		Vector playerLocation = GeneralLogicTreeUtil.Instance.GetPlayerLocation();
		if (playerLocation == null)
		{
			return false;
		}
		FVector val = playerLocation.ToUeVectorOld();
		double a = FVector.Dist(ref inLocation, ref val) * 0.01f;
		a = Math.Round(a);
		double num = (double)inLocation.Z - playerLocation.Z;
		string item = a.ToString();
		LguiUtil.Instance.SetLocalText(uiText, "Meter", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
		string text = uiText.GetText();
		if (num > 300.0)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_YellowArrowUp");
			text = text + "<texture=" + resourcePath + "/>";
		}
		else if (num < -300.0)
		{
			string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("T_YellowArrowDown");
			text = text + "<texture=" + resourcePath2 + "/>";
		}
		uiText.SetText(text, true);
		return true;
	}

	public int? GetQuestMarkId(int questType, int? questId = null)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (questId.HasValue && questId.GetValueOrDefault() != 0)
		{
			Nullable taskMarkConfigByQuestId = MapConfig.Instance.GetTaskMarkConfigByQuestId(questId.Value);
			if (taskMarkConfigByQuestId.HasValue)
			{
				TaskMark value = taskMarkConfigByQuestId.Value;
				return value.MarkId;
			}
		}
		return QuestNewConfig.Instance.GetQuestTypeMarkId(questType);
	}

	public string GetQuestMarkIconPathByQuestId(int questId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		IQuest questConfig = QuestNewModel.Instance.GetQuestConfig(questId);
		Nullable questTypeConfig = QuestNewConfig.Instance.GetQuestTypeConfig((questConfig != null) ? ((int)questConfig.Type) : 0);
		if (!questTypeConfig.HasValue)
		{
			return "";
		}
		QuestType value = questTypeConfig.Value;
		int valueOrDefault = GetQuestMarkId(value.MainId, questId).GetValueOrDefault();
		return QuestNewConfig.Instance.GetQuestTypeMark(valueOrDefault);
	}

	public bool HandleTrackCustomBoard(ITrackCustomBoard? trackCustomBoard, bool isFromHotKey = false)
	{
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		if (trackCustomBoard == null)
		{
			return false;
		}
		if (isFromHotKey && !InputManager.Instance.IsAllowOpenViewByShortcutKey())
		{
			return false;
		}
		if (trackCustomBoard.TrackPhoneMessageBoard != null)
		{
			int valueOrDefault = trackCustomBoard.TrackPhoneMessageBoard.PhoneMessageId.GetValueOrDefault();
			Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(valueOrDefault);
			if (!phoneMsgConfig.HasValue)
			{
				Log.Instance.Error((ELogModule)106, (ELogAuthor)75, "找不到对应的短信配置", new ReadOnlySpan<(string, object)>(("短信ID", (object)valueOrDefault)));
				return false;
			}
			if (!PhoneMsgModel.Instance.IsPhoneMsgUnlock(valueOrDefault))
			{
				Log.Instance.Warn((ELogModule)106, (ELogAuthor)75, "短信未解锁，无法追踪", new ReadOnlySpan<(string, object)>(("短信ID", (object)valueOrDefault)));
				return false;
			}
			if (UiManager.Instance.IsViewOpen(EUiViewName.PhoneMsgPanelViewBig) || UiManager.Instance.IsViewOpen(EUiViewName.PhoneMsgPanelViewSmall))
			{
				Log.Instance.Info((ELogModule)106, (ELogAuthor)75, "手机短信界面已打开，无需重复打开", default(ReadOnlySpan<(string, object)>));
				return true;
			}
			PhoneMsgPanelViewData param = new PhoneMsgPanelViewData
			{
				ShortMessage = phoneMsgConfig,
				NeedShowTips = false,
				NeedForceReadAllMsg = false,
				OpenWay = EPhoneMsgOpenWay.QuestTrack,
				ViewType = EPhoneMsgViewType.Big
			};
			UiManager.Instance.OpenView(EUiViewName.PhoneMsgPanelViewBig, param);
			return true;
		}
		ITrackQuestBranchBoardConfig trackQuestBranchBoard = trackCustomBoard.TrackQuestBranchBoard;
		if (trackQuestBranchBoard != null)
		{
			if (UiManager.Instance.IsViewOpen(EUiViewName.QuestMultiLineView))
			{
				Log.Instance.Info((ELogModule)344, (ELogAuthor)106, "分线界面已打开，无需重复打开", default(ReadOnlySpan<(string, object)>));
				return true;
			}
			int id = trackQuestBranchBoard.Id;
			bool valueOrDefault2 = trackQuestBranchBoard.EnableAnimation == true;
			UniTaskExtensions.Forget<int?>(QuestMultiLineController.Instance.OpenQuestMultiLineView(id, valueOrDefault2));
			return true;
		}
		if (trackCustomBoard.SheriffAnomalyProgressBoard != null)
		{
			return HandleAnomalyProgressBoard(trackCustomBoard);
		}
		if (trackCustomBoard.SheriffReasoningBoard != null)
		{
			return HandleSheriffReasoningBoard(trackCustomBoard);
		}
		if (trackCustomBoard.SheriffClueDetailBoard != null)
		{
			return HandleSheriffClueDetailBoard(trackCustomBoard);
		}
		return false;
	}

	private bool HandleAnomalyProgressBoard(ITrackCustomBoard trackCustomBoard)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		ISheriffAnomalyProgressBoardConfig sheriffAnomalyProgressBoard = trackCustomBoard.SheriffAnomalyProgressBoard;
		if (sheriffAnomalyProgressBoard != null)
		{
			if (UiManager.Instance.IsViewOpen(EUiViewName.SheriffReportPop))
			{
				Log.Instance.Info((ELogModule)347, (ELogAuthor)108, "案情进展界面已打开，无需重复打开", default(ReadOnlySpan<(string, object)>));
				return true;
			}
			int anomalyId = sheriffAnomalyProgressBoard.AnomalyId;
			Nullable anomalyConfigById = SheriffConfig.Instance.GetAnomalyConfigById(anomalyId);
			if (!anomalyConfigById.HasValue)
			{
				Log.Instance.Error((ELogModule)347, (ELogAuthor)108, "找不到对应的案情事件配置", new ReadOnlySpan<(string, object)>(("事件Id", (object)anomalyId)));
				return false;
			}
			SheriffAnomaly value = anomalyConfigById.Value;
			int criminalId = value.CriminalId;
			SheriffController.Instance.OpenSheriffReportPop(criminalId, bothPage: true);
			return true;
		}
		return false;
	}

	private bool HandleSheriffReasoningBoard(ITrackCustomBoard trackCustomBoard)
	{
		ISheriffReasoningBoardConfig sheriffReasoningBoard = trackCustomBoard.SheriffReasoningBoard;
		if (sheriffReasoningBoard != null)
		{
			if (UiManager.Instance.IsViewOpen(EUiViewName.SheriffMainView))
			{
				Log.Instance.Info((ELogModule)347, (ELogAuthor)78, "推理进展界面已打开，无需重复打开", default(ReadOnlySpan<(string, object)>));
				return true;
			}
			int id = sheriffReasoningBoard.Id;
			SheriffController.Instance.OpenAnalysisClueView(id);
			return true;
		}
		return false;
	}

	private bool HandleSheriffClueDetailBoard(ITrackCustomBoard trackCustomBoard)
	{
		if (trackCustomBoard.SheriffClueDetailBoard != null)
		{
			if (UiManager.Instance.IsViewOpen(EUiViewName.SheriffShowClueViewPop))
			{
				Log.Instance.Info((ELogModule)347, (ELogAuthor)78, "推理线索界面已打开，无需重复打开", default(ReadOnlySpan<(string, object)>));
				return true;
			}
			SheriffController.Instance.OpenDetailClueFromQuestPanel();
			return true;
		}
		return false;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		QuestUtil? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static QuestUtil()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
