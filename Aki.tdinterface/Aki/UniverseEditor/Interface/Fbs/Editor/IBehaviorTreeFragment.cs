using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;
using Aki.UniverseEditor.Interface.Fbs.SyncBlock;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IBehaviorTreeFragment : IFlatbufferObject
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

	public EFragmentType Type
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EFragmentType.LevelPlay;
			}
			return (EFragmentType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Id
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string Description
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

	public int DungeonId
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool AutoUnbind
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

	public IBehaviorTree? Tree
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return default(IBehaviorTree).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool _IsSelectBt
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

	public int _RemovedPlaceholdersLength
	{
		get
		{
			int num = __p.__offset(30);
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
			int num = __p.__offset(32);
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

	public static IBehaviorTreeFragment GetRootAsIBehaviorTreeFragment(ByteBuffer _bb)
	{
		return GetRootAsIBehaviorTreeFragment(_bb, default);
	}

	public static IBehaviorTreeFragment GetRootAsIBehaviorTreeFragment(ByteBuffer _bb, IBehaviorTreeFragment obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBehaviorTreeFragment __assign(int _i, ByteBuffer _bb)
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

	public Span<byte> GetDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetDescriptionArray()
	{
		return __p.__vector_as_array<byte>(16);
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

	public IPlaceholder? _RemovedPlaceholders(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return default(IPlaceholder).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IBehaviorTreeFragment> CreateIBehaviorTreeFragment(FlatBufferBuilder builder, StringOffset ObjTypeOffset = default(StringOffset), VectorOffset ChildrenOffset = default(VectorOffset), VectorOffset ReferenceOffset = default(VectorOffset), VectorOffset WeakReferenceOffset = default(VectorOffset), EFragmentType Type = EFragmentType.LevelPlay, int Id = 0, StringOffset DescriptionOffset = default(StringOffset), int DungeonId = 0, bool AutoUnbind = false, Offset<IBehaviorTree> TreeOffset = default(Offset<IBehaviorTree>), bool _isSelectBt = false, VectorOffset _highlightDataPathsOffset = default(VectorOffset), StringOffset _focusDataPathOffset = default(StringOffset), VectorOffset _removedPlaceholdersOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(15);
		Add_RemovedPlaceholders(builder, _removedPlaceholdersOffset);
		Add_FocusDataPath(builder, _focusDataPathOffset);
		Add_HighlightDataPaths(builder, _highlightDataPathsOffset);
		AddTree(builder, TreeOffset);
		AddDungeonId(builder, DungeonId);
		AddDescription(builder, DescriptionOffset);
		AddId(builder, Id);
		AddWeakReference(builder, WeakReferenceOffset);
		AddReference(builder, ReferenceOffset);
		AddChildren(builder, ChildrenOffset);
		AddObjType(builder, ObjTypeOffset);
		AddNullMask(builder, NullMask);
		Add_IsSelectBt(builder, _isSelectBt);
		AddAutoUnbind(builder, AutoUnbind);
		AddType(builder, Type);
		return EndIBehaviorTreeFragment(builder);
	}

	public static void StartIBehaviorTreeFragment(FlatBufferBuilder builder)
	{
		builder.StartTable(15);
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

	public static void AddType(FlatBufferBuilder builder, EFragmentType type)
	{
		builder.AddByte(4, (byte)type, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(5, id, 0);
	}

	public static void AddDescription(FlatBufferBuilder builder, StringOffset descriptionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, descriptionOffset.Value, 0);
	}

	public static void AddDungeonId(FlatBufferBuilder builder, int dungeonId)
	{
		builder.AddInt(7, dungeonId, 0);
	}

	public static void AddAutoUnbind(FlatBufferBuilder builder, bool autoUnbind)
	{
		builder.AddBool(8, autoUnbind, false);
	}

	public static void AddTree(FlatBufferBuilder builder, Offset<IBehaviorTree> treeOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, treeOffset.Value, 0);
	}

	public static void Add_IsSelectBt(FlatBufferBuilder builder, bool _IsSelectBt)
	{
		builder.AddBool(10, _IsSelectBt, false);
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

	public static void Add_RemovedPlaceholders(FlatBufferBuilder builder, VectorOffset _RemovedPlaceholdersOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(13, _RemovedPlaceholdersOffset.Value, 0);
	}

	public static VectorOffset Create_RemovedPlaceholdersVector(FlatBufferBuilder builder, Offset<IPlaceholder>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset Create_RemovedPlaceholdersVectorBlock(FlatBufferBuilder builder, Offset<IPlaceholder>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IPlaceholder>>(data);
		return builder.EndVector();
	}

	public static VectorOffset Create_RemovedPlaceholdersVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IPlaceholder>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IPlaceholder>>(data);
		return builder.EndVector();
	}

	public static VectorOffset Create_RemovedPlaceholdersVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IPlaceholder>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void Start_RemovedPlaceholdersVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(14, nullMask, (byte)0);
	}

	public static Offset<IBehaviorTreeFragment> EndIBehaviorTreeFragment(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBehaviorTreeFragment>(builder.EndTable());
	}

	public IBehaviorTreeFragmentT UnPack()
	{
		IBehaviorTreeFragmentT behaviorTreeFragmentT = new IBehaviorTreeFragmentT();
		UnPackTo(behaviorTreeFragmentT);
		return behaviorTreeFragmentT;
	}

	public void UnPackTo(IBehaviorTreeFragmentT _o)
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
		_o.Type = Type;
		_o.Id = Id;
		_o.Description = Description;
		_o.DungeonId = DungeonId;
		_o.AutoUnbind = AutoUnbind;
		_o.Tree = (Tree.HasValue ? Tree.Value.UnPack() : null);
		_o._IsSelectBt = _IsSelectBt;
		_o._HighlightDataPaths = new List<string>();
		for (int l = 0; l < _HighlightDataPathsLength; l++)
		{
			_o._HighlightDataPaths.Add(_HighlightDataPaths(l));
		}
		_o._FocusDataPath = _FocusDataPath;
		_o._RemovedPlaceholders = new List<IPlaceholderT>();
		for (int m = 0; m < _RemovedPlaceholdersLength; m++)
		{
			_o._RemovedPlaceholders.Add(_RemovedPlaceholders(m).HasValue ? _RemovedPlaceholders(m).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IBehaviorTreeFragment> Pack(FlatBufferBuilder builder, IBehaviorTreeFragmentT _o)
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
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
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
		StringOffset descriptionOffset = ((_o.Description == null) ? default(StringOffset) : builder.CreateString(_o.Description));
		Offset<IBehaviorTree> treeOffset = ((_o.Tree == null) ? default(Offset<IBehaviorTree>) : IBehaviorTree.Pack(builder, _o.Tree));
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
		VectorOffset removedPlaceholdersOffset = default;
		if (_o._RemovedPlaceholders != null)
		{
			Offset<IPlaceholder>[] array5 = new Offset<IPlaceholder>[_o._RemovedPlaceholders.Count];
			for (int m = 0; m < array5.Length; m++)
			{
				array5[m] = IPlaceholder.Pack(builder, _o._RemovedPlaceholders[m]);
			}
			removedPlaceholdersOffset = Create_RemovedPlaceholdersVector(builder, array5);
		}
		return CreateIBehaviorTreeFragment(builder, objTypeOffset, childrenOffset, referenceOffset, weakReferenceOffset, _o.Type, _o.Id, descriptionOffset, _o.DungeonId, _o.AutoUnbind, treeOffset, _o._IsSelectBt, highlightDataPathsOffset, focusDataPathOffset, removedPlaceholdersOffset, _o.NullMask);
	}
}
