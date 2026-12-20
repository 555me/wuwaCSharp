using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAbilityTransferProducer : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAbilityTransferRole Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAbilityTransferRole.Producer;
			}
			return (EAbilityTransferRole)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IBlackRockGunGameplay? Gameplay
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IBlackRockGunGameplay).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IAbilityTransferProducer GetRootAsIAbilityTransferProducer(ByteBuffer _bb)
	{
		return GetRootAsIAbilityTransferProducer(_bb, default);
	}

	public static IAbilityTransferProducer GetRootAsIAbilityTransferProducer(ByteBuffer _bb, IAbilityTransferProducer obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAbilityTransferProducer __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
