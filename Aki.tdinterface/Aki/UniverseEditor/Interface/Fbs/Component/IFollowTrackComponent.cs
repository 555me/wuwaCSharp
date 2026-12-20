using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFollowTrackComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float Range
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int SplineEntityId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TFollowTrackEndOption EndTypeType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TFollowTrackEndOption.NONE;
			}
			return (TFollowTrackEndOption)__p.bb.Get(num + __p.bb_pos);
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

	public static IFollowTrackComponent GetRootAsIFollowTrackComponent(ByteBuffer _bb)
	{
		return GetRootAsIFollowTrackComponent(_bb, default);
	}

	public static IFollowTrackComponent GetRootAsIFollowTrackComponent(ByteBuffer _bb, IFollowTrackComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFollowTrackComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EndType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFollowTrackToFoundation EndTypeAsIFollowTrackToFoundation()
	{
		return this.EndType<IFollowTrackToFoundation>().Value;
	}

	public IFollowTrackToSplineDestination EndTypeAsIFollowTrackToSplineDestination()
	{
		return this.EndType<IFollowTrackToSplineDestination>().Value;
	}

	public IFollowTrackToStart EndTypeAsIFollowTrackToStart()
	{
		return this.EndType<IFollowTrackToStart>().Value;
	}
}
