using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IRollBlock2 : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERollBlockBlockType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERollBlockBlockType.Block1;
			}
			return (ERollBlockBlockType)__p.bb.Get(num + __p.bb_pos);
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

	public ERollBlockLayType LayType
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IRollBlock2 GetRootAsIRollBlock2(ByteBuffer _bb)
	{
		return GetRootAsIRollBlock2(_bb, default);
	}

	public static IRollBlock2 GetRootAsIRollBlock2(ByteBuffer _bb, IRollBlock2 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRollBlock2 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
