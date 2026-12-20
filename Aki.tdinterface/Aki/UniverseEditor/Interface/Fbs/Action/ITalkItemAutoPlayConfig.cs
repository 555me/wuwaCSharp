using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkItemAutoPlayConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ITalkItemDisableAutoSelectOptionGroup? DisableAutoSelectOptionGroup
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(ITalkItemDisableAutoSelectOptionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static ITalkItemAutoPlayConfig GetRootAsITalkItemAutoPlayConfig(ByteBuffer _bb)
	{
		return GetRootAsITalkItemAutoPlayConfig(_bb, default);
	}

	public static ITalkItemAutoPlayConfig GetRootAsITalkItemAutoPlayConfig(ByteBuffer _bb, ITalkItemAutoPlayConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkItemAutoPlayConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
