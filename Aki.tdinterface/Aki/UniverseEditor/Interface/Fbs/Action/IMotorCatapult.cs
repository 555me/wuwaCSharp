using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMotorCatapult : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELeisureInteract Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELeisureInteract.CustomSkill;
			}
			return (ELeisureInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IMotorCatapultParam? Param
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IMotorCatapultParam).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EMotorCatapultSkillType SkillType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EMotorCatapultSkillType.None;
			}
			return (EMotorCatapultSkillType)__p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IMotorCatapult GetRootAsIMotorCatapult(ByteBuffer _bb)
	{
		return GetRootAsIMotorCatapult(_bb, default);
	}

	public static IMotorCatapult GetRootAsIMotorCatapult(ByteBuffer _bb, IMotorCatapult obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorCatapult __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
