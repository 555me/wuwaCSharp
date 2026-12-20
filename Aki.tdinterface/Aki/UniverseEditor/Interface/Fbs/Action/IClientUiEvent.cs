using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientUiEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EClientEventTarget Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EClientEventTarget.Self;
			}
			return (EClientEventTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TClientEventUi UiType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TClientEventUi.NONE;
			}
			return (TClientEventUi)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IClientUiEvent GetRootAsIClientUiEvent(ByteBuffer _bb)
	{
		return GetRootAsIClientUiEvent(_bb, default);
	}

	public static IClientUiEvent GetRootAsIClientUiEvent(ByteBuffer _bb, IClientUiEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientUiEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Ui<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IClientEventUiFlyingFlower UiAsIClientEventUiFlyingFlower()
	{
		return this.Ui<IClientEventUiFlyingFlower>().Value;
	}

	public IClientEventUiPlayPiano UiAsIClientEventUiPlayPiano()
	{
		return this.Ui<IClientEventUiPlayPiano>().Value;
	}
}
