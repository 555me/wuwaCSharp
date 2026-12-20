using Aki.UniverseEditor.Interface.Fbs.Actor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IToggleAirWall : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TToggleAirWall OptionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TToggleAirWall.NONE;
			}
			return (TToggleAirWall)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ActorRefsLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static IToggleAirWall GetRootAsIToggleAirWall(ByteBuffer _bb)
	{
		return GetRootAsIToggleAirWall(_bb, default);
	}

	public static IToggleAirWall GetRootAsIToggleAirWall(ByteBuffer _bb, IToggleAirWall obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IToggleAirWall __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Option<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICloseAirWall OptionAsICloseAirWall()
	{
		return this.Option<ICloseAirWall>().Value;
	}

	public IOpenAirWall OptionAsIOpenAirWall()
	{
		return this.Option<IOpenAirWall>().Value;
	}

	public IActorRef? ActorRefs(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IActorRef).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
