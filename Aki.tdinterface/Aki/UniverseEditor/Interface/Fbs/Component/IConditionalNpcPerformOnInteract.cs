using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IConditionalNpcPerformOnInteract : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public INpcPerformOnInteract? Perform
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(INpcPerformOnInteract).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IConditionalNpcPerformOnInteract GetRootAsIConditionalNpcPerformOnInteract(ByteBuffer _bb)
	{
		return GetRootAsIConditionalNpcPerformOnInteract(_bb, default);
	}

	public static IConditionalNpcPerformOnInteract GetRootAsIConditionalNpcPerformOnInteract(ByteBuffer _bb, IConditionalNpcPerformOnInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConditionalNpcPerformOnInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
