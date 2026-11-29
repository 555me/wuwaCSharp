using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFlowActorUnit : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TalkerId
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

	public bool IsPlayer
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsResetPosition
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string SeqFacePath
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IActorInitialState? InitialState
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IActorInitialState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFlowActorUnit GetRootAsIFlowActorUnit(ByteBuffer _bb)
	{
		return GetRootAsIFlowActorUnit(_bb, default);
	}

	public static IFlowActorUnit GetRootAsIFlowActorUnit(ByteBuffer _bb, IFlowActorUnit obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlowActorUnit __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSeqFacePathBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetSeqFacePathArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<IFlowActorUnit> CreateIFlowActorUnit(FlatBufferBuilder builder, int EntityId = 0, int TalkerId = 0, bool IsPlayer = false, bool IsResetPosition = false, StringOffset SeqFacePathOffset = default(StringOffset), Offset<IActorInitialState> InitialStateOffset = default(Offset<IActorInitialState>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddInitialState(builder, InitialStateOffset);
		AddSeqFacePath(builder, SeqFacePathOffset);
		AddTalkerId(builder, TalkerId);
		AddEntityId(builder, EntityId);
		AddIsResetPosition(builder, IsResetPosition);
		AddIsPlayer(builder, IsPlayer);
		return EndIFlowActorUnit(builder);
	}

	public static void StartIFlowActorUnit(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddTalkerId(FlatBufferBuilder builder, int talkerId)
	{
		builder.AddInt(1, talkerId, 0);
	}

	public static void AddIsPlayer(FlatBufferBuilder builder, bool isPlayer)
	{
		builder.AddBool(2, isPlayer, false);
	}

	public static void AddIsResetPosition(FlatBufferBuilder builder, bool isResetPosition)
	{
		builder.AddBool(3, isResetPosition, false);
	}

	public static void AddSeqFacePath(FlatBufferBuilder builder, StringOffset seqFacePathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, seqFacePathOffset.Value, 0);
	}

	public static void AddInitialState(FlatBufferBuilder builder, Offset<IActorInitialState> initialStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, initialStateOffset.Value, 0);
	}

	public static Offset<IFlowActorUnit> EndIFlowActorUnit(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFlowActorUnit>(builder.EndTable());
	}

	public IFlowActorUnitT UnPack()
	{
		IFlowActorUnitT flowActorUnitT = new IFlowActorUnitT();
		UnPackTo(flowActorUnitT);
		return flowActorUnitT;
	}

	public void UnPackTo(IFlowActorUnitT _o)
	{
		_o.EntityId = EntityId;
		_o.TalkerId = TalkerId;
		_o.IsPlayer = IsPlayer;
		_o.IsResetPosition = IsResetPosition;
		_o.SeqFacePath = SeqFacePath;
		_o.InitialState = (InitialState.HasValue ? InitialState.Value.UnPack() : null);
	}

	public static Offset<IFlowActorUnit> Pack(FlatBufferBuilder builder, IFlowActorUnitT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset seqFacePathOffset = ((_o.SeqFacePath == null) ? default(StringOffset) : builder.CreateString(_o.SeqFacePath));
		Offset<IActorInitialState> initialStateOffset = ((_o.InitialState == null) ? default(Offset<IActorInitialState>) : IActorInitialState.Pack(builder, _o.InitialState));
		return CreateIFlowActorUnit(builder, _o.EntityId, _o.TalkerId, _o.IsPlayer, _o.IsResetPosition, seqFacePathOffset, initialStateOffset);
	}
}
