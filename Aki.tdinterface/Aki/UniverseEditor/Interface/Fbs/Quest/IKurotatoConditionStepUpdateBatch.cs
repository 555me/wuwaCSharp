using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IKurotatoConditionStepUpdateBatch : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EKurotatoConditionStep Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EKurotatoConditionStep.Prepare;
			}
			return (EKurotatoConditionStep)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IKurotatoConditionStepUpdateBatch GetRootAsIKurotatoConditionStepUpdateBatch(ByteBuffer _bb)
	{
		return GetRootAsIKurotatoConditionStepUpdateBatch(_bb, default);
	}

	public static IKurotatoConditionStepUpdateBatch GetRootAsIKurotatoConditionStepUpdateBatch(ByteBuffer _bb, IKurotatoConditionStepUpdateBatch obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IKurotatoConditionStepUpdateBatch __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
