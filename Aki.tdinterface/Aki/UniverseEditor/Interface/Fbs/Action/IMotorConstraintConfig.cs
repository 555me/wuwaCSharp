using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMotorConstraintConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int DisableInputLength
	{
		get
		{
			int num = __p.__offset(4);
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
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IMotorConstraintConfig GetRootAsIMotorConstraintConfig(ByteBuffer _bb)
	{
		return GetRootAsIMotorConstraintConfig(_bb, default);
	}

	public static IMotorConstraintConfig GetRootAsIMotorConstraintConfig(ByteBuffer _bb, IMotorConstraintConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorConstraintConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public EPlayerInputConstraintType DisableInput(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return EPlayerInputConstraintType.Left;
		}
		return (EPlayerInputConstraintType)__p.bb.Get(__p.__vector(num) + j);
	}
}
