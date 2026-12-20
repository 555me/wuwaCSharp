using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHonamiStoryCustomLoading : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpecialCustomLoadingType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpecialCustomLoadingType.HonamiStory;
			}
			return (ESpecialCustomLoadingType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LoadingId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static IHonamiStoryCustomLoading GetRootAsIHonamiStoryCustomLoading(ByteBuffer _bb)
	{
		return GetRootAsIHonamiStoryCustomLoading(_bb, default);
	}

	public static IHonamiStoryCustomLoading GetRootAsIHonamiStoryCustomLoading(ByteBuffer _bb, IHonamiStoryCustomLoading obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHonamiStoryCustomLoading __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
