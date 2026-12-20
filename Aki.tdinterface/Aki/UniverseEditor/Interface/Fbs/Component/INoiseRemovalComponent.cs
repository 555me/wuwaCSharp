using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INoiseRemovalComponent : IFlatbufferObject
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

	public int NodesLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string CompleteState
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TNoiseRemovalBoarder NoiseRemovalBoarderType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TNoiseRemovalBoarder.NONE;
			}
			return (TNoiseRemovalBoarder)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RotationAngle
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static INoiseRemovalComponent GetRootAsINoiseRemovalComponent(ByteBuffer _bb)
	{
		return GetRootAsINoiseRemovalComponent(_bb, default);
	}

	public static INoiseRemovalComponent GetRootAsINoiseRemovalComponent(ByteBuffer _bb, INoiseRemovalComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INoiseRemovalComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public INoiseRemovalNode? Nodes(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(INoiseRemovalNode).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? NoiseRemovalBoarder<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public INoiseRemovalBoxBoarder NoiseRemovalBoarderAsINoiseRemovalBoxBoarder()
	{
		return this.NoiseRemovalBoarder<INoiseRemovalBoxBoarder>().Value;
	}

	public INoiseRemovalSphereBoarder NoiseRemovalBoarderAsINoiseRemovalSphereBoarder()
	{
		return this.NoiseRemovalBoarder<INoiseRemovalSphereBoarder>().Value;
	}
}
