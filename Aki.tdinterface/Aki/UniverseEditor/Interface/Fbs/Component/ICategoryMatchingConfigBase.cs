using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICategoryMatchingConfigBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ICategoryMatchingCondition? Condition
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(ICategoryMatchingCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ICategoryMatchingAnimationBase? Animation
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ICategoryMatchingAnimationBase).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ICategoryMatchingSucceedBase? Callback
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ICategoryMatchingSucceedBase).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static ICategoryMatchingConfigBase GetRootAsICategoryMatchingConfigBase(ByteBuffer _bb)
	{
		return GetRootAsICategoryMatchingConfigBase(_bb, default);
	}

	public static ICategoryMatchingConfigBase GetRootAsICategoryMatchingConfigBase(ByteBuffer _bb, ICategoryMatchingConfigBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICategoryMatchingConfigBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
