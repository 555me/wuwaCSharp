using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableKey4Func : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsEnable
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

	public EEnableKey4FuncKey FuncKey
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EEnableKey4FuncKey.TimeScaled;
			}
			return (EEnableKey4FuncKey)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IEnableKey4Func GetRootAsIEnableKey4Func(ByteBuffer _bb)
	{
		return GetRootAsIEnableKey4Func(_bb, default);
	}

	public static IEnableKey4Func GetRootAsIEnableKey4Func(ByteBuffer _bb, IEnableKey4Func obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableKey4Func __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
