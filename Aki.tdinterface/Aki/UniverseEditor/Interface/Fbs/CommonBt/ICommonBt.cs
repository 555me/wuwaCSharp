using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public struct ICommonBt : IFlatbufferObject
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

	public int LevelId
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

	public string AssetPath
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public ICommonBtTree? Tree
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(ICommonBtTree).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int PlaceholdersLength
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

	public bool _IsShowTaskId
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

	public int _HighlightDataPathsLength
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

	public string _FocusDataPath
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string _FocusPlaceholderName
	{
		get
		{
			int num = __p.__offset(32);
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
			int num = __p.__offset(34);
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

	public static ICommonBt GetRootAsICommonBt(ByteBuffer _bb)
	{
		return GetRootAsICommonBt(_bb, default);
	}

	public static ICommonBt GetRootAsICommonBt(ByteBuffer _bb, ICommonBt obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonBt __assign(int _i, ByteBuffer _bb)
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

	public Span<byte> GetAssetPathBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetAssetPathArray()
	{
		return __p.__vector_as_array<byte>(18);
	}

	public ICommonBtPlaceholder? Placeholders(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return default(ICommonBtPlaceholder).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public string _HighlightDataPaths(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> Get_FocusDataPathBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] Get_FocusDataPathArray()
	{
		return __p.__vector_as_array<byte>(30);
	}

	public Span<byte> Get_FocusPlaceholderNameBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] Get_FocusPlaceholderNameArray()
	{
		return __p.__vector_as_array<byte>(32);
	}

	public static Offset<ICommonBt> CreateICommonBt(FlatBufferBuilder builder, StringOffset ObjTypeOffset = default(StringOffset), VectorOffset ChildrenOffset = default(VectorOffset), VectorOffset ReferenceOffset = default(VectorOffset), VectorOffset WeakReferenceOffset = default(VectorOffset), int Id = 0, StringOffset NameOffset = default(StringOffset), int LevelId = 0, StringOffset AssetPathOffset = default(StringOffset), Offset<ICommonBtTree> TreeOffset = default(Offset<ICommonBtTree>), VectorOffset PlaceholdersOffset = default(VectorOffset), bool _isSelectBt = false, bool _isShowTaskId = false, VectorOffset _highlightDataPathsOffset = default(VectorOffset), StringOffset _focusDataPathOffset = default(StringOffset), StringOffset _focusPlaceholderNameOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(16);
		Add_FocusPlaceholderName(builder, _focusPlaceholderNameOffset);
		Add_FocusDataPath(builder, _focusDataPathOffset);
		Add_HighlightDataPaths(builder, _highlightDataPathsOffset);
		AddPlaceholders(builder, PlaceholdersOffset);
		AddTree(builder, TreeOffset);
		AddAssetPath(builder, AssetPathOffset);
		AddLevelId(builder, LevelId);
		AddName(builder, NameOffset);
		AddId(builder, Id);
		AddWeakReference(builder, WeakReferenceOffset);
		AddReference(builder, ReferenceOffset);
		AddChildren(builder, ChildrenOffset);
		AddObjType(builder, ObjTypeOffset);
		AddNullMask(builder, NullMask);
		Add_IsShowTaskId(builder, _isShowTaskId);
		Add_IsSelectBt(builder, _isSelectBt);
		return EndICommonBt(builder);
	}

	public static void StartICommonBt(FlatBufferBuilder builder)
	{
		builder.StartTable(16);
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

	public static void AddLevelId(FlatBufferBuilder builder, int levelId)
	{
		builder.AddInt(6, levelId, 0);
	}

	public static void AddAssetPath(FlatBufferBuilder builder, StringOffset assetPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, assetPathOffset.Value, 0);
	}

	public static void AddTree(FlatBufferBuilder builder, Offset<ICommonBtTree> treeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, treeOffset.Value, 0);
	}

	public static void AddPlaceholders(FlatBufferBuilder builder, VectorOffset placeholdersOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, placeholdersOffset.Value, 0);
	}

	public static VectorOffset CreatePlaceholdersVector(FlatBufferBuilder builder, Offset<ICommonBtPlaceholder>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePlaceholdersVectorBlock(FlatBufferBuilder builder, Offset<ICommonBtPlaceholder>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ICommonBtPlaceholder>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePlaceholdersVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ICommonBtPlaceholder>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ICommonBtPlaceholder>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePlaceholdersVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ICommonBtPlaceholder>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPlaceholdersVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void Add_IsSelectBt(FlatBufferBuilder builder, bool _IsSelectBt)
	{
		builder.AddBool(10, _IsSelectBt, false);
	}

	public static void Add_IsShowTaskId(FlatBufferBuilder builder, bool _IsShowTaskId)
	{
		builder.AddBool(11, _IsShowTaskId, false);
	}

	public static void Add_HighlightDataPaths(FlatBufferBuilder builder, VectorOffset _HighlightDataPathsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(12, _HighlightDataPathsOffset.Value, 0);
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
		builder.AddOffset(13, _FocusDataPathOffset.Value, 0);
	}

	public static void Add_FocusPlaceholderName(FlatBufferBuilder builder, StringOffset _FocusPlaceholderNameOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(14, _FocusPlaceholderNameOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(15, nullMask, (byte)0);
	}

	public static Offset<ICommonBt> EndICommonBt(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommonBt>(builder.EndTable());
	}

	public ICommonBtT UnPack()
	{
		ICommonBtT commonBtT = new ICommonBtT();
		UnPackTo(commonBtT);
		return commonBtT;
	}

	public void UnPackTo(ICommonBtT _o)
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
		_o.LevelId = LevelId;
		_o.AssetPath = AssetPath;
		_o.Tree = (Tree.HasValue ? Tree.Value.UnPack() : null);
		_o.Placeholders = new List<ICommonBtPlaceholderT>();
		for (int l = 0; l < PlaceholdersLength; l++)
		{
			_o.Placeholders.Add(Placeholders(l).HasValue ? Placeholders(l).Value.UnPack() : null);
		}
		_o._IsSelectBt = _IsSelectBt;
		_o._IsShowTaskId = _IsShowTaskId;
		_o._HighlightDataPaths = new List<string>();
		for (int m = 0; m < _HighlightDataPathsLength; m++)
		{
			_o._HighlightDataPaths.Add(_HighlightDataPaths(m));
		}
		_o._FocusDataPath = _FocusDataPath;
		_o._FocusPlaceholderName = _FocusPlaceholderName;
		_o.NullMask = NullMask;
	}

	public static Offset<ICommonBt> Pack(FlatBufferBuilder builder, ICommonBtT _o)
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
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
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
		StringOffset assetPathOffset = ((_o.AssetPath == null) ? default(StringOffset) : builder.CreateString(_o.AssetPath));
		Offset<ICommonBtTree> treeOffset = ((_o.Tree == null) ? default(Offset<ICommonBtTree>) : ICommonBtTree.Pack(builder, _o.Tree));
		VectorOffset placeholdersOffset = default;
		if (_o.Placeholders != null)
		{
			Offset<ICommonBtPlaceholder>[] array4 = new Offset<ICommonBtPlaceholder>[_o.Placeholders.Count];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = ICommonBtPlaceholder.Pack(builder, _o.Placeholders[l]);
			}
			placeholdersOffset = CreatePlaceholdersVector(builder, array4);
		}
		VectorOffset highlightDataPathsOffset = default;
		if (_o._HighlightDataPaths != null)
		{
			StringOffset[] array5 = new StringOffset[_o._HighlightDataPaths.Count];
			for (int m = 0; m < array5.Length; m++)
			{
				array5[m] = builder.CreateString(_o._HighlightDataPaths[m]);
			}
			highlightDataPathsOffset = Create_HighlightDataPathsVector(builder, array5);
		}
		StringOffset focusDataPathOffset = ((_o._FocusDataPath == null) ? default(StringOffset) : builder.CreateString(_o._FocusDataPath));
		StringOffset focusPlaceholderNameOffset = ((_o._FocusPlaceholderName == null) ? default(StringOffset) : builder.CreateString(_o._FocusPlaceholderName));
		return CreateICommonBt(builder, objTypeOffset, childrenOffset, referenceOffset, weakReferenceOffset, _o.Id, nameOffset, _o.LevelId, assetPathOffset, treeOffset, placeholdersOffset, _o._IsSelectBt, _o._IsShowTaskId, highlightDataPathsOffset, focusDataPathOffset, focusPlaceholderNameOffset, _o.NullMask);
	}
}
