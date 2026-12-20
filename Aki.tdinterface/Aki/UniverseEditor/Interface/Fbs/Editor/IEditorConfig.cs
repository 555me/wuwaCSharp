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

	public int RecentLevels(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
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
}
