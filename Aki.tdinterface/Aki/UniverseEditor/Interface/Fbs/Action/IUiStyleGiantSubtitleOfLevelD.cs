using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IUiStyleGiantSubtitleOfLevelD : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EUiStyleTypeOfLevelD Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EUiStyleTypeOfLevelD.GiantSubtitle;
			}
			return (EUiStyleTypeOfLevelD)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EGiantSubtitleStyle Style
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EGiantSubtitleStyle.Neutral;
			}
			return (EGiantSubtitleStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IUiStyleGiantSubtitleOfLevelD GetRootAsIUiStyleGiantSubtitleOfLevelD(ByteBuffer _bb)
	{
		return GetRootAsIUiStyleGiantSubtitleOfLevelD(_bb, default);
	}

	public static IUiStyleGiantSubtitleOfLevelD GetRootAsIUiStyleGiantSubtitleOfLevelD(ByteBuffer _bb, IUiStyleGiantSubtitleOfLevelD obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUiStyleGiantSubtitleOfLevelD __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
