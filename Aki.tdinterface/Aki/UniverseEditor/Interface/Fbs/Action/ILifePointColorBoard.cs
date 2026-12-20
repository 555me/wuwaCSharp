using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILifePointColorBoard : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ConfigLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ColorsLength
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

	public EPieceColorType TargetColor
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EPieceColorType.White;
			}
			return (EPieceColorType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ILifePointColorBoard GetRootAsILifePointColorBoard(ByteBuffer _bb)
	{
		return GetRootAsILifePointColorBoard(_bb, default);
	}

	public static ILifePointColorBoard GetRootAsILifePointColorBoard(ByteBuffer _bb, ILifePointColorBoard obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILifePointColorBoard __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IColorPiece? Config(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IColorPiece).__assign(__p.__vector(num) + j, __p.bb);
	}

	public EPieceColorType Colors(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return EPieceColorType.White;
		}
		return (EPieceColorType)__p.bb.Get(__p.__vector(num) + j);
	}
}
