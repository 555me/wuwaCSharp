using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetSubScreenData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TScreen TargetScreenType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TScreen.NONE;
			}
			return (TScreen)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ISubScreenConfig? TargetSubScreenConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ISubScreenConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISubScreenTransition? Transition
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ISubScreenTransition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static ISetSubScreenData GetRootAsISetSubScreenData(ByteBuffer _bb)
	{
		return GetRootAsISetSubScreenData(_bb, default);
	}

	public static ISetSubScreenData GetRootAsISetSubScreenData(ByteBuffer _bb, ISetSubScreenData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetSubScreenData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TargetScreen<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IMainScreen TargetScreenAsIMainScreen()
	{
		return this.TargetScreen<IMainScreen>().Value;
	}

	public ISubScreen TargetScreenAsISubScreen()
	{
		return this.TargetScreen<ISubScreen>().Value;
	}
}
