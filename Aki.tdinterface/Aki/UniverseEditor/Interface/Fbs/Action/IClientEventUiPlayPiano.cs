using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientEventUiPlayPiano : IFlatbufferObject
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

	public TClientEventPianoEvent EventTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TClientEventPianoEvent.NONE;
			}
			return (TClientEventPianoEvent)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IClientEventUiPlayPiano GetRootAsIClientEventUiPlayPiano(ByteBuffer _bb)
	{
		return GetRootAsIClientEventUiPlayPiano(_bb, default);
	}

	public static IClientEventUiPlayPiano GetRootAsIClientEventUiPlayPiano(ByteBuffer _bb, IClientEventUiPlayPiano obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientEventUiPlayPiano __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EventType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IClientEventPianoSwitchPhase EventTypeAsIClientEventPianoSwitchPhase()
	{
		return this.EventType<IClientEventPianoSwitchPhase>().Value;
	}

	public IClientEventPianoUpdateSubtitle EventTypeAsIClientEventPianoUpdateSubtitle()
	{
		return this.EventType<IClientEventPianoUpdateSubtitle>().Value;
	}
}
