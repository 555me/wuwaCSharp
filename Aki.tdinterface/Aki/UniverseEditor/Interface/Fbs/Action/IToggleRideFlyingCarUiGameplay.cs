using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IToggleRideFlyingCarUiGameplay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TToggleRideFlyingCarUiGameplay ConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TToggleRideFlyingCarUiGameplay.NONE;
			}
			return (TToggleRideFlyingCarUiGameplay)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IToggleRideFlyingCarUiGameplay GetRootAsIToggleRideFlyingCarUiGameplay(ByteBuffer _bb)
	{
		return GetRootAsIToggleRideFlyingCarUiGameplay(_bb, default);
	}

	public static IToggleRideFlyingCarUiGameplay GetRootAsIToggleRideFlyingCarUiGameplay(ByteBuffer _bb, IToggleRideFlyingCarUiGameplay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IToggleRideFlyingCarUiGameplay __assign(int _i, ByteBuffer _bb)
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

	public IDisableRideFlyingCarUiGameplay ConfigAsIDisableRideFlyingCarUiGameplay()
	{
		return this.Config<IDisableRideFlyingCarUiGameplay>().Value;
	}

	public IEnableRideFlyingCarUiGameplay ConfigAsIEnableRideFlyingCarUiGameplay()
	{
		return this.Config<IEnableRideFlyingCarUiGameplay>().Value;
	}
}
