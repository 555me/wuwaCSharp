using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHonamiStoryCorruptedChestConfirmBox : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInteractionConfirmBoxType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInteractionConfirmBoxType.Common;
			}
			return (EInteractionConfirmBoxType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Id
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

	public static IHonamiStoryCorruptedChestConfirmBox GetRootAsIHonamiStoryCorruptedChestConfirmBox(ByteBuffer _bb)
	{
		return GetRootAsIHonamiStoryCorruptedChestConfirmBox(_bb, default);
	}

	public static IHonamiStoryCorruptedChestConfirmBox GetRootAsIHonamiStoryCorruptedChestConfirmBox(ByteBuffer _bb, IHonamiStoryCorruptedChestConfirmBox obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHonamiStoryCorruptedChestConfirmBox __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
