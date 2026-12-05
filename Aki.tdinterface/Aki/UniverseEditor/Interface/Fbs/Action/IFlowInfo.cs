using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFlowInfo : IFlatbufferObject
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

	public int DungeonId
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool _Folded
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

	public int _SelectedStateId
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int _SelectedStateIdsLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public TVarContext VarContextType
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return TVarContext.NONE;
			}
			return (TVarContext)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int StatesLength
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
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

	public static IFlowInfo GetRootAsIFlowInfo(ByteBuffer _bb)
	{
		return GetRootAsIFlowInfo(_bb, default);
	}

	public static IFlowInfo GetRootAsIFlowInfo(ByteBuffer _bb, IFlowInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlowInfo __assign(int _i, ByteBuffer _bb)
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

	public int _SelectedStateIds(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> Get_SelectedStateIdsBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] Get_SelectedStateIdsArray()
	{
		return __p.__vector_as_array<int>(22);
	}

	public TTable? VarContext<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBehaviorTreeFragmentContext VarContextAsIBehaviorTreeFragmentContext()
	{
		return this.VarContext<IBehaviorTreeFragmentContext>().Value;
	}

	public ICommonBtContext VarContextAsICommonBtContext()
	{
		return this.VarContext<ICommonBtContext>().Value;
	}

	public IEntityTemplateContext VarContextAsIEntityTemplateContext()
	{
		return this.VarContext<IEntityTemplateContext>().Value;
	}

	public IEntityVarContext VarContextAsIEntityVarContext()
	{
		return this.VarContext<IEntityVarContext>().Value;
	}

	public ILevelPlayVarContext VarContextAsILevelPlayVarContext()
	{
		return this.VarContext<ILevelPlayVarContext>().Value;
	}

	public IQuestVarContext VarContextAsIQuestVarContext()
	{
		return this.VarContext<IQuestVarContext>().Value;
	}

	public IStateInfo? States(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return default(IStateInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IFlowInfo> CreateIFlowInfo(FlatBufferBuilder builder, StringOffset ObjTypeOffset = default(StringOffset), VectorOffset ChildrenOffset = default(VectorOffset), VectorOffset ReferenceOffset = default(VectorOffset), VectorOffset WeakReferenceOffset = default(VectorOffset), int Id = 0, StringOffset NameOffset = default(StringOffset), int DungeonId = 0, bool _folded = false, int _selectedStateId = 0, VectorOffset _selectedStateIdsOffset = default(VectorOffset), TVarContext VarContext_type = TVarContext.NONE, int VarContextOffset = 0, VectorOffset StatesOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(14);
		AddStates(builder, StatesOffset);
		AddVarContext(builder, VarContextOffset);
		Add_SelectedStateIds(builder, _selectedStateIdsOffset);
		Add_SelectedStateId(builder, _selectedStateId);
		AddDungeonId(builder, DungeonId);
		AddName(builder, NameOffset);
		AddId(builder, Id);
		AddWeakReference(builder, WeakReferenceOffset);
		AddReference(builder, ReferenceOffset);
		AddChildren(builder, ChildrenOffset);
		AddObjType(builder, ObjTypeOffset);
		AddNullMask(builder, NullMask);
		AddVarContextType(builder, VarContext_type);
		Add_Folded(builder, _folded);
		return EndIFlowInfo(builder);
	}

	public static void StartIFlowInfo(FlatBufferBuilder builder)
	{
		builder.StartTable(14);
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

	public static void AddDungeonId(FlatBufferBuilder builder, int dungeonId)
	{
		builder.AddInt(6, dungeonId, 0);
	}

	public static void Add_Folded(FlatBufferBuilder builder, bool _Folded)
	{
		builder.AddBool(7, _Folded, false);
	}

	public static void Add_SelectedStateId(FlatBufferBuilder builder, int _SelectedStateId)
	{
		builder.AddInt(8, _SelectedStateId, 0);
	}

	public static void Add_SelectedStateIds(FlatBufferBuilder builder, VectorOffset _SelectedStateIdsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, _SelectedStateIdsOffset.Value, 0);
	}

	public static VectorOffset Create_SelectedStateIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset Create_SelectedStateIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset Create_SelectedStateIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset Create_SelectedStateIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void Start_SelectedStateIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddVarContextType(FlatBufferBuilder builder, TVarContext varContextType)
	{
		builder.AddByte(10, (byte)varContextType, (byte)0);
	}

	public static void AddVarContext(FlatBufferBuilder builder, int varContextOffset)
	{
		builder.AddOffset(11, varContextOffset, 0);
	}

	public static void AddStates(FlatBufferBuilder builder, VectorOffset statesOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(12, statesOffset.Value, 0);
	}

	public static VectorOffset CreateStatesVector(FlatBufferBuilder builder, Offset<IStateInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStatesVectorBlock(FlatBufferBuilder builder, Offset<IStateInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IStateInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStatesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IStateInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IStateInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStatesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IStateInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStatesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(13, nullMask, (byte)0);
	}

	public static Offset<IFlowInfo> EndIFlowInfo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFlowInfo>(builder.EndTable());
	}

	public IFlowInfoT UnPack()
	{
		IFlowInfoT flowInfoT = new IFlowInfoT();
		UnPackTo(flowInfoT);
		return flowInfoT;
	}

	public void UnPackTo(IFlowInfoT _o)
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
		_o.DungeonId = DungeonId;
		_o._Folded = _Folded;
		_o._SelectedStateId = _SelectedStateId;
		_o._SelectedStateIds = new List<int>();
		for (int l = 0; l < _SelectedStateIdsLength; l++)
		{
			_o._SelectedStateIds.Add(_SelectedStateIds(l));
		}
		_o.VarContext = new TVarContextUnion();
		_o.VarContext.Type = VarContextType;
		switch (VarContextType)
		{
		case TVarContext.IBehaviorTreeFragmentContext:
			_o.VarContext.Value = (this.VarContext<IBehaviorTreeFragmentContext>().HasValue ? this.VarContext<IBehaviorTreeFragmentContext>().Value.UnPack() : null);
			break;
		case TVarContext.ICommonBtContext:
			_o.VarContext.Value = (this.VarContext<ICommonBtContext>().HasValue ? this.VarContext<ICommonBtContext>().Value.UnPack() : null);
			break;
		case TVarContext.IEntityTemplateContext:
			_o.VarContext.Value = (this.VarContext<IEntityTemplateContext>().HasValue ? this.VarContext<IEntityTemplateContext>().Value.UnPack() : null);
			break;
		case TVarContext.IEntityVarContext:
			_o.VarContext.Value = (this.VarContext<IEntityVarContext>().HasValue ? this.VarContext<IEntityVarContext>().Value.UnPack() : null);
			break;
		case TVarContext.ILevelPlayVarContext:
			_o.VarContext.Value = (this.VarContext<ILevelPlayVarContext>().HasValue ? this.VarContext<ILevelPlayVarContext>().Value.UnPack() : null);
			break;
		case TVarContext.IQuestVarContext:
			_o.VarContext.Value = (this.VarContext<IQuestVarContext>().HasValue ? this.VarContext<IQuestVarContext>().Value.UnPack() : null);
			break;
		}
		_o.States = new List<IStateInfoT>();
		for (int m = 0; m < StatesLength; m++)
		{
			_o.States.Add(States(m).HasValue ? States(m).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IFlowInfo> Pack(FlatBufferBuilder builder, IFlowInfoT _o)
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
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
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
		VectorOffset selectedStateIdsOffset = default;
		if (_o._SelectedStateIds != null)
		{
			int[] data = _o._SelectedStateIds.ToArray();
			selectedStateIdsOffset = Create_SelectedStateIdsVector(builder, data);
		}
		TVarContext varContext_type = ((_o.VarContext != null) ? _o.VarContext.Type : TVarContext.NONE);
		int varContextOffset = ((_o.VarContext != null) ? TVarContextUnion.Pack(builder, _o.VarContext) : 0);
		VectorOffset statesOffset = default;
		if (_o.States != null)
		{
			Offset<IStateInfo>[] array4 = new Offset<IStateInfo>[_o.States.Count];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = IStateInfo.Pack(builder, _o.States[l]);
			}
			statesOffset = CreateStatesVector(builder, array4);
		}
		return CreateIFlowInfo(builder, objTypeOffset, childrenOffset, referenceOffset, weakReferenceOffset, _o.Id, nameOffset, _o.DungeonId, _o._Folded, _o._SelectedStateId, selectedStateIdsOffset, varContext_type, varContextOffset, statesOffset, _o.NullMask);
	}
}
