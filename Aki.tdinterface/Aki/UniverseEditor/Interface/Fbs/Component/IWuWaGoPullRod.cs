using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWuWaGoPullRod : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWuWaGoEntityType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWuWaGoEntityType.LevelCenter;
			}
			return (EWuWaGoEntityType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int InteractConfigLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static IWuWaGoPullRod GetRootAsIWuWaGoPullRod(ByteBuffer _bb)
	{
		return GetRootAsIWuWaGoPullRod(_bb, default);
	}

	public static IWuWaGoPullRod GetRootAsIWuWaGoPullRod(ByteBuffer _bb, IWuWaGoPullRod obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWuWaGoPullRod __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IWuWaGoInteractStateAction? InteractConfig(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IWuWaGoInteractStateAction).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
