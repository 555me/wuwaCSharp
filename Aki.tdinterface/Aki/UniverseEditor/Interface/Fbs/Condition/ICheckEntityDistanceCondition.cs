using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckEntityDistanceCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TTargetEntity TargetAType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TTargetEntity.NONE;
			}
			return (TTargetEntity)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TTargetEntity TargetBType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TTargetEntity.NONE;
			}
			return (TTargetEntity)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Distance
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static ICheckEntityDistanceCondition GetRootAsICheckEntityDistanceCondition(ByteBuffer _bb)
	{
		return GetRootAsICheckEntityDistanceCondition(_bb, default);
	}

	public static ICheckEntityDistanceCondition GetRootAsICheckEntityDistanceCondition(ByteBuffer _bb, ICheckEntityDistanceCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckEntityDistanceCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TargetA<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPlayerEntity TargetAAsIPlayerEntity()
	{
		return this.TargetA<IPlayerEntity>().Value;
	}

	public ISelfEntity TargetAAsISelfEntity()
	{
		return this.TargetA<ISelfEntity>().Value;
	}

	public ITargetEntity TargetAAsITargetEntity()
	{
		return this.TargetA<ITargetEntity>().Value;
	}

	public ITriggeredEntity TargetAAsITriggeredEntity()
	{
		return this.TargetA<ITriggeredEntity>().Value;
	}

	public TTable? TargetB<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPlayerEntity TargetBAsIPlayerEntity()
	{
		return this.TargetB<IPlayerEntity>().Value;
	}

	public ISelfEntity TargetBAsISelfEntity()
	{
		return this.TargetB<ISelfEntity>().Value;
	}

	public ITargetEntity TargetBAsITargetEntity()
	{
		return this.TargetB<ITargetEntity>().Value;
	}

	public ITriggeredEntity TargetBAsITriggeredEntity()
	{
		return this.TargetB<ITriggeredEntity>().Value;
	}
}
