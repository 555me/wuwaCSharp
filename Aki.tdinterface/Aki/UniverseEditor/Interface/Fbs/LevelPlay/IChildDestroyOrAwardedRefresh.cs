using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IChildDestroyOrAwardedRefresh : IFlatbufferObject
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

	public ILevelPlayRefreshCd? AwardedRefreshCd
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelPlayRefreshCd).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ILevelPlayRefreshCd? ChildDestroyRefreshCd
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelPlayRefreshCd).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IChildDestroyOrAwardedRefresh GetRootAsIChildDestroyOrAwardedRefresh(ByteBuffer _bb)
	{
		return GetRootAsIChildDestroyOrAwardedRefresh(_bb, default);
	}

	public static IChildDestroyOrAwardedRefresh GetRootAsIChildDestroyOrAwardedRefresh(ByteBuffer _bb, IChildDestroyOrAwardedRefresh obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChildDestroyOrAwardedRefresh __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
