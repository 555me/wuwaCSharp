using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct ITwoDimensionOutlineTree : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ITwoDimensionOutlineFolderNode? Root
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(ITwoDimensionOutlineFolderNode).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int NextFolderIndex
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITwoDimensionOutlineTree GetRootAsITwoDimensionOutlineTree(ByteBuffer _bb)
	{
		return GetRootAsITwoDimensionOutlineTree(_bb, default);
	}

	public static ITwoDimensionOutlineTree GetRootAsITwoDimensionOutlineTree(ByteBuffer _bb, ITwoDimensionOutlineTree obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITwoDimensionOutlineTree __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITwoDimensionOutlineTree> CreateITwoDimensionOutlineTree(FlatBufferBuilder builder, Offset<ITwoDimensionOutlineFolderNode> RootOffset = default(Offset<ITwoDimensionOutlineFolderNode>), int NextFolderIndex = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddNextFolderIndex(builder, NextFolderIndex);
		AddRoot(builder, RootOffset);
		return EndITwoDimensionOutlineTree(builder);
	}

	public static void StartITwoDimensionOutlineTree(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddRoot(FlatBufferBuilder builder, Offset<ITwoDimensionOutlineFolderNode> rootOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, rootOffset.Value, 0);
	}

	public static void AddNextFolderIndex(FlatBufferBuilder builder, int nextFolderIndex)
	{
		builder.AddInt(1, nextFolderIndex, 0);
	}

	public static Offset<ITwoDimensionOutlineTree> EndITwoDimensionOutlineTree(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITwoDimensionOutlineTree>(builder.EndTable());
	}

	public ITwoDimensionOutlineTreeT UnPack()
	{
		ITwoDimensionOutlineTreeT twoDimensionOutlineTreeT = new ITwoDimensionOutlineTreeT();
		UnPackTo(twoDimensionOutlineTreeT);
		return twoDimensionOutlineTreeT;
	}

	public void UnPackTo(ITwoDimensionOutlineTreeT _o)
	{
		_o.Root = (Root.HasValue ? Root.Value.UnPack() : null);
		_o.NextFolderIndex = NextFolderIndex;
	}

	public static Offset<ITwoDimensionOutlineTree> Pack(FlatBufferBuilder builder, ITwoDimensionOutlineTreeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITwoDimensionOutlineFolderNode> rootOffset = ((_o.Root == null) ? default(Offset<ITwoDimensionOutlineFolderNode>) : ITwoDimensionOutlineFolderNode.Pack(builder, _o.Root));
		return CreateITwoDimensionOutlineTree(builder, rootOffset, _o.NextFolderIndex);
	}
}
