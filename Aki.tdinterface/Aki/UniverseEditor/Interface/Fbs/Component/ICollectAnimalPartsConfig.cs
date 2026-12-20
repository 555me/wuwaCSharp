using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICollectAnimalPartsConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECollectAnimalPartSlot Slot
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECollectAnimalPartSlot.Slot0;
			}
			return (ECollectAnimalPartSlot)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Skeleton
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int CollectEntity
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static ICollectAnimalPartsConfig GetRootAsICollectAnimalPartsConfig(ByteBuffer _bb)
	{
		return GetRootAsICollectAnimalPartsConfig(_bb, default);
	}

	public static ICollectAnimalPartsConfig GetRootAsICollectAnimalPartsConfig(ByteBuffer _bb, ICollectAnimalPartsConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICollectAnimalPartsConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
