using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IInteractiveItemsFunction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEnableFunctionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEnableFunctionType.TeleportDungeon;
			}
			return (EEnableFunctionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool Enable
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static IInteractiveItemsFunction GetRootAsIInteractiveItemsFunction(ByteBuffer _bb)
	{
		return GetRootAsIInteractiveItemsFunction(_bb, default);
	}

	public static IInteractiveItemsFunction GetRootAsIInteractiveItemsFunction(ByteBuffer _bb, IInteractiveItemsFunction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractiveItemsFunction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
