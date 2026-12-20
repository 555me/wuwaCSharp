using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISingleBtnQte : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EQteType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EQteType.SingleBtn;
			}
			return (EQteType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int QteId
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

	public IQteCallback? SuccessCallback
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IQteCallback).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IQteCallback? FailureCallback
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IQteCallback).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static ISingleBtnQte GetRootAsISingleBtnQte(ByteBuffer _bb)
	{
		return GetRootAsISingleBtnQte(_bb, default);
	}

	public static ISingleBtnQte GetRootAsISingleBtnQte(ByteBuffer _bb, ISingleBtnQte obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISingleBtnQte __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
