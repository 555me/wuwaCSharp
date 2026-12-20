using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMoveSceneItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool StopBeforeMove
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TMoveSceneItem MoveConfigType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TMoveSceneItem.NONE;
			}
			return (TMoveSceneItem)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool BypassClientResponse
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IMoveSceneItem GetRootAsIMoveSceneItem(ByteBuffer _bb)
	{
		return GetRootAsIMoveSceneItem(_bb, default);
	}

	public static IMoveSceneItem GetRootAsIMoveSceneItem(ByteBuffer _bb, IMoveSceneItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMoveSceneItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MoveConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICycleMoveToPoints MoveConfigAsICycleMoveToPoints()
	{
		return this.MoveConfig<ICycleMoveToPoints>().Value;
	}

	public IMoveLimitedByDirection MoveConfigAsIMoveLimitedByDirection()
	{
		return this.MoveConfig<IMoveLimitedByDirection>().Value;
	}

	public IMoveToEntity MoveConfigAsIMoveToEntity()
	{
		return this.MoveConfig<IMoveToEntity>().Value;
	}

	public IMoveToPoint MoveConfigAsIMoveToPoint()
	{
		return this.MoveConfig<IMoveToPoint>().Value;
	}

	public IMoveToRelativePosition MoveConfigAsIMoveToRelativePosition()
	{
		return this.MoveConfig<IMoveToRelativePosition>().Value;
	}
}
