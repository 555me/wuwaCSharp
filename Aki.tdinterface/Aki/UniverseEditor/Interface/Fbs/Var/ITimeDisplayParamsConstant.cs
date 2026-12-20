using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct ITimeDisplayParamsConstant : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETimeDisplayDataSource Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETimeDisplayDataSource.Constant;
			}
			return (ETimeDisplayDataSource)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Value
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

	public static ITimeDisplayParamsConstant GetRootAsITimeDisplayParamsConstant(ByteBuffer _bb)
	{
		return GetRootAsITimeDisplayParamsConstant(_bb, default);
	}

	public static ITimeDisplayParamsConstant GetRootAsITimeDisplayParamsConstant(ByteBuffer _bb, ITimeDisplayParamsConstant obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimeDisplayParamsConstant __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
