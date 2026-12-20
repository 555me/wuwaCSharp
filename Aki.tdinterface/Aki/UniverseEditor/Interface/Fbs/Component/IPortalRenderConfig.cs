using Aki.UniverseEditor.Interface.Fbs.Actor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPortalRenderConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TPortalViewDistanceConfig ViewDistanceType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TPortalViewDistanceConfig.NONE;
			}
			return (TPortalViewDistanceConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ForceRenderActorsLength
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

	public int SetRenderFlagsLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IPortalRenderConfig GetRootAsIPortalRenderConfig(ByteBuffer _bb)
	{
		return GetRootAsIPortalRenderConfig(_bb, default);
	}

	public static IPortalRenderConfig GetRootAsIPortalRenderConfig(ByteBuffer _bb, IPortalRenderConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPortalRenderConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ViewDistance<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICustomViewDistance ViewDistanceAsICustomViewDistance()
	{
		return this.ViewDistance<ICustomViewDistance>().Value;
	}

	public IHighViewDistance ViewDistanceAsIHighViewDistance()
	{
		return this.ViewDistance<IHighViewDistance>().Value;
	}

	public ILowViewDistance ViewDistanceAsILowViewDistance()
	{
		return this.ViewDistance<ILowViewDistance>().Value;
	}

	public IMidViewDistance ViewDistanceAsIMidViewDistance()
	{
		return this.ViewDistance<IMidViewDistance>().Value;
	}

	public IActorRef? ForceRenderActors(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IActorRef).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IRenderFlag? SetRenderFlags(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IRenderFlag).__assign(__p.__vector(num) + j * 2, __p.bb);
	}
}
