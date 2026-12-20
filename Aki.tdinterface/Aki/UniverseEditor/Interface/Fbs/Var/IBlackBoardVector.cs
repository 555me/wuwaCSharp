using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IBlackBoardVector : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBlackBoardType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBlackBoardType.Boolean;
			}
			return (EBlackBoardType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Key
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

	public IVectorInfo? Vector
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

	public static IBlackBoardVector GetRootAsIBlackBoardVector(ByteBuffer _bb)
	{
		return GetRootAsIBlackBoardVector(_bb, default);
	}

	public static IBlackBoardVector GetRootAsIBlackBoardVector(ByteBuffer _bb, IBlackBoardVector obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBlackBoardVector __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
