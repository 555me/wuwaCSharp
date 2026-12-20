using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMotorSoarInWindField : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TMotorSoarInWindFieldControlType ControlTypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TMotorSoarInWindFieldControlType.NONE;
			}
			return (TMotorSoarInWindFieldControlType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IMotorSoarInWindField GetRootAsIMotorSoarInWindField(ByteBuffer _bb)
	{
		return GetRootAsIMotorSoarInWindField(_bb, default);
	}

	public static IMotorSoarInWindField GetRootAsIMotorSoarInWindField(ByteBuffer _bb, IMotorSoarInWindField obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorSoarInWindField __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ControlType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IMotorSoarInWindFieldEnterWindField ControlTypeAsIMotorSoarInWindFieldEnterWindField()
	{
		return this.ControlType<IMotorSoarInWindFieldEnterWindField>().Value;
	}

	public IMotorSoarInWindFieldExitWindField ControlTypeAsIMotorSoarInWindFieldExitWindField()
	{
		return this.ControlType<IMotorSoarInWindFieldExitWindField>().Value;
	}
}
