using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPerformerAiMoveToPosition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPerformerAiMoveToType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPerformerAiMoveToType.Position;
			}
			return (EPerformerAiMoveToType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Destination
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPerformerAiMoveToPosition GetRootAsIPerformerAiMoveToPosition(ByteBuffer _bb)
	{
		return GetRootAsIPerformerAiMoveToPosition(_bb, default);
	}

	public static IPerformerAiMoveToPosition GetRootAsIPerformerAiMoveToPosition(ByteBuffer _bb, IPerformerAiMoveToPosition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPerformerAiMoveToPosition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPerformerAiMoveToPosition> CreateIPerformerAiMoveToPosition(FlatBufferBuilder builder, EPerformerAiMoveToType Type = EPerformerAiMoveToType.Position, Offset<IVectorInfo> DestinationOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDestination(builder, DestinationOffset);
		AddType(builder, Type);
		return EndIPerformerAiMoveToPosition(builder);
	}

	public static void StartIPerformerAiMoveToPosition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EPerformerAiMoveToType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDestination(FlatBufferBuilder builder, Offset<IVectorInfo> destinationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, destinationOffset.Value, 0);
	}

	public static Offset<IPerformerAiMoveToPosition> EndIPerformerAiMoveToPosition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPerformerAiMoveToPosition>(builder.EndTable());
	}

	public IPerformerAiMoveToPositionT UnPack()
	{
		IPerformerAiMoveToPositionT performerAiMoveToPositionT = new IPerformerAiMoveToPositionT();
		UnPackTo(performerAiMoveToPositionT);
		return performerAiMoveToPositionT;
	}

	public void UnPackTo(IPerformerAiMoveToPositionT _o)
	{
		_o.Type = Type;
		_o.Destination = (Destination.HasValue ? Destination.Value.UnPack() : null);
	}

	public static Offset<IPerformerAiMoveToPosition> Pack(FlatBufferBuilder builder, IPerformerAiMoveToPositionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> destinationOffset = ((_o.Destination == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Destination));
		return CreateIPerformerAiMoveToPosition(builder, _o.Type, destinationOffset);
	}
}
