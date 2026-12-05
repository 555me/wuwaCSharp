using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct ITwoDimensionOutlineFolderNode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETwoDimensionOutlineNodeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETwoDimensionOutlineNodeType.Folder;
			}
			return (ETwoDimensionOutlineNodeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Id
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

	public string Name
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

	public int ChildrenTypeLength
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

	public int ChildrenLength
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

	public bool _Folded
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static ITwoDimensionOutlineFolderNode GetRootAsITwoDimensionOutlineFolderNode(ByteBuffer _bb)
	{
		return GetRootAsITwoDimensionOutlineFolderNode(_bb, default);
	}

	public static ITwoDimensionOutlineFolderNode GetRootAsITwoDimensionOutlineFolderNode(ByteBuffer _bb, ITwoDimensionOutlineFolderNode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITwoDimensionOutlineFolderNode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetIdBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetIdArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public TTwoDimensionOutlineNode ChildrenType(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return TTwoDimensionOutlineNode.NONE;
		}
		return (TTwoDimensionOutlineNode)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TTwoDimensionOutlineNode> GetChildrenTypeBytes()
	{
		return __p.__vector_as_span<TTwoDimensionOutlineNode>(10, 1);
	}

	public TTwoDimensionOutlineNode[] GetChildrenTypeArray()
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TTwoDimensionOutlineNode[] array = new TTwoDimensionOutlineNode[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TTwoDimensionOutlineNode)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? Children<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<ITwoDimensionOutlineFolderNode> CreateITwoDimensionOutlineFolderNode(FlatBufferBuilder builder, ETwoDimensionOutlineNodeType Type = ETwoDimensionOutlineNodeType.Folder, StringOffset IdOffset = default(StringOffset), StringOffset NameOffset = default(StringOffset), VectorOffset Children_typeOffset = default(VectorOffset), VectorOffset ChildrenOffset = default(VectorOffset), bool _folded = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddChildren(builder, ChildrenOffset);
		AddChildrenType(builder, Children_typeOffset);
		AddName(builder, NameOffset);
		AddId(builder, IdOffset);
		AddNullMask(builder, NullMask);
		Add_Folded(builder, _folded);
		AddType(builder, Type);
		return EndITwoDimensionOutlineFolderNode(builder);
	}

	public static void StartITwoDimensionOutlineFolderNode(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, ETwoDimensionOutlineNodeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, StringOffset idOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, idOffset.Value, 0);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, nameOffset.Value, 0);
	}

	public static void AddChildrenType(FlatBufferBuilder builder, VectorOffset childrenTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, childrenTypeOffset.Value, 0);
	}

	public static VectorOffset CreateChildrenTypeVector(FlatBufferBuilder builder, TTwoDimensionOutlineNode[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenTypeVectorBlock(FlatBufferBuilder builder, TTwoDimensionOutlineNode[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TTwoDimensionOutlineNode>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TTwoDimensionOutlineNode> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TTwoDimensionOutlineNode>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TTwoDimensionOutlineNode>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartChildrenTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddChildren(FlatBufferBuilder builder, VectorOffset childrenOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, childrenOffset.Value, 0);
	}

	public static VectorOffset CreateChildrenVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartChildrenVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void Add_Folded(FlatBufferBuilder builder, bool _Folded)
	{
		builder.AddBool(5, _Folded, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<ITwoDimensionOutlineFolderNode> EndITwoDimensionOutlineFolderNode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITwoDimensionOutlineFolderNode>(builder.EndTable());
	}

	public ITwoDimensionOutlineFolderNodeT UnPack()
	{
		ITwoDimensionOutlineFolderNodeT twoDimensionOutlineFolderNodeT = new ITwoDimensionOutlineFolderNodeT();
		UnPackTo(twoDimensionOutlineFolderNodeT);
		return twoDimensionOutlineFolderNodeT;
	}

	public void UnPackTo(ITwoDimensionOutlineFolderNodeT _o)
	{
		_o.Type = Type;
		_o.Id = Id;
		_o.Name = Name;
		_o.Children = new List<TTwoDimensionOutlineNodeUnion>();
		for (int i = 0; i < ChildrenLength; i++)
		{
			TTwoDimensionOutlineNodeUnion tTwoDimensionOutlineNodeUnion = new TTwoDimensionOutlineNodeUnion();
			tTwoDimensionOutlineNodeUnion.Type = ChildrenType(i);
			switch (ChildrenType(i))
			{
			case TTwoDimensionOutlineNode.ITwoDimensionOutlineFolderNode:
				tTwoDimensionOutlineNodeUnion.Value = (this.Children<ITwoDimensionOutlineFolderNode>(i).HasValue ? this.Children<ITwoDimensionOutlineFolderNode>(i).Value.UnPack() : null);
				break;
			case TTwoDimensionOutlineNode.ITwoDimensionOutlineItemNode:
				tTwoDimensionOutlineNodeUnion.Value = (this.Children<ITwoDimensionOutlineItemNode>(i).HasValue ? this.Children<ITwoDimensionOutlineItemNode>(i).Value.UnPack() : null);
				break;
			}
			_o.Children.Add(tTwoDimensionOutlineNodeUnion);
		}
		_o._Folded = _Folded;
		_o.NullMask = NullMask;
	}

	public static Offset<ITwoDimensionOutlineFolderNode> Pack(FlatBufferBuilder builder, ITwoDimensionOutlineFolderNodeT _o)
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
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset idOffset = ((_o.Id == null) ? default(StringOffset) : builder.CreateString(_o.Id));
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		VectorOffset children_typeOffset = default;
		if (_o.Children != null)
		{
			TTwoDimensionOutlineNode[] array = new TTwoDimensionOutlineNode[_o.Children.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.Children[i].Type;
			}
			children_typeOffset = CreateChildrenTypeVector(builder, array);
		}
		VectorOffset childrenOffset = default;
		if (_o.Children != null)
		{
			int[] array2 = new int[_o.Children.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TTwoDimensionOutlineNodeUnion.Pack(builder, _o.Children[j]);
			}
			childrenOffset = CreateChildrenVector(builder, array2);
		}
		return CreateITwoDimensionOutlineFolderNode(builder, _o.Type, idOffset, nameOffset, children_typeOffset, childrenOffset, _o._Folded, _o.NullMask);
	}
}
