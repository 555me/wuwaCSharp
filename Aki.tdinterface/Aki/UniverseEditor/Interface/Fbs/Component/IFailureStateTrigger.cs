using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFailureStateTrigger : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int FailureConditionsTypeLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FailureConditionsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IOperationsAfterEntityGroupFailure? FailureOperations
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IOperationsAfterEntityGroupFailure).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IFailureStateTrigger GetRootAsIFailureStateTrigger(ByteBuffer _bb)
	{
		return GetRootAsIFailureStateTrigger(_bb, default);
	}

	public static IFailureStateTrigger GetRootAsIFailureStateTrigger(ByteBuffer _bb, IFailureStateTrigger obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFailureStateTrigger __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TEntityGroupFailureCondition FailureConditionsType(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return TEntityGroupFailureCondition.NONE;
		}
		return (TEntityGroupFailureCondition)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? FailureConditions<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}
}
