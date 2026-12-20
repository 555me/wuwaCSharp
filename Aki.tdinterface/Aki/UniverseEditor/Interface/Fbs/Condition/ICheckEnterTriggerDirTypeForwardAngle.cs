using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckEnterTriggerDirTypeForwardAngle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckEnterTriggerDirType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckEnterTriggerDirType.ForwardAngle;
			}
			return (ECheckEnterTriggerDirType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IEllipseConeRange? AngleRange
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IEllipseConeRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static ICheckEnterTriggerDirTypeForwardAngle GetRootAsICheckEnterTriggerDirTypeForwardAngle(ByteBuffer _bb)
	{
		return GetRootAsICheckEnterTriggerDirTypeForwardAngle(_bb, default);
	}

	public static ICheckEnterTriggerDirTypeForwardAngle GetRootAsICheckEnterTriggerDirTypeForwardAngle(ByteBuffer _bb, ICheckEnterTriggerDirTypeForwardAngle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckEnterTriggerDirTypeForwardAngle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
