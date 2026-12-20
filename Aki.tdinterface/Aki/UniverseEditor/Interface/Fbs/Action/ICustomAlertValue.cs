using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICustomAlertValue : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EValueChangeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EValueChangeType.AddOrSub;
			}
			return (EValueChangeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float CustomValue
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static ICustomAlertValue GetRootAsICustomAlertValue(ByteBuffer _bb)
	{
		return GetRootAsICustomAlertValue(_bb, default);
	}

	public static ICustomAlertValue GetRootAsICustomAlertValue(ByteBuffer _bb, ICustomAlertValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomAlertValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
