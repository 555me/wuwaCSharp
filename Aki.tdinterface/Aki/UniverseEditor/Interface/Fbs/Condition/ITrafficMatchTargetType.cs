using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ITrafficMatchTargetType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETrafficMatchTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETrafficMatchTargetType.MatchByEntityLogic;
			}
			return (ETrafficMatchTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ITrafficMatchTargetType GetRootAsITrafficMatchTargetType(ByteBuffer _bb)
	{
		return GetRootAsITrafficMatchTargetType(_bb, default);
	}

	public static ITrafficMatchTargetType GetRootAsITrafficMatchTargetType(ByteBuffer _bb, ITrafficMatchTargetType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrafficMatchTargetType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
