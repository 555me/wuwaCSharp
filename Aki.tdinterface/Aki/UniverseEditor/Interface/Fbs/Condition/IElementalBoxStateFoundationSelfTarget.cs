using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IElementalBoxStateFoundationSelfTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EElementalBoxStateTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EElementalBoxStateTargetType.Player;
			}
			return (EElementalBoxStateTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string State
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

	public static IElementalBoxStateFoundationSelfTarget GetRootAsIElementalBoxStateFoundationSelfTarget(ByteBuffer _bb)
	{
		return GetRootAsIElementalBoxStateFoundationSelfTarget(_bb, default);
	}

	public static IElementalBoxStateFoundationSelfTarget GetRootAsIElementalBoxStateFoundationSelfTarget(ByteBuffer _bb, IElementalBoxStateFoundationSelfTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IElementalBoxStateFoundationSelfTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
