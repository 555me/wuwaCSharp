using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ILevelPlayActive : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELevelPlayActiveType ActiveType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELevelPlayActiveType.Default;
			}
			return (ELevelPlayActiveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? ActiveCondition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static ILevelPlayActive GetRootAsILevelPlayActive(ByteBuffer _bb)
	{
		return GetRootAsILevelPlayActive(_bb, default);
	}

	public static ILevelPlayActive GetRootAsILevelPlayActive(ByteBuffer _bb, ILevelPlayActive obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlayActive __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
