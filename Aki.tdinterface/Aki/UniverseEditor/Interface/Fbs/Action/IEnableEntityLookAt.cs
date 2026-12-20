using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableEntityLookAt : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Key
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

	public TDefaultLookAtType DefaultLookAtTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TDefaultLookAtType.NONE;
			}
			return (TDefaultLookAtType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ICheckFlowLookAt? OverrideLookAtType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ICheckFlowLookAt).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int EntityIdsLength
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

	public static IEnableEntityLookAt GetRootAsIEnableEntityLookAt(ByteBuffer _bb)
	{
		return GetRootAsIEnableEntityLookAt(_bb, default);
	}

	public static IEnableEntityLookAt GetRootAsIEnableEntityLookAt(ByteBuffer _bb, IEnableEntityLookAt obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableEntityLookAt __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? DefaultLookAtType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ILookAtBubbleEntity DefaultLookAtTypeAsILookAtBubbleEntity()
	{
		return this.DefaultLookAtType<ILookAtBubbleEntity>().Value;
	}

	public ILookAtTarget DefaultLookAtTypeAsILookAtTarget()
	{
		return this.DefaultLookAtType<ILookAtTarget>().Value;
	}

	public int EntityIds(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}
}
