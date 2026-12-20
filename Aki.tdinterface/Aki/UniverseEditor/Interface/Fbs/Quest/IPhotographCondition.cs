using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IPhotographCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string TidTip
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TPhotographTarget TargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TPhotographTarget.NONE;
			}
			return (TPhotographTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SubTargetsTypeLength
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

	public int SubTargetsLength
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IPhotographCondition GetRootAsIPhotographCondition(ByteBuffer _bb)
	{
		return GetRootAsIPhotographCondition(_bb, default);
	}

	public static IPhotographCondition GetRootAsIPhotographCondition(ByteBuffer _bb, IPhotographCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhotographCondition __assign(int _i, ByteBuffer _bb)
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

	public IPhotographTargetPlayer TargetAsIPhotographTargetPlayer()
	{
		return this.Target<IPhotographTargetPlayer>().Value;
	}

	public IPhotographTargetRolesOnScene TargetAsIPhotographTargetRolesOnScene()
	{
		return this.Target<IPhotographTargetRolesOnScene>().Value;
	}

	public TPhotographSubTarget SubTargetsType(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return TPhotographSubTarget.NONE;
		}
		return (TPhotographSubTarget)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? SubTargets<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}
}
