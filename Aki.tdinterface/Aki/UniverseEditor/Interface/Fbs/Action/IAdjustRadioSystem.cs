using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAdjustRadioSystem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TRadioSystemAdjust TypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TRadioSystemAdjust.NONE;
			}
			return (TRadioSystemAdjust)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IAdjustRadioSystem GetRootAsIAdjustRadioSystem(ByteBuffer _bb)
	{
		return GetRootAsIAdjustRadioSystem(_bb, default);
	}

	public static IAdjustRadioSystem GetRootAsIAdjustRadioSystem(ByteBuffer _bb, IAdjustRadioSystem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAdjustRadioSystem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Type<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IRadioSystemAdjustClose TypeAsIRadioSystemAdjustClose()
	{
		return this.Type<IRadioSystemAdjustClose>().Value;
	}

	public IRadioSystemAdjustResume TypeAsIRadioSystemAdjustResume()
	{
		return this.Type<IRadioSystemAdjustResume>().Value;
	}
}
