using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckSceneItemDirectionCondition : IFlatbufferObject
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

	public TTargetEntity TargetType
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

	public string RotatePoint
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Direction
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float AngleInterval
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static ICheckSceneItemDirectionCondition GetRootAsICheckSceneItemDirectionCondition(ByteBuffer _bb)
	{
		return GetRootAsICheckSceneItemDirectionCondition(_bb, default);
	}

	public static ICheckSceneItemDirectionCondition GetRootAsICheckSceneItemDirectionCondition(ByteBuffer _bb, ICheckSceneItemDirectionCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckSceneItemDirectionCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPlayerEntity TargetAsIPlayerEntity()
	{
		return this.Target<IPlayerEntity>().Value;
	}

	public ISelfEntity TargetAsISelfEntity()
	{
		return this.Target<ISelfEntity>().Value;
	}

	public ITargetEntity TargetAsITargetEntity()
	{
		return this.Target<ITargetEntity>().Value;
	}

	public ITriggeredEntity TargetAsITriggeredEntity()
	{
		return this.Target<ITriggeredEntity>().Value;
	}
}
