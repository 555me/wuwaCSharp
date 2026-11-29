using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IFlowEditorConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string CsvExportPath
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

	public string CsvImportPath
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PlotRootDir
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsVerbose
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ShowActionFilter
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ShowTextHiddenStatus
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ShowLookAtDebugArrow
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFlowEditorConfig GetRootAsIFlowEditorConfig(ByteBuffer _bb)
	{
		return GetRootAsIFlowEditorConfig(_bb, default);
	}

	public static IFlowEditorConfig GetRootAsIFlowEditorConfig(ByteBuffer _bb, IFlowEditorConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlowEditorConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCsvExportPathBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetCsvExportPathArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetCsvImportPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetCsvImportPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetPlotRootDirBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetPlotRootDirArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IFlowEditorConfig> CreateIFlowEditorConfig(FlatBufferBuilder builder, StringOffset CsvExportPathOffset = default(StringOffset), StringOffset CsvImportPathOffset = default(StringOffset), StringOffset PlotRootDirOffset = default(StringOffset), bool IsVerbose = false, bool ShowActionFilter = false, bool ShowTextHiddenStatus = false, bool ShowLookAtDebugArrow = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddPlotRootDir(builder, PlotRootDirOffset);
		AddCsvImportPath(builder, CsvImportPathOffset);
		AddCsvExportPath(builder, CsvExportPathOffset);
		AddNullMask(builder, NullMask);
		AddShowLookAtDebugArrow(builder, ShowLookAtDebugArrow);
		AddShowTextHiddenStatus(builder, ShowTextHiddenStatus);
		AddShowActionFilter(builder, ShowActionFilter);
		AddIsVerbose(builder, IsVerbose);
		return EndIFlowEditorConfig(builder);
	}

	public static void StartIFlowEditorConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddCsvExportPath(FlatBufferBuilder builder, StringOffset csvExportPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, csvExportPathOffset.Value, 0);
	}

	public static void AddCsvImportPath(FlatBufferBuilder builder, StringOffset csvImportPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, csvImportPathOffset.Value, 0);
	}

	public static void AddPlotRootDir(FlatBufferBuilder builder, StringOffset plotRootDirOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, plotRootDirOffset.Value, 0);
	}

	public static void AddIsVerbose(FlatBufferBuilder builder, bool isVerbose)
	{
		builder.AddBool(3, isVerbose, false);
	}

	public static void AddShowActionFilter(FlatBufferBuilder builder, bool showActionFilter)
	{
		builder.AddBool(4, showActionFilter, false);
	}

	public static void AddShowTextHiddenStatus(FlatBufferBuilder builder, bool showTextHiddenStatus)
	{
		builder.AddBool(5, showTextHiddenStatus, false);
	}

	public static void AddShowLookAtDebugArrow(FlatBufferBuilder builder, bool showLookAtDebugArrow)
	{
		builder.AddBool(6, showLookAtDebugArrow, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IFlowEditorConfig> EndIFlowEditorConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFlowEditorConfig>(builder.EndTable());
	}

	public IFlowEditorConfigT UnPack()
	{
		IFlowEditorConfigT flowEditorConfigT = new IFlowEditorConfigT();
		UnPackTo(flowEditorConfigT);
		return flowEditorConfigT;
	}

	public void UnPackTo(IFlowEditorConfigT _o)
	{
		_o.CsvExportPath = CsvExportPath;
		_o.CsvImportPath = CsvImportPath;
		_o.PlotRootDir = PlotRootDir;
		_o.IsVerbose = IsVerbose;
		_o.ShowActionFilter = ShowActionFilter;
		_o.ShowTextHiddenStatus = ShowTextHiddenStatus;
		_o.ShowLookAtDebugArrow = ShowLookAtDebugArrow;
		_o.NullMask = NullMask;
	}

	public static Offset<IFlowEditorConfig> Pack(FlatBufferBuilder builder, IFlowEditorConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset csvExportPathOffset = ((_o.CsvExportPath == null) ? default(StringOffset) : builder.CreateString(_o.CsvExportPath));
		StringOffset csvImportPathOffset = ((_o.CsvImportPath == null) ? default(StringOffset) : builder.CreateString(_o.CsvImportPath));
		StringOffset plotRootDirOffset = ((_o.PlotRootDir == null) ? default(StringOffset) : builder.CreateString(_o.PlotRootDir));
		return CreateIFlowEditorConfig(builder, csvExportPathOffset, csvImportPathOffset, plotRootDirOffset, _o.IsVerbose, _o.ShowActionFilter, _o.ShowTextHiddenStatus, _o.ShowLookAtDebugArrow, _o.NullMask);
	}
}
