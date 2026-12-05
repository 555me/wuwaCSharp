using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFlowListInfo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TextsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FlowsLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int _SelectedFlowId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int _MultiSelectedNodesLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string _FilterText
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string _HighlightText
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int _FilterActionsLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int _HighlightActionsLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string _FilterEntityIdText
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string _HighlightEntityIdText
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int _HighlightDataPathsLength
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string _FocusDataPath
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(30);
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

	public static IFlowListInfo GetRootAsIFlowListInfo(ByteBuffer _bb)
	{
		return GetRootAsIFlowListInfo(_bb, default);
	}

	public static IFlowListInfo GetRootAsIFlowListInfo(ByteBuffer _bb, IFlowListInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlowListInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Record_Int_IFlowTextConfig? Texts(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(Record_Int_IFlowTextConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IFlowInfo? Flows(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IFlowInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IFlowSelectedNode? _MultiSelectedNodes(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IFlowSelectedNode).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> Get_FilterTextBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] Get_FilterTextArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public Span<byte> Get_HighlightTextBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] Get_HighlightTextArray()
	{
		return __p.__vector_as_array<byte>(16);
	}

	public EAction _FilterActions(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return EAction.Undefined;
		}
		return (EAction)__p.bb.GetUshort(__p.__vector(num) + j * 2);
	}

	public Span<EAction> Get_FilterActionsBytes()
	{
		return __p.__vector_as_span<EAction>(18, 2);
	}

	public EAction[] Get_FilterActionsArray()
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		EAction[] array = new EAction[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (EAction)__p.bb.GetUshort(num2 + i * 2);
		}
		return array;
	}

	public EAction _HighlightActions(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return EAction.Undefined;
		}
		return (EAction)__p.bb.GetUshort(__p.__vector(num) + j * 2);
	}

	public Span<EAction> Get_HighlightActionsBytes()
	{
		return __p.__vector_as_span<EAction>(20, 2);
	}

	public EAction[] Get_HighlightActionsArray()
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		EAction[] array = new EAction[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (EAction)__p.bb.GetUshort(num2 + i * 2);
		}
		return array;
	}

	public Span<byte> Get_FilterEntityIdTextBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] Get_FilterEntityIdTextArray()
	{
		return __p.__vector_as_array<byte>(22);
	}

	public Span<byte> Get_HighlightEntityIdTextBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] Get_HighlightEntityIdTextArray()
	{
		return __p.__vector_as_array<byte>(24);
	}

	public string _HighlightDataPaths(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> Get_FocusDataPathBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] Get_FocusDataPathArray()
	{
		return __p.__vector_as_array<byte>(28);
	}

	public static Offset<IFlowListInfo> CreateIFlowListInfo(FlatBufferBuilder builder, int Id = 0, VectorOffset TextsOffset = default(VectorOffset), VectorOffset FlowsOffset = default(VectorOffset), int _selectedFlowId = 0, VectorOffset _multiSelectedNodesOffset = default(VectorOffset), StringOffset _filterTextOffset = default(StringOffset), StringOffset _highlightTextOffset = default(StringOffset), VectorOffset _filterActionsOffset = default(VectorOffset), VectorOffset _highlightActionsOffset = default(VectorOffset), StringOffset _filterEntityIdTextOffset = default(StringOffset), StringOffset _highlightEntityIdTextOffset = default(StringOffset), VectorOffset _highlightDataPathsOffset = default(VectorOffset), StringOffset _focusDataPathOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(14);
		Add_FocusDataPath(builder, _focusDataPathOffset);
		Add_HighlightDataPaths(builder, _highlightDataPathsOffset);
		Add_HighlightEntityIdText(builder, _highlightEntityIdTextOffset);
		Add_FilterEntityIdText(builder, _filterEntityIdTextOffset);
		Add_HighlightActions(builder, _highlightActionsOffset);
		Add_FilterActions(builder, _filterActionsOffset);
		Add_HighlightText(builder, _highlightTextOffset);
		Add_FilterText(builder, _filterTextOffset);
		Add_MultiSelectedNodes(builder, _multiSelectedNodesOffset);
		Add_SelectedFlowId(builder, _selectedFlowId);
		AddFlows(builder, FlowsOffset);
		AddTexts(builder, TextsOffset);
		AddId(builder, Id);
		AddNullMask(builder, NullMask);
		return EndIFlowListInfo(builder);
	}

	public static void StartIFlowListInfo(FlatBufferBuilder builder)
	{
		builder.StartTable(14);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddTexts(FlatBufferBuilder builder, VectorOffset textsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, textsOffset.Value, 0);
	}

	public static VectorOffset CreateTextsVector(FlatBufferBuilder builder, Offset<Record_Int_IFlowTextConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTextsVectorBlock(FlatBufferBuilder builder, Offset<Record_Int_IFlowTextConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<Record_Int_IFlowTextConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTextsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<Record_Int_IFlowTextConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<Record_Int_IFlowTextConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTextsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<Record_Int_IFlowTextConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTextsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddFlows(FlatBufferBuilder builder, VectorOffset flowsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, flowsOffset.Value, 0);
	}

	public static VectorOffset CreateFlowsVector(FlatBufferBuilder builder, Offset<IFlowInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFlowsVectorBlock(FlatBufferBuilder builder, Offset<IFlowInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IFlowInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFlowsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IFlowInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IFlowInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFlowsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IFlowInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFlowsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void Add_SelectedFlowId(FlatBufferBuilder builder, int _SelectedFlowId)
	{
		builder.AddInt(3, _SelectedFlowId, 0);
	}

	public static void Add_MultiSelectedNodes(FlatBufferBuilder builder, VectorOffset _MultiSelectedNodesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, _MultiSelectedNodesOffset.Value, 0);
	}

	public static VectorOffset Create_MultiSelectedNodesVector(FlatBufferBuilder builder, Offset<IFlowSelectedNode>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset Create_MultiSelectedNodesVectorBlock(FlatBufferBuilder builder, Offset<IFlowSelectedNode>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IFlowSelectedNode>>(data);
		return builder.EndVector();
	}

	public static VectorOffset Create_MultiSelectedNodesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IFlowSelectedNode>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IFlowSelectedNode>>(data);
		return builder.EndVector();
	}

	public static VectorOffset Create_MultiSelectedNodesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IFlowSelectedNode>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void Start_MultiSelectedNodesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void Add_FilterText(FlatBufferBuilder builder, StringOffset _FilterTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, _FilterTextOffset.Value, 0);
	}

	public static void Add_HighlightText(FlatBufferBuilder builder, StringOffset _HighlightTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, _HighlightTextOffset.Value, 0);
	}

	public static void Add_FilterActions(FlatBufferBuilder builder, VectorOffset _FilterActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, _FilterActionsOffset.Value, 0);
	}

	public static VectorOffset Create_FilterActionsVector(FlatBufferBuilder builder, EAction[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(2, data.Length, 2);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddUshort((ushort)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset Create_FilterActionsVectorBlock(FlatBufferBuilder builder, EAction[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(2, data.Length, 2);
		builder.Add<EAction>(data);
		return builder.EndVector();
	}

	public static VectorOffset Create_FilterActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<EAction> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(2, data.Count, 2);
		builder.Add<EAction>(data);
		return builder.EndVector();
	}

	public static VectorOffset Create_FilterActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<EAction>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void Start_FilterActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(2, numElems, 2);
	}

	public static void Add_HighlightActions(FlatBufferBuilder builder, VectorOffset _HighlightActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, _HighlightActionsOffset.Value, 0);
	}

	public static VectorOffset Create_HighlightActionsVector(FlatBufferBuilder builder, EAction[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(2, data.Length, 2);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddUshort((ushort)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset Create_HighlightActionsVectorBlock(FlatBufferBuilder builder, EAction[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(2, data.Length, 2);
		builder.Add<EAction>(data);
		return builder.EndVector();
	}

	public static VectorOffset Create_HighlightActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<EAction> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(2, data.Count, 2);
		builder.Add<EAction>(data);
		return builder.EndVector();
	}

	public static VectorOffset Create_HighlightActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<EAction>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void Start_HighlightActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(2, numElems, 2);
	}

	public static void Add_FilterEntityIdText(FlatBufferBuilder builder, StringOffset _FilterEntityIdTextOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, _FilterEntityIdTextOffset.Value, 0);
	}

	public static void Add_HighlightEntityIdText(FlatBufferBuilder builder, StringOffset _HighlightEntityIdTextOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, _HighlightEntityIdTextOffset.Value, 0);
	}

	public static void Add_HighlightDataPaths(FlatBufferBuilder builder, VectorOffset _HighlightDataPathsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(11, _HighlightDataPathsOffset.Value, 0);
	}

	public static VectorOffset Create_HighlightDataPathsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset Create_HighlightDataPathsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset Create_HighlightDataPathsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset Create_HighlightDataPathsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void Start_HighlightDataPathsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void Add_FocusDataPath(FlatBufferBuilder builder, StringOffset _FocusDataPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(12, _FocusDataPathOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(13, nullMask, (byte)0);
	}

	public static Offset<IFlowListInfo> EndIFlowListInfo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFlowListInfo>(builder.EndTable());
	}

	public IFlowListInfoT UnPack()
	{
		IFlowListInfoT flowListInfoT = new IFlowListInfoT();
		UnPackTo(flowListInfoT);
		return flowListInfoT;
	}

	public void UnPackTo(IFlowListInfoT _o)
	{
		_o.Id = Id;
		_o.Texts = new List<Record_Int_IFlowTextConfigT>();
		for (int i = 0; i < TextsLength; i++)
		{
			_o.Texts.Add(Texts(i).HasValue ? Texts(i).Value.UnPack() : null);
		}
		_o.Flows = new List<IFlowInfoT>();
		for (int j = 0; j < FlowsLength; j++)
		{
			_o.Flows.Add(Flows(j).HasValue ? Flows(j).Value.UnPack() : null);
		}
		_o._SelectedFlowId = _SelectedFlowId;
		_o._MultiSelectedNodes = new List<IFlowSelectedNodeT>();
		for (int k = 0; k < _MultiSelectedNodesLength; k++)
		{
			_o._MultiSelectedNodes.Add(_MultiSelectedNodes(k).HasValue ? _MultiSelectedNodes(k).Value.UnPack() : null);
		}
		_o._FilterText = _FilterText;
		_o._HighlightText = _HighlightText;
		_o._FilterActions = new List<EAction>();
		for (int l = 0; l < _FilterActionsLength; l++)
		{
			_o._FilterActions.Add(_FilterActions(l));
		}
		_o._HighlightActions = new List<EAction>();
		for (int m = 0; m < _HighlightActionsLength; m++)
		{
			_o._HighlightActions.Add(_HighlightActions(m));
		}
		_o._FilterEntityIdText = _FilterEntityIdText;
		_o._HighlightEntityIdText = _HighlightEntityIdText;
		_o._HighlightDataPaths = new List<string>();
		for (int n = 0; n < _HighlightDataPathsLength; n++)
		{
			_o._HighlightDataPaths.Add(_HighlightDataPaths(n));
		}
		_o._FocusDataPath = _FocusDataPath;
		_o.NullMask = NullMask;
	}

	public static Offset<IFlowListInfo> Pack(FlatBufferBuilder builder, IFlowListInfoT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset textsOffset = default;
		if (_o.Texts != null)
		{
			Offset<Record_Int_IFlowTextConfig>[] array = new Offset<Record_Int_IFlowTextConfig>[_o.Texts.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Record_Int_IFlowTextConfig.Pack(builder, _o.Texts[i]);
			}
			textsOffset = CreateTextsVector(builder, array);
		}
		VectorOffset flowsOffset = default;
		if (_o.Flows != null)
		{
			Offset<IFlowInfo>[] array2 = new Offset<IFlowInfo>[_o.Flows.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IFlowInfo.Pack(builder, _o.Flows[j]);
			}
			flowsOffset = CreateFlowsVector(builder, array2);
		}
		VectorOffset multiSelectedNodesOffset = default;
		if (_o._MultiSelectedNodes != null)
		{
			Offset<IFlowSelectedNode>[] array3 = new Offset<IFlowSelectedNode>[_o._MultiSelectedNodes.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = IFlowSelectedNode.Pack(builder, _o._MultiSelectedNodes[k]);
			}
			multiSelectedNodesOffset = Create_MultiSelectedNodesVector(builder, array3);
		}
		StringOffset filterTextOffset = ((_o._FilterText == null) ? default(StringOffset) : builder.CreateString(_o._FilterText));
		StringOffset highlightTextOffset = ((_o._HighlightText == null) ? default(StringOffset) : builder.CreateString(_o._HighlightText));
		VectorOffset filterActionsOffset = default;
		if (_o._FilterActions != null)
		{
			EAction[] data = _o._FilterActions.ToArray();
			filterActionsOffset = Create_FilterActionsVector(builder, data);
		}
		VectorOffset highlightActionsOffset = default;
		if (_o._HighlightActions != null)
		{
			EAction[] data2 = _o._HighlightActions.ToArray();
			highlightActionsOffset = Create_HighlightActionsVector(builder, data2);
		}
		StringOffset filterEntityIdTextOffset = ((_o._FilterEntityIdText == null) ? default(StringOffset) : builder.CreateString(_o._FilterEntityIdText));
		StringOffset highlightEntityIdTextOffset = ((_o._HighlightEntityIdText == null) ? default(StringOffset) : builder.CreateString(_o._HighlightEntityIdText));
		VectorOffset highlightDataPathsOffset = default;
		if (_o._HighlightDataPaths != null)
		{
			StringOffset[] array4 = new StringOffset[_o._HighlightDataPaths.Count];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = builder.CreateString(_o._HighlightDataPaths[l]);
			}
			highlightDataPathsOffset = Create_HighlightDataPathsVector(builder, array4);
		}
		StringOffset focusDataPathOffset = ((_o._FocusDataPath == null) ? default(StringOffset) : builder.CreateString(_o._FocusDataPath));
		return CreateIFlowListInfo(builder, _o.Id, textsOffset, flowsOffset, _o._SelectedFlowId, multiSelectedNodesOffset, filterTextOffset, highlightTextOffset, filterActionsOffset, highlightActionsOffset, filterEntityIdTextOffset, highlightEntityIdTextOffset, highlightDataPathsOffset, focusDataPathOffset, _o.NullMask);
	}
}
