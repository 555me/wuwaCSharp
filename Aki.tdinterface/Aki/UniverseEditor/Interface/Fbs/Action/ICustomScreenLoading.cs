using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICustomScreenLoading : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECustomScreenType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECustomScreenType.Spine;
			}
			return (ECustomScreenType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ICustomScreenLoadingCyberpunk? LoadingType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ICustomScreenLoadingCyberpunk).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static ICustomScreenLoading GetRootAsICustomScreenLoading(ByteBuffer _bb)
	{
		return GetRootAsICustomScreenLoading(_bb, default);
	}

	public static ICustomScreenLoading GetRootAsICustomScreenLoading(ByteBuffer _bb, ICustomScreenLoading obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomScreenLoading __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
