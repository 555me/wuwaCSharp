using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientEventUiFlyingFlower : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EClientEventUiType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EClientEventUiType.PlayPiano;
			}
			return (EClientEventUiType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IClientEventFlyingFlowerUpdateSubtitle? EventType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IClientEventFlyingFlowerUpdateSubtitle).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IClientEventUiFlyingFlower GetRootAsIClientEventUiFlyingFlower(ByteBuffer _bb)
	{
		return GetRootAsIClientEventUiFlyingFlower(_bb, default);
	}

	public static IClientEventUiFlyingFlower GetRootAsIClientEventUiFlyingFlower(ByteBuffer _bb, IClientEventUiFlyingFlower obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientEventUiFlyingFlower __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
