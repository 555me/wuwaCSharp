using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITeleportTransitionWithSpecialCustomLoading : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETeleportTransitionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETeleportTransitionType.PlayMp4;
			}
			return (ETeleportTransitionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IHonamiStoryCustomLoading? LoadingType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IHonamiStoryCustomLoading).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static ITeleportTransitionWithSpecialCustomLoading GetRootAsITeleportTransitionWithSpecialCustomLoading(ByteBuffer _bb)
	{
		return GetRootAsITeleportTransitionWithSpecialCustomLoading(_bb, default);
	}

	public static ITeleportTransitionWithSpecialCustomLoading GetRootAsITeleportTransitionWithSpecialCustomLoading(ByteBuffer _bb, ITeleportTransitionWithSpecialCustomLoading obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportTransitionWithSpecialCustomLoading __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
