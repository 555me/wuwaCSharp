using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IRollBlockHintStepRoll : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERollBlockHintStepType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERollBlockHintStepType.Roll;
			}
			return (ERollBlockHintStepType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int BlockId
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

	public ERollBlockLayType Direction
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ERollBlockLayType.Left;
			}
			return (ERollBlockLayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IRollBlockHintStepRoll GetRootAsIRollBlockHintStepRoll(ByteBuffer _bb)
	{
		return GetRootAsIRollBlockHintStepRoll(_bb, default);
	}

	public static IRollBlockHintStepRoll GetRootAsIRollBlockHintStepRoll(ByteBuffer _bb, IRollBlockHintStepRoll obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRollBlockHintStepRoll __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
