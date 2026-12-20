using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IJigsawFoundation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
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

	public int ModelId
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

	public IVectorInfo? PlaceOffset
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int InitMatchListLength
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

	public TJigsawCompleteCondition CompleteConditionType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TJigsawCompleteCondition.NONE;
			}
			return (TJigsawCompleteCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IJigsawCompletedConfig? CompletedConfig
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IJigsawCompletedConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IJigsawConfig? JigsawConfig
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(IJigsawConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int MatchedConfigLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IJigsawFoundation GetRootAsIJigsawFoundation(ByteBuffer _bb)
	{
		return GetRootAsIJigsawFoundation(_bb, default);
	}

	public static IJigsawFoundation GetRootAsIJigsawFoundation(ByteBuffer _bb, IJigsawFoundation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IJigsawFoundation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IJigsawPieceMatch? InitMatchList(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IJigsawPieceMatch).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? CompleteCondition<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActivateAllCorrectPiece CompleteConditionAsIActivateAllCorrectPiece()
	{
		return this.CompleteCondition<IActivateAllCorrectPiece>().Value;
	}

	public IActivateSpecifiedPiece CompleteConditionAsIActivateSpecifiedPiece()
	{
		return this.CompleteCondition<IActivateSpecifiedPiece>().Value;
	}

	public IActiveRenjuPiece CompleteConditionAsIActiveRenjuPiece()
	{
		return this.CompleteCondition<IActiveRenjuPiece>().Value;
	}

	public IPutInTheSpecifiedPiece CompleteConditionAsIPutInTheSpecifiedPiece()
	{
		return this.CompleteCondition<IPutInTheSpecifiedPiece>().Value;
	}

	public IJigsawItemMatchedConfig? MatchedConfig(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(IJigsawItemMatchedConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
