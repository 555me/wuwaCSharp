using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcStandbyShowLooply : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENpcStandbyShowMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENpcStandbyShowMode.Finite;
			}
			return (ENpcStandbyShowMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LookAtConfigsLength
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

	public string Montage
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

	public IMontageId? RegisteredMontageId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IMontageId).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int FaceExpressionId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IIgnoreEntityIdsCollision? IgnoreEntityCollision
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IIgnoreEntityIdsCollision).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool SetFadeInTimeToZero
	{
		get
		{
			int num = __p.__offset(16);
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
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static INpcStandbyShowLooply GetRootAsINpcStandbyShowLooply(ByteBuffer _bb)
	{
		return GetRootAsINpcStandbyShowLooply(_bb, default);
	}

	public static INpcStandbyShowLooply GetRootAsINpcStandbyShowLooply(ByteBuffer _bb, INpcStandbyShowLooply obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcStandbyShowLooply __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public INpcLookAtConfig? LookAtConfigs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(INpcLookAtConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
