using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IStateInfo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string ObjType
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

	public int ChildrenLength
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

	public int ReferenceLength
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

	public int WeakReferenceLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int Id
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string Name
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

	public bool _Folded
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

	public int ActionsLength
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

	public bool KeepBgm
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

	public bool OnlyPlayOnce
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

	public bool KeepInVehicle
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

	public bool AllowMultiReference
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

	public bool IgnoreInPlotHandBook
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

	public bool DontInterruptMatch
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

	public bool IsPreloadFlow
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsClientFlow
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool _ShowImport
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IPosA? PlotPos
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return null;
			}
			return default(IPosA).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IStateProgramSpecialProcessChangeTeamOptimization? ProgramSpecialProcess
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return null;
			}
			return default(IStateProgramSpecialProcessChangeTeamOptimization).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool UseConditionalText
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

	public int _SelectedIndexesLength
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ushort NullMask
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IStateInfo GetRootAsIStateInfo(ByteBuffer _bb)
	{
		return GetRootAsIStateInfo(_bb, default);
	}

	public static IStateInfo GetRootAsIStateInfo(ByteBuffer _bb, IStateInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStateInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetObjTypeBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetObjTypeArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public string Children(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string Reference(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string WeakReference(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public IActionInfo? Actions(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int _SelectedIndexes(int j)
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> Get_SelectedIndexesBytes()
	{
		return __p.__vector_as_span<int>(44, 4);
	}

	public int[] Get_SelectedIndexesArray()
	{
		return __p.__vector_as_array<int>(44);
	}

	public static Offset<IStateInfo> CreateIStateInfo(FlatBufferBuilder builder, StringOffset ObjTypeOffset = default(StringOffset), VectorOffset ChildrenOffset = default(VectorOffset), VectorOffset ReferenceOffset = default(VectorOffset), VectorOffset WeakReferenceOffset = default(VectorOffset), int Id = 0, StringOffset NameOffset = default(StringOffset), bool _folded = false, VectorOffset ActionsOffset = default(VectorOffset), bool KeepBgm = false, bool OnlyPlayOnce = false, bool KeepInVehicle = false, bool AllowMultiReference = false, bool IgnoreInPlotHandBook = false, bool DontInterruptMatch = false, bool IsPreloadFlow = false, bool IsClientFlow = false, bool _showImport = false, Offset<IPosA> PlotPosOffset = default(Offset<IPosA>), Offset<IStateProgramSpecialProcessChangeTeamOptimization> ProgramSpecialProcessOffset = default(Offset<IStateProgramSpecialProcessChangeTeamOptimization>), bool UseConditionalText = false, VectorOffset _SelectedIndexesOffset = default(VectorOffset), ushort NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(22);
		Add_SelectedIndexes(builder, _SelectedIndexesOffset);
		AddProgramSpecialProcess(builder, ProgramSpecialProcessOffset);
		AddPlotPos(builder, PlotPosOffset);
		AddActions(builder, ActionsOffset);
		AddName(builder, NameOffset);
		AddId(builder, Id);
		AddWeakReference(builder, WeakReferenceOffset);
		AddReference(builder, ReferenceOffset);
		AddChildren(builder, ChildrenOffset);
		AddObjType(builder, ObjTypeOffset);
		AddNullMask(builder, NullMask);
		AddUseConditionalText(builder, UseConditionalText);
		Add_ShowImport(builder, _showImport);
		AddIsClientFlow(builder, IsClientFlow);
		AddIsPreloadFlow(builder, IsPreloadFlow);
		AddDontInterruptMatch(builder, DontInterruptMatch);
		AddIgnoreInPlotHandBook(builder, IgnoreInPlotHandBook);
		AddAllowMultiReference(builder, AllowMultiReference);
		AddKeepInVehicle(builder, KeepInVehicle);
		AddOnlyPlayOnce(builder, OnlyPlayOnce);
		AddKeepBgm(builder, KeepBgm);
		Add_Folded(builder, _folded);
		return EndIStateInfo(builder);
	}

	public static void StartIStateInfo(FlatBufferBuilder builder)
	{
		builder.StartTable(22);
	}

	public static void AddObjType(FlatBufferBuilder builder, StringOffset objTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, objTypeOffset.Value, 0);
	}

	public static void AddChildren(FlatBufferBuilder builder, VectorOffset childrenOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, childrenOffset.Value, 0);
	}

	public static VectorOffset CreateChildrenVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartChildrenVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddReference(FlatBufferBuilder builder, VectorOffset referenceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, referenceOffset.Value, 0);
	}

	public static VectorOffset CreateReferenceVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateReferenceVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateReferenceVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateReferenceVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartReferenceVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddWeakReference(FlatBufferBuilder builder, VectorOffset weakReferenceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, weakReferenceOffset.Value, 0);
	}

	public static VectorOffset CreateWeakReferenceVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateWeakReferenceVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateWeakReferenceVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateWeakReferenceVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartWeakReferenceVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(4, id, 0);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, nameOffset.Value, 0);
	}

	public static void Add_Folded(FlatBufferBuilder builder, bool _Folded)
	{
		builder.AddBool(6, _Folded, false);
	}

	public static void AddActions(FlatBufferBuilder builder, VectorOffset actionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, actionsOffset.Value, 0);
	}

	public static VectorOffset CreateActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddKeepBgm(FlatBufferBuilder builder, bool keepBgm)
	{
		builder.AddBool(8, keepBgm, false);
	}

	public static void AddOnlyPlayOnce(FlatBufferBuilder builder, bool onlyPlayOnce)
	{
		builder.AddBool(9, onlyPlayOnce, false);
	}

	public static void AddKeepInVehicle(FlatBufferBuilder builder, bool keepInVehicle)
	{
		builder.AddBool(10, keepInVehicle, false);
	}

	public static void AddAllowMultiReference(FlatBufferBuilder builder, bool allowMultiReference)
	{
		builder.AddBool(11, allowMultiReference, false);
	}

	public static void AddIgnoreInPlotHandBook(FlatBufferBuilder builder, bool ignoreInPlotHandBook)
	{
		builder.AddBool(12, ignoreInPlotHandBook, false);
	}

	public static void AddDontInterruptMatch(FlatBufferBuilder builder, bool dontInterruptMatch)
	{
		builder.AddBool(13, dontInterruptMatch, false);
	}

	public static void AddIsPreloadFlow(FlatBufferBuilder builder, bool isPreloadFlow)
	{
		builder.AddBool(14, isPreloadFlow, false);
	}

	public static void AddIsClientFlow(FlatBufferBuilder builder, bool isClientFlow)
	{
		builder.AddBool(15, isClientFlow, false);
	}

	public static void Add_ShowImport(FlatBufferBuilder builder, bool _ShowImport)
	{
		builder.AddBool(16, _ShowImport, false);
	}

	public static void AddPlotPos(FlatBufferBuilder builder, Offset<IPosA> plotPosOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(17, plotPosOffset.Value, 0);
	}

	public static void AddProgramSpecialProcess(FlatBufferBuilder builder, Offset<IStateProgramSpecialProcessChangeTeamOptimization> programSpecialProcessOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(18, programSpecialProcessOffset.Value, 0);
	}

	public static void AddUseConditionalText(FlatBufferBuilder builder, bool useConditionalText)
	{
		builder.AddBool(19, useConditionalText, false);
	}

	public static void Add_SelectedIndexes(FlatBufferBuilder builder, VectorOffset _SelectedIndexesOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(20, _SelectedIndexesOffset.Value, 0);
	}

	public static VectorOffset Create_SelectedIndexesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset Create_SelectedIndexesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset Create_SelectedIndexesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset Create_SelectedIndexesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void Start_SelectedIndexesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, ushort nullMask)
	{
		builder.AddUshort(21, nullMask, (ushort)0);
	}

	public static Offset<IStateInfo> EndIStateInfo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStateInfo>(builder.EndTable());
	}

	public IStateInfoT UnPack()
	{
		IStateInfoT stateInfoT = new IStateInfoT();
		UnPackTo(stateInfoT);
		return stateInfoT;
	}

	public void UnPackTo(IStateInfoT _o)
	{
		_o.ObjType = ObjType;
		_o.Children = new List<string>();
		for (int i = 0; i < ChildrenLength; i++)
		{
			_o.Children.Add(Children(i));
		}
		_o.Reference = new List<string>();
		for (int j = 0; j < ReferenceLength; j++)
		{
			_o.Reference.Add(Reference(j));
		}
		_o.WeakReference = new List<string>();
		for (int k = 0; k < WeakReferenceLength; k++)
		{
			_o.WeakReference.Add(WeakReference(k));
		}
		_o.Id = Id;
		_o.Name = Name;
		_o._Folded = _Folded;
		_o.Actions = new List<IActionInfoT>();
		for (int l = 0; l < ActionsLength; l++)
		{
			_o.Actions.Add(Actions(l).HasValue ? Actions(l).Value.UnPack() : null);
		}
		_o.KeepBgm = KeepBgm;
		_o.OnlyPlayOnce = OnlyPlayOnce;
		_o.KeepInVehicle = KeepInVehicle;
		_o.AllowMultiReference = AllowMultiReference;
		_o.IgnoreInPlotHandBook = IgnoreInPlotHandBook;
		_o.DontInterruptMatch = DontInterruptMatch;
		_o.IsPreloadFlow = IsPreloadFlow;
		_o.IsClientFlow = IsClientFlow;
		_o._ShowImport = _ShowImport;
		_o.PlotPos = (PlotPos.HasValue ? PlotPos.Value.UnPack() : null);
		_o.ProgramSpecialProcess = (ProgramSpecialProcess.HasValue ? ProgramSpecialProcess.Value.UnPack() : null);
		_o.UseConditionalText = UseConditionalText;
		_o._SelectedIndexes = new List<int>();
		for (int m = 0; m < _SelectedIndexesLength; m++)
		{
			_o._SelectedIndexes.Add(_SelectedIndexes(m));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IStateInfo> Pack(FlatBufferBuilder builder, IStateInfoT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset objTypeOffset = ((_o.ObjType == null) ? default(StringOffset) : builder.CreateString(_o.ObjType));
		VectorOffset childrenOffset = default;
		if (_o.Children != null)
		{
			StringOffset[] array = new StringOffset[_o.Children.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.Children[i]);
			}
			childrenOffset = CreateChildrenVector(builder, array);
		}
		VectorOffset referenceOffset = default;
		if (_o.Reference != null)
		{
			StringOffset[] array2 = new StringOffset[_o.Reference.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = builder.CreateString(_o.Reference[j]);
			}
			referenceOffset = CreateReferenceVector(builder, array2);
		}
		VectorOffset weakReferenceOffset = default;
		if (_o.WeakReference != null)
		{
			StringOffset[] array3 = new StringOffset[_o.WeakReference.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = builder.CreateString(_o.WeakReference[k]);
			}
			weakReferenceOffset = CreateWeakReferenceVector(builder, array3);
		}
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		VectorOffset actionsOffset = default;
		if (_o.Actions != null)
		{
			Offset<IActionInfo>[] array4 = new Offset<IActionInfo>[_o.Actions.Count];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = IActionInfo.Pack(builder, _o.Actions[l]);
			}
			actionsOffset = CreateActionsVector(builder, array4);
		}
		Offset<IPosA> plotPosOffset = ((_o.PlotPos == null) ? default(Offset<IPosA>) : IPosA.Pack(builder, _o.PlotPos));
		Offset<IStateProgramSpecialProcessChangeTeamOptimization> programSpecialProcessOffset = ((_o.ProgramSpecialProcess == null) ? default(Offset<IStateProgramSpecialProcessChangeTeamOptimization>) : IStateProgramSpecialProcessChangeTeamOptimization.Pack(builder, _o.ProgramSpecialProcess));
		VectorOffset selectedIndexesOffset = default;
		if (_o._SelectedIndexes != null)
		{
			int[] data = _o._SelectedIndexes.ToArray();
			selectedIndexesOffset = Create_SelectedIndexesVector(builder, data);
		}
		return CreateIStateInfo(builder, objTypeOffset, childrenOffset, referenceOffset, weakReferenceOffset, _o.Id, nameOffset, _o._Folded, actionsOffset, _o.KeepBgm, _o.OnlyPlayOnce, _o.KeepInVehicle, _o.AllowMultiReference, _o.IgnoreInPlotHandBook, _o.DontInterruptMatch, _o.IsPreloadFlow, _o.IsClientFlow, _o._ShowImport, plotPosOffset, programSpecialProcessOffset, _o.UseConditionalText, selectedIndexesOffset, _o.NullMask);
	}
}
