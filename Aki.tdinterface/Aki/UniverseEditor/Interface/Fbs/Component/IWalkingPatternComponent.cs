using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWalkingPatternComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int SplineEntityId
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

	public int EndEntityId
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

	public TVarRef ScoreVarType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float SpineEffectExistDuration
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string ReplaySpineEffect
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IWalkingPatternStayAwayConfig? StayAwayFailConfig
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(IWalkingPatternStayAwayConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWalkingPatternComponent GetRootAsIWalkingPatternComponent(ByteBuffer _bb)
	{
		return GetRootAsIWalkingPatternComponent(_bb, default);
	}

	public static IWalkingPatternComponent GetRootAsIWalkingPatternComponent(ByteBuffer _bb, IWalkingPatternComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWalkingPatternComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ScoreVar<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef ScoreVarAsIConstVarRef()
	{
		return this.ScoreVar<IConstVarRef>().Value;
	}

	public IGlobalVarRef ScoreVarAsIGlobalVarRef()
	{
		return this.ScoreVar<IGlobalVarRef>().Value;
	}

	public IOtherVarRef ScoreVarAsIOtherVarRef()
	{
		return this.ScoreVar<IOtherVarRef>().Value;
	}

	public ISelfVarRef ScoreVarAsISelfVarRef()
	{
		return this.ScoreVar<ISelfVarRef>().Value;
	}

	public ISystemVarRef ScoreVarAsISystemVarRef()
	{
		return this.ScoreVar<ISystemVarRef>().Value;
	}

	public Span<byte> GetReplaySpineEffectBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetReplaySpineEffectArray()
	{
		return __p.__vector_as_array<byte>(16);
	}

	public static Offset<IWalkingPatternComponent> CreateIWalkingPatternComponent(FlatBufferBuilder builder, bool Disabled = false, int SplineEntityId = 0, int EndEntityId = 0, TVarRef ScoreVar_type = TVarRef.NONE, int ScoreVarOffset = 0, float SpineEffectExistDuration = 0f, StringOffset ReplaySpineEffectOffset = default(StringOffset), Offset<IWalkingPatternStayAwayConfig> StayAwayFailConfigOffset = default(Offset<IWalkingPatternStayAwayConfig>), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddStayAwayFailConfig(builder, StayAwayFailConfigOffset);
		AddReplaySpineEffect(builder, ReplaySpineEffectOffset);
		AddSpineEffectExistDuration(builder, SpineEffectExistDuration);
		AddScoreVar(builder, ScoreVarOffset);
		AddEndEntityId(builder, EndEntityId);
		AddSplineEntityId(builder, SplineEntityId);
		AddNullMask(builder, NullMask);
		AddScoreVarType(builder, ScoreVar_type);
		AddDisabled(builder, Disabled);
		return EndIWalkingPatternComponent(builder);
	}

	public static void StartIWalkingPatternComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddSplineEntityId(FlatBufferBuilder builder, int splineEntityId)
	{
		builder.AddInt(1, splineEntityId, 0);
	}

	public static void AddEndEntityId(FlatBufferBuilder builder, int endEntityId)
	{
		builder.AddInt(2, endEntityId, 0);
	}

	public static void AddScoreVarType(FlatBufferBuilder builder, TVarRef scoreVarType)
	{
		builder.AddByte(3, (byte)scoreVarType, (byte)0);
	}

	public static void AddScoreVar(FlatBufferBuilder builder, int scoreVarOffset)
	{
		builder.AddOffset(4, scoreVarOffset, 0);
	}

	public static void AddSpineEffectExistDuration(FlatBufferBuilder builder, float spineEffectExistDuration)
	{
		builder.AddFloat(5, spineEffectExistDuration, 0.0);
	}

	public static void AddReplaySpineEffect(FlatBufferBuilder builder, StringOffset replaySpineEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, replaySpineEffectOffset.Value, 0);
	}

	public static void AddStayAwayFailConfig(FlatBufferBuilder builder, Offset<IWalkingPatternStayAwayConfig> stayAwayFailConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, stayAwayFailConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<IWalkingPatternComponent> EndIWalkingPatternComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWalkingPatternComponent>(builder.EndTable());
	}

	public IWalkingPatternComponentT UnPack()
	{
		IWalkingPatternComponentT walkingPatternComponentT = new IWalkingPatternComponentT();
		UnPackTo(walkingPatternComponentT);
		return walkingPatternComponentT;
	}

	public void UnPackTo(IWalkingPatternComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.SplineEntityId = SplineEntityId;
		_o.EndEntityId = EndEntityId;
		_o.ScoreVar = new TVarRefUnion();
		_o.ScoreVar.Type = ScoreVarType;
		switch (ScoreVarType)
		{
		case TVarRef.IConstVarRef:
			_o.ScoreVar.Value = (this.ScoreVar<IConstVarRef>().HasValue ? this.ScoreVar<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.ScoreVar.Value = (this.ScoreVar<IGlobalVarRef>().HasValue ? this.ScoreVar<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.ScoreVar.Value = (this.ScoreVar<IOtherVarRef>().HasValue ? this.ScoreVar<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.ScoreVar.Value = (this.ScoreVar<ISelfVarRef>().HasValue ? this.ScoreVar<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.ScoreVar.Value = (this.ScoreVar<ISystemVarRef>().HasValue ? this.ScoreVar<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
		_o.SpineEffectExistDuration = SpineEffectExistDuration;
		_o.ReplaySpineEffect = ReplaySpineEffect;
		_o.StayAwayFailConfig = (StayAwayFailConfig.HasValue ? StayAwayFailConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IWalkingPatternComponent> Pack(FlatBufferBuilder builder, IWalkingPatternComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef scoreVar_type = ((_o.ScoreVar != null) ? _o.ScoreVar.Type : TVarRef.NONE);
		int scoreVarOffset = ((_o.ScoreVar != null) ? TVarRefUnion.Pack(builder, _o.ScoreVar) : 0);
		StringOffset replaySpineEffectOffset = ((_o.ReplaySpineEffect == null) ? default(StringOffset) : builder.CreateString(_o.ReplaySpineEffect));
		Offset<IWalkingPatternStayAwayConfig> stayAwayFailConfigOffset = ((_o.StayAwayFailConfig == null) ? default(Offset<IWalkingPatternStayAwayConfig>) : IWalkingPatternStayAwayConfig.Pack(builder, _o.StayAwayFailConfig));
		return CreateIWalkingPatternComponent(builder, _o.Disabled, _o.SplineEntityId, _o.EndEntityId, scoreVar_type, scoreVarOffset, _o.SpineEffectExistDuration, replaySpineEffectOffset, stayAwayFailConfigOffset, _o.NullMask);
	}
}
