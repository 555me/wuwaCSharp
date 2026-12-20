using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITurntableControlComponent : IFlatbufferObject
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

	public TTurntableController ConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TTurntableController.NONE;
			}
			return (TTurntableController)__p.bb.Get(num + __p.bb_pos);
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

	public static ITurntableControlComponent GetRootAsITurntableControlComponent(ByteBuffer _bb)
	{
		return GetRootAsITurntableControlComponent(_bb, default);
	}

	public static ITurntableControlComponent GetRootAsITurntableControlComponent(ByteBuffer _bb, ITurntableControlComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITurntableControlComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Config<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFixedAngleTurntable ConfigAsIFixedAngleTurntable()
	{
		return this.Config<IFixedAngleTurntable>().Value;
	}

	public IFreeAngleTurntable ConfigAsIFreeAngleTurntable()
	{
		return this.Config<IFreeAngleTurntable>().Value;
	}
}
