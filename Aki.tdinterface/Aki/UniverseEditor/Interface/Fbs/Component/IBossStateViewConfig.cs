using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBossStateViewConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBossStateViewType BossStateViewType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBossStateViewType.None;
			}
			return (EBossStateViewType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IDoubleViewBossStateViewStyle? BossStateViewStyle
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IDoubleViewBossStateViewStyle).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string TidBossSubTitle
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public EBossStateInfoShowType BossStateInfoShowType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EBossStateInfoShowType.Common;
			}
			return (EBossStateInfoShowType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string TidLevelText
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool OnlyShowInBattleState
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int ShowDistance
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IBossStateViewConfig GetRootAsIBossStateViewConfig(ByteBuffer _bb)
	{
		return GetRootAsIBossStateViewConfig(_bb, default);
	}

	public static IBossStateViewConfig GetRootAsIBossStateViewConfig(ByteBuffer _bb, IBossStateViewConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBossStateViewConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
