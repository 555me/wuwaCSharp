using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ICustomOnlineRefresh : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELevelPlayRefreshType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELevelPlayRefreshType.None;
			}
			return (ELevelPlayRefreshType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ISingleOnlineRefresh? SingleOnlineRefresh
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ISingleOnlineRefresh).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IMultiplayerRefresh? MultiplayerRefresh
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IMultiplayerRefresh).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static ICustomOnlineRefresh GetRootAsICustomOnlineRefresh(ByteBuffer _bb)
	{
		return GetRootAsICustomOnlineRefresh(_bb, default);
	}

	public static ICustomOnlineRefresh GetRootAsICustomOnlineRefresh(ByteBuffer _bb, ICustomOnlineRefresh obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomOnlineRefresh __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
