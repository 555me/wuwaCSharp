using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientEventPianoSwitchPhase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EClientEventPianoEventType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EClientEventPianoEventType.UpdateSubtitle;
			}
			return (EClientEventPianoEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClientEventPianoSwitchPhase GetRootAsIClientEventPianoSwitchPhase(ByteBuffer _bb)
	{
		return GetRootAsIClientEventPianoSwitchPhase(_bb, default);
	}

	public static IClientEventPianoSwitchPhase GetRootAsIClientEventPianoSwitchPhase(ByteBuffer _bb, IClientEventPianoSwitchPhase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientEventPianoSwitchPhase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IClientEventPianoSwitchPhase> CreateIClientEventPianoSwitchPhase(FlatBufferBuilder builder, EClientEventPianoEventType Type = EClientEventPianoEventType.UpdateSubtitle)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIClientEventPianoSwitchPhase(builder);
	}

	public static void StartIClientEventPianoSwitchPhase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EClientEventPianoEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IClientEventPianoSwitchPhase> EndIClientEventPianoSwitchPhase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientEventPianoSwitchPhase>(builder.EndTable());
	}

	public IClientEventPianoSwitchPhaseT UnPack()
	{
		IClientEventPianoSwitchPhaseT clientEventPianoSwitchPhaseT = new IClientEventPianoSwitchPhaseT();
		UnPackTo(clientEventPianoSwitchPhaseT);
		return clientEventPianoSwitchPhaseT;
	}

	public void UnPackTo(IClientEventPianoSwitchPhaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IClientEventPianoSwitchPhase> Pack(FlatBufferBuilder builder, IClientEventPianoSwitchPhaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIClientEventPianoSwitchPhase(builder, _o.Type);
	}
}
