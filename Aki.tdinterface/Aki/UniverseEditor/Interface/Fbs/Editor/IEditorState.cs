using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IEditorState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsNewJsonNameMode
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public long LastWorkSpaceCheckTimestamp
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0L;
			}
			return __p.bb.GetLong(num + __p.bb_pos);
		}
	}

	public bool IsLoadingArchive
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

	public bool IsEnableBreakPoint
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

	public string PlannedBranch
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

	public int AutoCaptureTreeLength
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

	public bool IsShowIndividualOwner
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

	public bool IsEnableFlowEditorTreeView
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

	public bool HideMachineNotRegistedTip
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsDefaultAddPlotConfig
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IEditorRestartInfo? EditorRestartInfo
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(IEditorRestartInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEditorState GetRootAsIEditorState(ByteBuffer _bb)
	{
		return GetRootAsIEditorState(_bb, default);
	}

	public static IEditorState GetRootAsIEditorState(ByteBuffer _bb, IEditorState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEditorState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPlannedBranchBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetPlannedBranchArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public string AutoCaptureTree(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<IEditorState> CreateIEditorState(FlatBufferBuilder builder, bool IsNewJsonNameMode = false, long LastWorkSpaceCheckTimestamp = 0L, bool IsLoadingArchive = false, bool IsEnableBreakPoint = false, StringOffset PlannedBranchOffset = default(StringOffset), VectorOffset AutoCaptureTreeOffset = default(VectorOffset), bool IsShowIndividualOwner = false, bool IsEnableFlowEditorTreeView = false, bool HideMachineNotRegistedTip = false, bool IsDefaultAddPlotConfig = false, Offset<IEditorRestartInfo> EditorRestartInfoOffset = default(Offset<IEditorRestartInfo>))
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(11);
		AddLastWorkSpaceCheckTimestamp(builder, LastWorkSpaceCheckTimestamp);
		AddEditorRestartInfo(builder, EditorRestartInfoOffset);
		AddAutoCaptureTree(builder, AutoCaptureTreeOffset);
		AddPlannedBranch(builder, PlannedBranchOffset);
		AddIsDefaultAddPlotConfig(builder, IsDefaultAddPlotConfig);
		AddHideMachineNotRegistedTip(builder, HideMachineNotRegistedTip);
		AddIsEnableFlowEditorTreeView(builder, IsEnableFlowEditorTreeView);
		AddIsShowIndividualOwner(builder, IsShowIndividualOwner);
		AddIsEnableBreakPoint(builder, IsEnableBreakPoint);
		AddIsLoadingArchive(builder, IsLoadingArchive);
		AddIsNewJsonNameMode(builder, IsNewJsonNameMode);
		return EndIEditorState(builder);
	}

	public static void StartIEditorState(FlatBufferBuilder builder)
	{
		builder.StartTable(11);
	}

	public static void AddIsNewJsonNameMode(FlatBufferBuilder builder, bool isNewJsonNameMode)
	{
		builder.AddBool(0, isNewJsonNameMode, false);
	}

	public static void AddLastWorkSpaceCheckTimestamp(FlatBufferBuilder builder, long lastWorkSpaceCheckTimestamp)
	{
		builder.AddLong(1, lastWorkSpaceCheckTimestamp, 0L);
	}

	public static void AddIsLoadingArchive(FlatBufferBuilder builder, bool isLoadingArchive)
	{
		builder.AddBool(2, isLoadingArchive, false);
	}

	public static void AddIsEnableBreakPoint(FlatBufferBuilder builder, bool isEnableBreakPoint)
	{
		builder.AddBool(3, isEnableBreakPoint, false);
	}

	public static void AddPlannedBranch(FlatBufferBuilder builder, StringOffset plannedBranchOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, plannedBranchOffset.Value, 0);
	}

	public static void AddAutoCaptureTree(FlatBufferBuilder builder, VectorOffset autoCaptureTreeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, autoCaptureTreeOffset.Value, 0);
	}

	public static VectorOffset CreateAutoCaptureTreeVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAutoCaptureTreeVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAutoCaptureTreeVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAutoCaptureTreeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAutoCaptureTreeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIsShowIndividualOwner(FlatBufferBuilder builder, bool isShowIndividualOwner)
	{
		builder.AddBool(6, isShowIndividualOwner, false);
	}

	public static void AddIsEnableFlowEditorTreeView(FlatBufferBuilder builder, bool isEnableFlowEditorTreeView)
	{
		builder.AddBool(7, isEnableFlowEditorTreeView, false);
	}

	public static void AddHideMachineNotRegistedTip(FlatBufferBuilder builder, bool hideMachineNotRegistedTip)
	{
		builder.AddBool(8, hideMachineNotRegistedTip, false);
	}

	public static void AddIsDefaultAddPlotConfig(FlatBufferBuilder builder, bool isDefaultAddPlotConfig)
	{
		builder.AddBool(9, isDefaultAddPlotConfig, false);
	}

	public static void AddEditorRestartInfo(FlatBufferBuilder builder, Offset<IEditorRestartInfo> editorRestartInfoOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, editorRestartInfoOffset.Value, 0);
	}

	public static Offset<IEditorState> EndIEditorState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEditorState>(builder.EndTable());
	}

	public IEditorStateT UnPack()
	{
		IEditorStateT editorStateT = new IEditorStateT();
		UnPackTo(editorStateT);
		return editorStateT;
	}

	public void UnPackTo(IEditorStateT _o)
	{
		_o.IsNewJsonNameMode = IsNewJsonNameMode;
		_o.LastWorkSpaceCheckTimestamp = LastWorkSpaceCheckTimestamp;
		_o.IsLoadingArchive = IsLoadingArchive;
		_o.IsEnableBreakPoint = IsEnableBreakPoint;
		_o.PlannedBranch = PlannedBranch;
		_o.AutoCaptureTree = new List<string>();
		for (int i = 0; i < AutoCaptureTreeLength; i++)
		{
			_o.AutoCaptureTree.Add(AutoCaptureTree(i));
		}
		_o.IsShowIndividualOwner = IsShowIndividualOwner;
		_o.IsEnableFlowEditorTreeView = IsEnableFlowEditorTreeView;
		_o.HideMachineNotRegistedTip = HideMachineNotRegistedTip;
		_o.IsDefaultAddPlotConfig = IsDefaultAddPlotConfig;
		_o.EditorRestartInfo = (EditorRestartInfo.HasValue ? EditorRestartInfo.Value.UnPack() : null);
	}

	public static Offset<IEditorState> Pack(FlatBufferBuilder builder, IEditorStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset plannedBranchOffset = ((_o.PlannedBranch == null) ? default(StringOffset) : builder.CreateString(_o.PlannedBranch));
		VectorOffset autoCaptureTreeOffset = default;
		if (_o.AutoCaptureTree != null)
		{
			StringOffset[] array = new StringOffset[_o.AutoCaptureTree.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.AutoCaptureTree[i]);
			}
			autoCaptureTreeOffset = CreateAutoCaptureTreeVector(builder, array);
		}
		Offset<IEditorRestartInfo> editorRestartInfoOffset = ((_o.EditorRestartInfo == null) ? default(Offset<IEditorRestartInfo>) : IEditorRestartInfo.Pack(builder, _o.EditorRestartInfo));
		return CreateIEditorState(builder, _o.IsNewJsonNameMode, _o.LastWorkSpaceCheckTimestamp, _o.IsLoadingArchive, _o.IsEnableBreakPoint, plannedBranchOffset, autoCaptureTreeOffset, _o.IsShowIndividualOwner, _o.IsEnableFlowEditorTreeView, _o.HideMachineNotRegistedTip, _o.IsDefaultAddPlotConfig, editorRestartInfoOffset);
	}
}
