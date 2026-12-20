using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGroupAiPatrol : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGroupAiMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGroupAiMode.Default;
			}
			return (EGroupAiMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Leader
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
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

	public int PlayerPlaceholderEntityId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public EGroupAiFormationBasis FormationBasis
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EGroupAiFormationBasis.Spline;
			}
			return (EGroupAiFormationBasis)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsPreciseFormation
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IGroupAiEcologyGameplayAbp? EcologyGameplayAbp
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IGroupAiEcologyGameplayAbp).__assign(num + __p.bb_pos, __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IGroupAiPatrol GetRootAsIGroupAiPatrol(ByteBuffer _bb)
	{
		return GetRootAsIGroupAiPatrol(_bb, default);
	}

	public static IGroupAiPatrol GetRootAsIGroupAiPatrol(ByteBuffer _bb, IGroupAiPatrol obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGroupAiPatrol __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
