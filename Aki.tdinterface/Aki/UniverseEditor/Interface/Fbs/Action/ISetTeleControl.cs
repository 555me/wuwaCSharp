using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetTeleControl : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TSetTeleControlConfig ConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TSetTeleControlConfig.NONE;
			}
			return (TSetTeleControlConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISetTeleControl GetRootAsISetTeleControl(ByteBuffer _bb)
	{
		return GetRootAsISetTeleControl(_bb, default);
	}

	public static ISetTeleControl GetRootAsISetTeleControl(ByteBuffer _bb, ISetTeleControl obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetTeleControl __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Config<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IOpenGravity ConfigAsIOpenGravity()
	{
		return this.Config<IOpenGravity>().Value;
	}

	public ISetResetPosition ConfigAsISetResetPosition()
	{
		return this.Config<ISetResetPosition>().Value;
	}
}
