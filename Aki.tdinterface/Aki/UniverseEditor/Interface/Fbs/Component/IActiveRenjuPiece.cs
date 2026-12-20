using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IActiveRenjuPiece : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EJigsawCompleteCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EJigsawCompleteCondition.ActivateAllCorrectPiece;
			}
			return (EJigsawCompleteCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RenjuConfigLength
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

	public int ExitMatchedConfigLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IActiveRenjuPiece GetRootAsIActiveRenjuPiece(ByteBuffer _bb)
	{
		return GetRootAsIActiveRenjuPiece(_bb, default);
	}

	public static IActiveRenjuPiece GetRootAsIActiveRenjuPiece(ByteBuffer _bb, IActiveRenjuPiece obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActiveRenjuPiece __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IRenjuConfig? RenjuConfig(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IRenjuConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IJigsawItemMatchedConfig? ExitMatchedConfig(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IJigsawItemMatchedConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
