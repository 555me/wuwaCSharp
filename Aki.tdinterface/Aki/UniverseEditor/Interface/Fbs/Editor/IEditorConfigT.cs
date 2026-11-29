using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IEditorConfigT
{
	public string Version { get; set; }

	public bool ShowId { get; set; }

	public bool ShowFlowEditorError { get; set; }

	public IFlowStateIndexT LastPlayFlow { get; set; }

	public string CsvName { get; set; }

	public List<int> RecentLevels { get; set; }

	public List<int> RecentSubWpMaps { get; set; }

	public bool EnableRecentSelectRecord { get; set; }

	public EMaximumDisplayCountInSelector MaximumDisplayCountInSelector { get; set; }

	public ERecentSelectRecordMode RecentSelectRecordMode { get; set; }

	public bool EnableAutoUpdateFile { get; set; }

	public bool IsTransientEntityModeDisable { get; set; }

	public bool IsAllowSubmitNotOriginFile { get; set; }

	public bool IsAllowSubmitAllWpActor { get; set; }

	public ILaunchSettingShowInMainEditorT SettingShowInMainEditor { get; set; }

	public IEditorStartConfigT EditorStartConfig { get; set; }

	public IEditorIndentationDisplaySettingT IndentationDisplaySetting { get; set; }

	public bool IsEnableBottomAoiCheck { get; set; }

	public bool IsLimitFloatBoxWidth { get; set; }

	public bool IsEnableAutoSaveRes { get; set; }

	public bool IsAskWhenAutoSaveError { get; set; }

	public bool IsLoadActorWhenJumpEntity { get; set; }

	public bool IsStayInMainWpWhenNavigateSubWpEntity { get; set; }

	public EEntityActorLoadMode EntityActorLoadMode { get; set; }

	public bool IsAskWhenLoadActor { get; set; }

	public int ActorLoadCellSize { get; set; }

	public int ParentChildAndActorDepth { get; set; }

	public int ParentChildAndActorLoadedActorTypes { get; set; }

	public int ParentChildAndActorExcludeFolders { get; set; }

	public EActorDeleteMode ActorDeleteMode { get; set; }

	public bool IsAskWhenOpenExcel { get; set; }

	public List<Record_String_BooleanT> SilentRunTestConfig { get; set; }

	public List<Record_String_BooleanT> AutoRunTestConfig { get; set; }

	public bool IsDebugTest { get; set; }

	public EActionDisabledType ActionDisabledType { get; set; }

	public ETreeNodeDisabledType TreeNodeDisabledType { get; set; }

	public bool ShowClipboardTipsInStatusBar { get; set; }

	public bool IsAllowDragDropArray { get; set; }

	public EActionHelpClickMode ActionHelpClickMode { get; set; }

	public string AkiBasePath { get; set; }

	public string ExternalJsonEditor { get; set; }

	public IEditorConfigT()
	{
		Version = null;
		ShowId = false;
		ShowFlowEditorError = false;
		LastPlayFlow = null;
		CsvName = null;
		RecentLevels = null;
		RecentSubWpMaps = null;
		EnableRecentSelectRecord = false;
		MaximumDisplayCountInSelector = EMaximumDisplayCountInSelector.None;
		RecentSelectRecordMode = ERecentSelectRecordMode.SortByCount;
		EnableAutoUpdateFile = false;
		IsTransientEntityModeDisable = false;
		IsAllowSubmitNotOriginFile = false;
		IsAllowSubmitAllWpActor = false;
		SettingShowInMainEditor = null;
		EditorStartConfig = null;
		IndentationDisplaySetting = null;
		IsEnableBottomAoiCheck = false;
		IsLimitFloatBoxWidth = false;
		IsEnableAutoSaveRes = false;
		IsAskWhenAutoSaveError = false;
		IsLoadActorWhenJumpEntity = false;
		IsStayInMainWpWhenNavigateSubWpEntity = false;
		EntityActorLoadMode = EEntityActorLoadMode.Self;
		IsAskWhenLoadActor = false;
		ActorLoadCellSize = 0;
		ParentChildAndActorDepth = 0;
		ParentChildAndActorLoadedActorTypes = 0;
		ParentChildAndActorExcludeFolders = 0;
		ActorDeleteMode = EActorDeleteMode.AskUser;
		IsAskWhenOpenExcel = false;
		SilentRunTestConfig = null;
		AutoRunTestConfig = null;
		IsDebugTest = false;
		ActionDisabledType = EActionDisabledType.SmartDisabled;
		TreeNodeDisabledType = ETreeNodeDisabledType.LocalDisabled;
		ShowClipboardTipsInStatusBar = false;
		IsAllowDragDropArray = false;
		ActionHelpClickMode = EActionHelpClickMode.OpenDetailByClick;
		AkiBasePath = null;
		ExternalJsonEditor = null;
	}
}
