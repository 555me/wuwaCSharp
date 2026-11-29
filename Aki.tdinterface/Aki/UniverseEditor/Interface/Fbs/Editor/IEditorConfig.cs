using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IEditorConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Version
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool ShowId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ShowFlowEditorError
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IFlowStateIndex? LastPlayFlow
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IFlowStateIndex).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string CsvName
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int RecentLevelsLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RecentSubWpMapsLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool EnableRecentSelectRecord
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public EMaximumDisplayCountInSelector MaximumDisplayCountInSelector
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return EMaximumDisplayCountInSelector.None;
			}
			return (EMaximumDisplayCountInSelector)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ERecentSelectRecordMode RecentSelectRecordMode
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return ERecentSelectRecordMode.SortByCount;
			}
			return (ERecentSelectRecordMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool EnableAutoUpdateFile
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsTransientEntityModeDisable
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsAllowSubmitNotOriginFile
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsAllowSubmitAllWpActor
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ILaunchSettingShowInMainEditor? SettingShowInMainEditor
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return default(ILaunchSettingShowInMainEditor).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IEditorStartConfig? EditorStartConfig
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return default(IEditorStartConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IEditorIndentationDisplaySetting? IndentationDisplaySetting
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return default(IEditorIndentationDisplaySetting).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsEnableBottomAoiCheck
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsLimitFloatBoxWidth
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsEnableAutoSaveRes
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsAskWhenAutoSaveError
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsLoadActorWhenJumpEntity
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsStayInMainWpWhenNavigateSubWpEntity
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public EEntityActorLoadMode EntityActorLoadMode
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return EEntityActorLoadMode.Self;
			}
			return (EEntityActorLoadMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsAskWhenLoadActor
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int ActorLoadCellSize
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ParentChildAndActorDepth
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ParentChildAndActorLoadedActorTypes
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ParentChildAndActorExcludeFolders
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public EActorDeleteMode ActorDeleteMode
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return EActorDeleteMode.AskUser;
			}
			return (EActorDeleteMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsAskWhenOpenExcel
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int SilentRunTestConfigLength
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int AutoRunTestConfigLength
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool IsDebugTest
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public EActionDisabledType ActionDisabledType
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return EActionDisabledType.SmartDisabled;
			}
			return (EActionDisabledType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ETreeNodeDisabledType TreeNodeDisabledType
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return ETreeNodeDisabledType.LocalDisabled;
			}
			return (ETreeNodeDisabledType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool ShowClipboardTipsInStatusBar
	{
		get
		{
			int num = __p.__offset(76);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsAllowDragDropArray
	{
		get
		{
			int num = __p.__offset(78);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public EActionHelpClickMode ActionHelpClickMode
	{
		get
		{
			int num = __p.__offset(80);
			if (num == 0)
			{
				return EActionHelpClickMode.OpenDetailByClick;
			}
			return (EActionHelpClickMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string AkiBasePath
	{
		get
		{
			int num = __p.__offset(82);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ExternalJsonEditor
	{
		get
		{
			int num = __p.__offset(84);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEditorConfig GetRootAsIEditorConfig(ByteBuffer _bb)
	{
		return GetRootAsIEditorConfig(_bb, default);
	}

	public static IEditorConfig GetRootAsIEditorConfig(ByteBuffer _bb, IEditorConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEditorConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetVersionBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetVersionArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetCsvNameBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetCsvNameArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public int RecentLevels(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecentLevelsBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetRecentLevelsArray()
	{
		return __p.__vector_as_array<int>(14);
	}

	public int RecentSubWpMaps(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecentSubWpMapsBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetRecentSubWpMapsArray()
	{
		return __p.__vector_as_array<int>(16);
	}

	public Record_String_Boolean? SilentRunTestConfig(int j)
	{
		int num = __p.__offset(66);
		if (num == 0)
		{
			return null;
		}
		return default(Record_String_Boolean).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Record_String_Boolean? AutoRunTestConfig(int j)
	{
		int num = __p.__offset(68);
		if (num == 0)
		{
			return null;
		}
		return default(Record_String_Boolean).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetAkiBasePathBytes()
	{
		return __p.__vector_as_span<byte>(82, 1);
	}

	public byte[] GetAkiBasePathArray()
	{
		return __p.__vector_as_array<byte>(82);
	}

	public Span<byte> GetExternalJsonEditorBytes()
	{
		return __p.__vector_as_span<byte>(84, 1);
	}

	public byte[] GetExternalJsonEditorArray()
	{
		return __p.__vector_as_array<byte>(84);
	}

	public static Offset<IEditorConfig> CreateIEditorConfig(FlatBufferBuilder builder, StringOffset VersionOffset = default(StringOffset), bool ShowId = false, bool ShowFlowEditorError = false, Offset<IFlowStateIndex> LastPlayFlowOffset = default(Offset<IFlowStateIndex>), StringOffset CsvNameOffset = default(StringOffset), VectorOffset RecentLevelsOffset = default(VectorOffset), VectorOffset RecentSubWpMapsOffset = default(VectorOffset), bool EnableRecentSelectRecord = false, EMaximumDisplayCountInSelector MaximumDisplayCountInSelector = EMaximumDisplayCountInSelector.None, ERecentSelectRecordMode RecentSelectRecordMode = ERecentSelectRecordMode.SortByCount, bool EnableAutoUpdateFile = false, bool IsTransientEntityModeDisable = false, bool IsAllowSubmitNotOriginFile = false, bool IsAllowSubmitAllWpActor = false, Offset<ILaunchSettingShowInMainEditor> SettingShowInMainEditorOffset = default(Offset<ILaunchSettingShowInMainEditor>), Offset<IEditorStartConfig> EditorStartConfigOffset = default(Offset<IEditorStartConfig>), Offset<IEditorIndentationDisplaySetting> IndentationDisplaySettingOffset = default(Offset<IEditorIndentationDisplaySetting>), bool IsEnableBottomAoiCheck = false, bool IsLimitFloatBoxWidth = false, bool IsEnableAutoSaveRes = false, bool IsAskWhenAutoSaveError = false, bool IsLoadActorWhenJumpEntity = false, bool IsStayInMainWpWhenNavigateSubWpEntity = false, EEntityActorLoadMode EntityActorLoadMode = EEntityActorLoadMode.Self, bool IsAskWhenLoadActor = false, int ActorLoadCellSize = 0, int ParentChildAndActorDepth = 0, int ParentChildAndActorLoadedActorTypes = 0, int ParentChildAndActorExcludeFolders = 0, EActorDeleteMode ActorDeleteMode = EActorDeleteMode.AskUser, bool IsAskWhenOpenExcel = false, VectorOffset SilentRunTestConfigOffset = default(VectorOffset), VectorOffset AutoRunTestConfigOffset = default(VectorOffset), bool IsDebugTest = false, EActionDisabledType ActionDisabledType = EActionDisabledType.SmartDisabled, ETreeNodeDisabledType TreeNodeDisabledType = ETreeNodeDisabledType.LocalDisabled, bool ShowClipboardTipsInStatusBar = false, bool IsAllowDragDropArray = false, EActionHelpClickMode ActionHelpClickMode = EActionHelpClickMode.OpenDetailByClick, StringOffset AkiBasePathOffset = default(StringOffset), StringOffset ExternalJsonEditorOffset = default(StringOffset))
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(41);
		AddExternalJsonEditor(builder, ExternalJsonEditorOffset);
		AddAkiBasePath(builder, AkiBasePathOffset);
		AddAutoRunTestConfig(builder, AutoRunTestConfigOffset);
		AddSilentRunTestConfig(builder, SilentRunTestConfigOffset);
		AddParentChildAndActorExcludeFolders(builder, ParentChildAndActorExcludeFolders);
		AddParentChildAndActorLoadedActorTypes(builder, ParentChildAndActorLoadedActorTypes);
		AddParentChildAndActorDepth(builder, ParentChildAndActorDepth);
		AddActorLoadCellSize(builder, ActorLoadCellSize);
		AddIndentationDisplaySetting(builder, IndentationDisplaySettingOffset);
		AddEditorStartConfig(builder, EditorStartConfigOffset);
		AddSettingShowInMainEditor(builder, SettingShowInMainEditorOffset);
		AddRecentSubWpMaps(builder, RecentSubWpMapsOffset);
		AddRecentLevels(builder, RecentLevelsOffset);
		AddCsvName(builder, CsvNameOffset);
		AddLastPlayFlow(builder, LastPlayFlowOffset);
		AddVersion(builder, VersionOffset);
		AddActionHelpClickMode(builder, ActionHelpClickMode);
		AddIsAllowDragDropArray(builder, IsAllowDragDropArray);
		AddShowClipboardTipsInStatusBar(builder, ShowClipboardTipsInStatusBar);
		AddTreeNodeDisabledType(builder, TreeNodeDisabledType);
		AddActionDisabledType(builder, ActionDisabledType);
		AddIsDebugTest(builder, IsDebugTest);
		AddIsAskWhenOpenExcel(builder, IsAskWhenOpenExcel);
		AddActorDeleteMode(builder, ActorDeleteMode);
		AddIsAskWhenLoadActor(builder, IsAskWhenLoadActor);
		AddEntityActorLoadMode(builder, EntityActorLoadMode);
		AddIsStayInMainWpWhenNavigateSubWpEntity(builder, IsStayInMainWpWhenNavigateSubWpEntity);
		AddIsLoadActorWhenJumpEntity(builder, IsLoadActorWhenJumpEntity);
		AddIsAskWhenAutoSaveError(builder, IsAskWhenAutoSaveError);
		AddIsEnableAutoSaveRes(builder, IsEnableAutoSaveRes);
		AddIsLimitFloatBoxWidth(builder, IsLimitFloatBoxWidth);
		AddIsEnableBottomAoiCheck(builder, IsEnableBottomAoiCheck);
		AddIsAllowSubmitAllWpActor(builder, IsAllowSubmitAllWpActor);
		AddIsAllowSubmitNotOriginFile(builder, IsAllowSubmitNotOriginFile);
		AddIsTransientEntityModeDisable(builder, IsTransientEntityModeDisable);
		AddEnableAutoUpdateFile(builder, EnableAutoUpdateFile);
		AddRecentSelectRecordMode(builder, RecentSelectRecordMode);
		AddMaximumDisplayCountInSelector(builder, MaximumDisplayCountInSelector);
		AddEnableRecentSelectRecord(builder, EnableRecentSelectRecord);
		AddShowFlowEditorError(builder, ShowFlowEditorError);
		AddShowId(builder, ShowId);
		return EndIEditorConfig(builder);
	}

	public static void StartIEditorConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(41);
	}

	public static void AddVersion(FlatBufferBuilder builder, StringOffset versionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, versionOffset.Value, 0);
	}

	public static void AddShowId(FlatBufferBuilder builder, bool showId)
	{
		builder.AddBool(1, showId, false);
	}

	public static void AddShowFlowEditorError(FlatBufferBuilder builder, bool showFlowEditorError)
	{
		builder.AddBool(2, showFlowEditorError, false);
	}

	public static void AddLastPlayFlow(FlatBufferBuilder builder, Offset<IFlowStateIndex> lastPlayFlowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, lastPlayFlowOffset.Value, 0);
	}

	public static void AddCsvName(FlatBufferBuilder builder, StringOffset csvNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, csvNameOffset.Value, 0);
	}

	public static void AddRecentLevels(FlatBufferBuilder builder, VectorOffset recentLevelsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, recentLevelsOffset.Value, 0);
	}

	public static VectorOffset CreateRecentLevelsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRecentLevelsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRecentLevelsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRecentLevelsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRecentLevelsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddRecentSubWpMaps(FlatBufferBuilder builder, VectorOffset recentSubWpMapsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, recentSubWpMapsOffset.Value, 0);
	}

	public static VectorOffset CreateRecentSubWpMapsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRecentSubWpMapsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRecentSubWpMapsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRecentSubWpMapsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRecentSubWpMapsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddEnableRecentSelectRecord(FlatBufferBuilder builder, bool enableRecentSelectRecord)
	{
		builder.AddBool(7, enableRecentSelectRecord, false);
	}

	public static void AddMaximumDisplayCountInSelector(FlatBufferBuilder builder, EMaximumDisplayCountInSelector maximumDisplayCountInSelector)
	{
		builder.AddByte(8, (byte)maximumDisplayCountInSelector, (byte)0);
	}

	public static void AddRecentSelectRecordMode(FlatBufferBuilder builder, ERecentSelectRecordMode recentSelectRecordMode)
	{
		builder.AddByte(9, (byte)recentSelectRecordMode, (byte)0);
	}

	public static void AddEnableAutoUpdateFile(FlatBufferBuilder builder, bool enableAutoUpdateFile)
	{
		builder.AddBool(10, enableAutoUpdateFile, false);
	}

	public static void AddIsTransientEntityModeDisable(FlatBufferBuilder builder, bool isTransientEntityModeDisable)
	{
		builder.AddBool(11, isTransientEntityModeDisable, false);
	}

	public static void AddIsAllowSubmitNotOriginFile(FlatBufferBuilder builder, bool isAllowSubmitNotOriginFile)
	{
		builder.AddBool(12, isAllowSubmitNotOriginFile, false);
	}

	public static void AddIsAllowSubmitAllWpActor(FlatBufferBuilder builder, bool isAllowSubmitAllWpActor)
	{
		builder.AddBool(13, isAllowSubmitAllWpActor, false);
	}

	public static void AddSettingShowInMainEditor(FlatBufferBuilder builder, Offset<ILaunchSettingShowInMainEditor> settingShowInMainEditorOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(14, settingShowInMainEditorOffset.Value, 0);
	}

	public static void AddEditorStartConfig(FlatBufferBuilder builder, Offset<IEditorStartConfig> editorStartConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(15, editorStartConfigOffset.Value, 0);
	}

	public static void AddIndentationDisplaySetting(FlatBufferBuilder builder, Offset<IEditorIndentationDisplaySetting> indentationDisplaySettingOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(16, indentationDisplaySettingOffset.Value, 0);
	}

	public static void AddIsEnableBottomAoiCheck(FlatBufferBuilder builder, bool isEnableBottomAoiCheck)
	{
		builder.AddBool(17, isEnableBottomAoiCheck, false);
	}

	public static void AddIsLimitFloatBoxWidth(FlatBufferBuilder builder, bool isLimitFloatBoxWidth)
	{
		builder.AddBool(18, isLimitFloatBoxWidth, false);
	}

	public static void AddIsEnableAutoSaveRes(FlatBufferBuilder builder, bool isEnableAutoSaveRes)
	{
		builder.AddBool(19, isEnableAutoSaveRes, false);
	}

	public static void AddIsAskWhenAutoSaveError(FlatBufferBuilder builder, bool isAskWhenAutoSaveError)
	{
		builder.AddBool(20, isAskWhenAutoSaveError, false);
	}

	public static void AddIsLoadActorWhenJumpEntity(FlatBufferBuilder builder, bool isLoadActorWhenJumpEntity)
	{
		builder.AddBool(21, isLoadActorWhenJumpEntity, false);
	}

	public static void AddIsStayInMainWpWhenNavigateSubWpEntity(FlatBufferBuilder builder, bool isStayInMainWpWhenNavigateSubWpEntity)
	{
		builder.AddBool(22, isStayInMainWpWhenNavigateSubWpEntity, false);
	}

	public static void AddEntityActorLoadMode(FlatBufferBuilder builder, EEntityActorLoadMode entityActorLoadMode)
	{
		builder.AddByte(23, (byte)entityActorLoadMode, (byte)0);
	}

	public static void AddIsAskWhenLoadActor(FlatBufferBuilder builder, bool isAskWhenLoadActor)
	{
		builder.AddBool(24, isAskWhenLoadActor, false);
	}

	public static void AddActorLoadCellSize(FlatBufferBuilder builder, int actorLoadCellSize)
	{
		builder.AddInt(25, actorLoadCellSize, 0);
	}

	public static void AddParentChildAndActorDepth(FlatBufferBuilder builder, int parentChildAndActorDepth)
	{
		builder.AddInt(26, parentChildAndActorDepth, 0);
	}

	public static void AddParentChildAndActorLoadedActorTypes(FlatBufferBuilder builder, int parentChildAndActorLoadedActorTypes)
	{
		builder.AddInt(27, parentChildAndActorLoadedActorTypes, 0);
	}

	public static void AddParentChildAndActorExcludeFolders(FlatBufferBuilder builder, int parentChildAndActorExcludeFolders)
	{
		builder.AddInt(28, parentChildAndActorExcludeFolders, 0);
	}

	public static void AddActorDeleteMode(FlatBufferBuilder builder, EActorDeleteMode actorDeleteMode)
	{
		builder.AddByte(29, (byte)actorDeleteMode, (byte)0);
	}

	public static void AddIsAskWhenOpenExcel(FlatBufferBuilder builder, bool isAskWhenOpenExcel)
	{
		builder.AddBool(30, isAskWhenOpenExcel, false);
	}

	public static void AddSilentRunTestConfig(FlatBufferBuilder builder, VectorOffset silentRunTestConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(31, silentRunTestConfigOffset.Value, 0);
	}

	public static VectorOffset CreateSilentRunTestConfigVector(FlatBufferBuilder builder, Offset<Record_String_Boolean>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSilentRunTestConfigVectorBlock(FlatBufferBuilder builder, Offset<Record_String_Boolean>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<Record_String_Boolean>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSilentRunTestConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<Record_String_Boolean>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<Record_String_Boolean>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSilentRunTestConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<Record_String_Boolean>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSilentRunTestConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddAutoRunTestConfig(FlatBufferBuilder builder, VectorOffset autoRunTestConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(32, autoRunTestConfigOffset.Value, 0);
	}

	public static VectorOffset CreateAutoRunTestConfigVector(FlatBufferBuilder builder, Offset<Record_String_Boolean>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAutoRunTestConfigVectorBlock(FlatBufferBuilder builder, Offset<Record_String_Boolean>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<Record_String_Boolean>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAutoRunTestConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<Record_String_Boolean>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<Record_String_Boolean>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAutoRunTestConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<Record_String_Boolean>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAutoRunTestConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIsDebugTest(FlatBufferBuilder builder, bool isDebugTest)
	{
		builder.AddBool(33, isDebugTest, false);
	}

	public static void AddActionDisabledType(FlatBufferBuilder builder, EActionDisabledType actionDisabledType)
	{
		builder.AddByte(34, (byte)actionDisabledType, (byte)0);
	}

	public static void AddTreeNodeDisabledType(FlatBufferBuilder builder, ETreeNodeDisabledType treeNodeDisabledType)
	{
		builder.AddByte(35, (byte)treeNodeDisabledType, (byte)0);
	}

	public static void AddShowClipboardTipsInStatusBar(FlatBufferBuilder builder, bool showClipboardTipsInStatusBar)
	{
		builder.AddBool(36, showClipboardTipsInStatusBar, false);
	}

	public static void AddIsAllowDragDropArray(FlatBufferBuilder builder, bool isAllowDragDropArray)
	{
		builder.AddBool(37, isAllowDragDropArray, false);
	}

	public static void AddActionHelpClickMode(FlatBufferBuilder builder, EActionHelpClickMode actionHelpClickMode)
	{
		builder.AddByte(38, (byte)actionHelpClickMode, (byte)0);
	}

	public static void AddAkiBasePath(FlatBufferBuilder builder, StringOffset akiBasePathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(39, akiBasePathOffset.Value, 0);
	}

	public static void AddExternalJsonEditor(FlatBufferBuilder builder, StringOffset externalJsonEditorOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(40, externalJsonEditorOffset.Value, 0);
	}

	public static Offset<IEditorConfig> EndIEditorConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEditorConfig>(builder.EndTable());
	}

	public IEditorConfigT UnPack()
	{
		IEditorConfigT editorConfigT = new IEditorConfigT();
		UnPackTo(editorConfigT);
		return editorConfigT;
	}

	public void UnPackTo(IEditorConfigT _o)
	{
		_o.Version = Version;
		_o.ShowId = ShowId;
		_o.ShowFlowEditorError = ShowFlowEditorError;
		_o.LastPlayFlow = (LastPlayFlow.HasValue ? LastPlayFlow.Value.UnPack() : null);
		_o.CsvName = CsvName;
		_o.RecentLevels = new List<int>();
		for (int i = 0; i < RecentLevelsLength; i++)
		{
			_o.RecentLevels.Add(RecentLevels(i));
		}
		_o.RecentSubWpMaps = new List<int>();
		for (int j = 0; j < RecentSubWpMapsLength; j++)
		{
			_o.RecentSubWpMaps.Add(RecentSubWpMaps(j));
		}
		_o.EnableRecentSelectRecord = EnableRecentSelectRecord;
		_o.MaximumDisplayCountInSelector = MaximumDisplayCountInSelector;
		_o.RecentSelectRecordMode = RecentSelectRecordMode;
		_o.EnableAutoUpdateFile = EnableAutoUpdateFile;
		_o.IsTransientEntityModeDisable = IsTransientEntityModeDisable;
		_o.IsAllowSubmitNotOriginFile = IsAllowSubmitNotOriginFile;
		_o.IsAllowSubmitAllWpActor = IsAllowSubmitAllWpActor;
		_o.SettingShowInMainEditor = (SettingShowInMainEditor.HasValue ? SettingShowInMainEditor.Value.UnPack() : null);
		_o.EditorStartConfig = (EditorStartConfig.HasValue ? EditorStartConfig.Value.UnPack() : null);
		_o.IndentationDisplaySetting = (IndentationDisplaySetting.HasValue ? IndentationDisplaySetting.Value.UnPack() : null);
		_o.IsEnableBottomAoiCheck = IsEnableBottomAoiCheck;
		_o.IsLimitFloatBoxWidth = IsLimitFloatBoxWidth;
		_o.IsEnableAutoSaveRes = IsEnableAutoSaveRes;
		_o.IsAskWhenAutoSaveError = IsAskWhenAutoSaveError;
		_o.IsLoadActorWhenJumpEntity = IsLoadActorWhenJumpEntity;
		_o.IsStayInMainWpWhenNavigateSubWpEntity = IsStayInMainWpWhenNavigateSubWpEntity;
		_o.EntityActorLoadMode = EntityActorLoadMode;
		_o.IsAskWhenLoadActor = IsAskWhenLoadActor;
		_o.ActorLoadCellSize = ActorLoadCellSize;
		_o.ParentChildAndActorDepth = ParentChildAndActorDepth;
		_o.ParentChildAndActorLoadedActorTypes = ParentChildAndActorLoadedActorTypes;
		_o.ParentChildAndActorExcludeFolders = ParentChildAndActorExcludeFolders;
		_o.ActorDeleteMode = ActorDeleteMode;
		_o.IsAskWhenOpenExcel = IsAskWhenOpenExcel;
		_o.SilentRunTestConfig = new List<Record_String_BooleanT>();
		for (int k = 0; k < SilentRunTestConfigLength; k++)
		{
			_o.SilentRunTestConfig.Add(SilentRunTestConfig(k).HasValue ? SilentRunTestConfig(k).Value.UnPack() : null);
		}
		_o.AutoRunTestConfig = new List<Record_String_BooleanT>();
		for (int l = 0; l < AutoRunTestConfigLength; l++)
		{
			_o.AutoRunTestConfig.Add(AutoRunTestConfig(l).HasValue ? AutoRunTestConfig(l).Value.UnPack() : null);
		}
		_o.IsDebugTest = IsDebugTest;
		_o.ActionDisabledType = ActionDisabledType;
		_o.TreeNodeDisabledType = TreeNodeDisabledType;
		_o.ShowClipboardTipsInStatusBar = ShowClipboardTipsInStatusBar;
		_o.IsAllowDragDropArray = IsAllowDragDropArray;
		_o.ActionHelpClickMode = ActionHelpClickMode;
		_o.AkiBasePath = AkiBasePath;
		_o.ExternalJsonEditor = ExternalJsonEditor;
	}

	public static Offset<IEditorConfig> Pack(FlatBufferBuilder builder, IEditorConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset versionOffset = ((_o.Version == null) ? default(StringOffset) : builder.CreateString(_o.Version));
		Offset<IFlowStateIndex> lastPlayFlowOffset = ((_o.LastPlayFlow == null) ? default(Offset<IFlowStateIndex>) : IFlowStateIndex.Pack(builder, _o.LastPlayFlow));
		StringOffset csvNameOffset = ((_o.CsvName == null) ? default(StringOffset) : builder.CreateString(_o.CsvName));
		VectorOffset recentLevelsOffset = default;
		if (_o.RecentLevels != null)
		{
			int[] data = _o.RecentLevels.ToArray();
			recentLevelsOffset = CreateRecentLevelsVector(builder, data);
		}
		VectorOffset recentSubWpMapsOffset = default;
		if (_o.RecentSubWpMaps != null)
		{
			int[] data2 = _o.RecentSubWpMaps.ToArray();
			recentSubWpMapsOffset = CreateRecentSubWpMapsVector(builder, data2);
		}
		Offset<ILaunchSettingShowInMainEditor> settingShowInMainEditorOffset = ((_o.SettingShowInMainEditor == null) ? default(Offset<ILaunchSettingShowInMainEditor>) : ILaunchSettingShowInMainEditor.Pack(builder, _o.SettingShowInMainEditor));
		Offset<IEditorStartConfig> editorStartConfigOffset = ((_o.EditorStartConfig == null) ? default(Offset<IEditorStartConfig>) : IEditorStartConfig.Pack(builder, _o.EditorStartConfig));
		Offset<IEditorIndentationDisplaySetting> indentationDisplaySettingOffset = ((_o.IndentationDisplaySetting == null) ? default(Offset<IEditorIndentationDisplaySetting>) : IEditorIndentationDisplaySetting.Pack(builder, _o.IndentationDisplaySetting));
		VectorOffset silentRunTestConfigOffset = default;
		if (_o.SilentRunTestConfig != null)
		{
			Offset<Record_String_Boolean>[] array = new Offset<Record_String_Boolean>[_o.SilentRunTestConfig.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Record_String_Boolean.Pack(builder, _o.SilentRunTestConfig[i]);
			}
			silentRunTestConfigOffset = CreateSilentRunTestConfigVector(builder, array);
		}
		VectorOffset autoRunTestConfigOffset = default;
		if (_o.AutoRunTestConfig != null)
		{
			Offset<Record_String_Boolean>[] array2 = new Offset<Record_String_Boolean>[_o.AutoRunTestConfig.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = Record_String_Boolean.Pack(builder, _o.AutoRunTestConfig[j]);
			}
			autoRunTestConfigOffset = CreateAutoRunTestConfigVector(builder, array2);
		}
		StringOffset akiBasePathOffset = ((_o.AkiBasePath == null) ? default(StringOffset) : builder.CreateString(_o.AkiBasePath));
		StringOffset externalJsonEditorOffset = ((_o.ExternalJsonEditor == null) ? default(StringOffset) : builder.CreateString(_o.ExternalJsonEditor));
		return CreateIEditorConfig(builder, versionOffset, _o.ShowId, _o.ShowFlowEditorError, lastPlayFlowOffset, csvNameOffset, recentLevelsOffset, recentSubWpMapsOffset, _o.EnableRecentSelectRecord, _o.MaximumDisplayCountInSelector, _o.RecentSelectRecordMode, _o.EnableAutoUpdateFile, _o.IsTransientEntityModeDisable, _o.IsAllowSubmitNotOriginFile, _o.IsAllowSubmitAllWpActor, settingShowInMainEditorOffset, editorStartConfigOffset, indentationDisplaySettingOffset, _o.IsEnableBottomAoiCheck, _o.IsLimitFloatBoxWidth, _o.IsEnableAutoSaveRes, _o.IsAskWhenAutoSaveError, _o.IsLoadActorWhenJumpEntity, _o.IsStayInMainWpWhenNavigateSubWpEntity, _o.EntityActorLoadMode, _o.IsAskWhenLoadActor, _o.ActorLoadCellSize, _o.ParentChildAndActorDepth, _o.ParentChildAndActorLoadedActorTypes, _o.ParentChildAndActorExcludeFolders, _o.ActorDeleteMode, _o.IsAskWhenOpenExcel, silentRunTestConfigOffset, autoRunTestConfigOffset, _o.IsDebugTest, _o.ActionDisabledType, _o.TreeNodeDisabledType, _o.ShowClipboardTipsInStatusBar, _o.IsAllowDragDropArray, _o.ActionHelpClickMode, akiBasePathOffset, externalJsonEditorOffset);
	}
}
