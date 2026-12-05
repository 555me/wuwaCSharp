using System;
using Aki.UniverseEditor.Interface.Fbs.Component;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IMechaTrackScoreMechanismStateType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IStaticEntitiyMatch? EntitiyMatch
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IStaticEntitiyMatch).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string State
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

	public int ScoreId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMechaTrackScoreMechanismStateType GetRootAsIMechaTrackScoreMechanismStateType(ByteBuffer _bb)
	{
		return GetRootAsIMechaTrackScoreMechanismStateType(_bb, default);
	}

	public static IMechaTrackScoreMechanismStateType GetRootAsIMechaTrackScoreMechanismStateType(ByteBuffer _bb, IMechaTrackScoreMechanismStateType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMechaTrackScoreMechanismStateType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStateBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetStateArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IMechaTrackScoreMechanismStateType> CreateIMechaTrackScoreMechanismStateType(FlatBufferBuilder builder, Offset<IStaticEntitiyMatch> EntitiyMatchOffset = default(Offset<IStaticEntitiyMatch>), StringOffset StateOffset = default(StringOffset), int ScoreId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddScoreId(builder, ScoreId);
		AddState(builder, StateOffset);
		AddEntitiyMatch(builder, EntitiyMatchOffset);
		return EndIMechaTrackScoreMechanismStateType(builder);
	}

	public static void StartIMechaTrackScoreMechanismStateType(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddEntitiyMatch(FlatBufferBuilder builder, Offset<IStaticEntitiyMatch> entitiyMatchOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, entitiyMatchOffset.Value, 0);
	}

	public static void AddState(FlatBufferBuilder builder, StringOffset stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, stateOffset.Value, 0);
	}

	public static void AddScoreId(FlatBufferBuilder builder, int scoreId)
	{
		builder.AddInt(2, scoreId, 0);
	}

	public static Offset<IMechaTrackScoreMechanismStateType> EndIMechaTrackScoreMechanismStateType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMechaTrackScoreMechanismStateType>(builder.EndTable());
	}

	public IMechaTrackScoreMechanismStateTypeT UnPack()
	{
		IMechaTrackScoreMechanismStateTypeT mechaTrackScoreMechanismStateTypeT = new IMechaTrackScoreMechanismStateTypeT();
		UnPackTo(mechaTrackScoreMechanismStateTypeT);
		return mechaTrackScoreMechanismStateTypeT;
	}

	public void UnPackTo(IMechaTrackScoreMechanismStateTypeT _o)
	{
		_o.EntitiyMatch = (EntitiyMatch.HasValue ? EntitiyMatch.Value.UnPack() : null);
		_o.State = State;
		_o.ScoreId = ScoreId;
	}

	public static Offset<IMechaTrackScoreMechanismStateType> Pack(FlatBufferBuilder builder, IMechaTrackScoreMechanismStateTypeT _o)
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
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IStaticEntitiyMatch> entitiyMatchOffset = ((_o.EntitiyMatch == null) ? default(Offset<IStaticEntitiyMatch>) : IStaticEntitiyMatch.Pack(builder, _o.EntitiyMatch));
		StringOffset stateOffset = ((_o.State == null) ? default(StringOffset) : builder.CreateString(_o.State));
		return CreateIMechaTrackScoreMechanismStateType(builder, entitiyMatchOffset, stateOffset, _o.ScoreId);
	}
}
