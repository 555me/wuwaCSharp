using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPerformerAiMoveTo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TPerformerAiMoveToConfig ConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TPerformerAiMoveToConfig.NONE;
			}
			return (TPerformerAiMoveToConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float StopDistance
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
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

	public static IPerformerAiMoveTo GetRootAsIPerformerAiMoveTo(ByteBuffer _bb)
	{
		return GetRootAsIPerformerAiMoveTo(_bb, default);
	}

	public static IPerformerAiMoveTo GetRootAsIPerformerAiMoveTo(ByteBuffer _bb, IPerformerAiMoveTo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPerformerAiMoveTo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Config<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPerformerAiMoveToEntity ConfigAsIPerformerAiMoveToEntity()
	{
		return this.Config<IPerformerAiMoveToEntity>().Value;
	}

	public IPerformerAiMoveToPlayer ConfigAsIPerformerAiMoveToPlayer()
	{
		return this.Config<IPerformerAiMoveToPlayer>().Value;
	}

	public IPerformerAiMoveToPosition ConfigAsIPerformerAiMoveToPosition()
	{
		return this.Config<IPerformerAiMoveToPosition>().Value;
	}
}
