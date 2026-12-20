using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeElementalBoxStateTargetBoxId : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChangeElementalBoxStateTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChangeElementalBoxStateTargetType.Player;
			}
			return (EChangeElementalBoxStateTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TargetBoxId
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

	public static IChangeElementalBoxStateTargetBoxId GetRootAsIChangeElementalBoxStateTargetBoxId(ByteBuffer _bb)
	{
		return GetRootAsIChangeElementalBoxStateTargetBoxId(_bb, default);
	}

	public static IChangeElementalBoxStateTargetBoxId GetRootAsIChangeElementalBoxStateTargetBoxId(ByteBuffer _bb, IChangeElementalBoxStateTargetBoxId obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeElementalBoxStateTargetBoxId __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
