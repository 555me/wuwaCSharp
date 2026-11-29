using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SimpleCombatEntityDieContext : IMessage<SimpleCombatEntityDieContext>, IMessage, IEquatable<SimpleCombatEntityDieContext>, IDeepCloneable<SimpleCombatEntityDieContext>, IBufferMessage
{
	public enum ContextOneofCase
	{
		None = 0,
		TrapDefenseTrapKillCtx = 3,
		TrapDefenseTrapSelfDestructCtx = 4,
		TrapDefenseGoldenCoinAbosorbedCtx = 5,
		TrapDefenseReachInstEndpointCtx = 6,
		TrapDefenseEnvironmentalKillCtx = 7,
		TrapDefenseMonsterKilledCtx = 8,
		TrapDefenseSpcecialCellDestructCtx = 9,
		SurvivorsMonsterKilledCtx = 10,
		SurvivorsGoldenCoinAbosorbedCtx = 11,
		SurvivorsRoleKilledCtx = 12,
		KurotatoMonsterKilledCtxPb = 13,
		KurotatoDropAbsorbedCtxPb = 14,
		KurotatoRoleKilledCtxPb = 15,
		KurotatoStructureKilledCtxPb = 18,
		PinballMonsterKilledCtx = 16,
		PinballEntityKilledCtx = 17,
		GPUMonsterKilledCtx = 19,
		GPURoleKilledCtx = 20
	}

	private static readonly MessageParser<SimpleCombatEntityDieContext> _parser = new MessageParser<SimpleCombatEntityDieContext>((Func<SimpleCombatEntityDieContext>)(() => new SimpleCombatEntityDieContext()));

	private UnknownFieldSet _unknownFields;

	public const int DiePosFieldNumber = 1;

	private Vector diePos_;

	public const int TrapDefenseTrapKillCtxFieldNumber = 3;

	public const int TrapDefenseTrapSelfDestructCtxFieldNumber = 4;

	public const int TrapDefenseGoldenCoinAbosorbedCtxFieldNumber = 5;

	public const int TrapDefenseReachInstEndpointCtxFieldNumber = 6;

	public const int TrapDefenseEnvironmentalKillCtxFieldNumber = 7;

	public const int TrapDefenseMonsterKilledCtxFieldNumber = 8;

	public const int TrapDefenseSpcecialCellDestructCtxFieldNumber = 9;

	public const int SurvivorsMonsterKilledCtxFieldNumber = 10;

	public const int SurvivorsGoldenCoinAbosorbedCtxFieldNumber = 11;

	public const int SurvivorsRoleKilledCtxFieldNumber = 12;

	public const int KurotatoMonsterKilledCtxPbFieldNumber = 13;

	public const int KurotatoDropAbsorbedCtxPbFieldNumber = 14;

	public const int KurotatoRoleKilledCtxPbFieldNumber = 15;

	public const int KurotatoStructureKilledCtxPbFieldNumber = 18;

	public const int PinballMonsterKilledCtxFieldNumber = 16;

	public const int PinballEntityKilledCtxFieldNumber = 17;

	public const int GPUMonsterKilledCtxFieldNumber = 19;

	public const int GPURoleKilledCtxFieldNumber = 20;

	private object context_;

	private ContextOneofCase contextCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SimpleCombatEntityDieContext> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector DiePos
	{
		get
		{
			return diePos_;
		}
		set
		{
			diePos_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseTrapKillCtxPb TrapDefenseTrapKillCtx
	{
		get
		{
			if (contextCase_ != ContextOneofCase.TrapDefenseTrapKillCtx)
			{
				return null;
			}
			return (TrapDefenseTrapKillCtxPb)context_;
		}
		set
		{
			context_ = value;
			contextCase_ = ((value != null) ? ContextOneofCase.TrapDefenseTrapKillCtx : ContextOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseTrapSelfDestructCtxPb TrapDefenseTrapSelfDestructCtx
	{
		get
		{
			if (contextCase_ != ContextOneofCase.TrapDefenseTrapSelfDestructCtx)
			{
				return null;
			}
			return (TrapDefenseTrapSelfDestructCtxPb)context_;
		}
		set
		{
			context_ = value;
			contextCase_ = ((value != null) ? ContextOneofCase.TrapDefenseTrapSelfDestructCtx : ContextOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseGoldenCoinAbosorbedCtxPb TrapDefenseGoldenCoinAbosorbedCtx
	{
		get
		{
			if (contextCase_ != ContextOneofCase.TrapDefenseGoldenCoinAbosorbedCtx)
			{
				return null;
			}
			return (TrapDefenseGoldenCoinAbosorbedCtxPb)context_;
		}
		set
		{
			context_ = value;
			contextCase_ = ((value != null) ? ContextOneofCase.TrapDefenseGoldenCoinAbosorbedCtx : ContextOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseReachInstEndpointCtxPb TrapDefenseReachInstEndpointCtx
	{
		get
		{
			if (contextCase_ != ContextOneofCase.TrapDefenseReachInstEndpointCtx)
			{
				return null;
			}
			return (TrapDefenseReachInstEndpointCtxPb)context_;
		}
		set
		{
			context_ = value;
			contextCase_ = ((value != null) ? ContextOneofCase.TrapDefenseReachInstEndpointCtx : ContextOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseEnvironmentalKillCtxPb TrapDefenseEnvironmentalKillCtx
	{
		get
		{
			if (contextCase_ != ContextOneofCase.TrapDefenseEnvironmentalKillCtx)
			{
				return null;
			}
			return (TrapDefenseEnvironmentalKillCtxPb)context_;
		}
		set
		{
			context_ = value;
			contextCase_ = ((value != null) ? ContextOneofCase.TrapDefenseEnvironmentalKillCtx : ContextOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseMonsterKilledCtxPb TrapDefenseMonsterKilledCtx
	{
		get
		{
			if (contextCase_ != ContextOneofCase.TrapDefenseMonsterKilledCtx)
			{
				return null;
			}
			return (TrapDefenseMonsterKilledCtxPb)context_;
		}
		set
		{
			context_ = value;
			contextCase_ = ((value != null) ? ContextOneofCase.TrapDefenseMonsterKilledCtx : ContextOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseSpcecialCellDestructCtxPb TrapDefenseSpcecialCellDestructCtx
	{
		get
		{
			if (contextCase_ != ContextOneofCase.TrapDefenseSpcecialCellDestructCtx)
			{
				return null;
			}
			return (TrapDefenseSpcecialCellDestructCtxPb)context_;
		}
		set
		{
			context_ = value;
			contextCase_ = ((value != null) ? ContextOneofCase.TrapDefenseSpcecialCellDestructCtx : ContextOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsMonsterKilledCtxPb SurvivorsMonsterKilledCtx
	{
		get
		{
			if (contextCase_ != ContextOneofCase.SurvivorsMonsterKilledCtx)
			{
				return null;
			}
			return (SurvivorsMonsterKilledCtxPb)context_;
		}
		set
		{
			context_ = value;
			contextCase_ = ((value != null) ? ContextOneofCase.SurvivorsMonsterKilledCtx : ContextOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsGoldenCoinAbosorbedCtxPb SurvivorsGoldenCoinAbosorbedCtx
	{
		get
		{
			if (contextCase_ != ContextOneofCase.SurvivorsGoldenCoinAbosorbedCtx)
			{
				return null;
			}
			return (SurvivorsGoldenCoinAbosorbedCtxPb)context_;
		}
		set
		{
			context_ = value;
			contextCase_ = ((value != null) ? ContextOneofCase.SurvivorsGoldenCoinAbosorbedCtx : ContextOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsRoleKilledCtxPb SurvivorsRoleKilledCtx
	{
		get
		{
			if (contextCase_ != ContextOneofCase.SurvivorsRoleKilledCtx)
			{
				return null;
			}
			return (SurvivorsRoleKilledCtxPb)context_;
		}
		set
		{
			context_ = value;
			contextCase_ = ((value != null) ? ContextOneofCase.SurvivorsRoleKilledCtx : ContextOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoMonsterKilledCtxPb KurotatoMonsterKilledCtxPb
	{
		get
		{
			if (contextCase_ != ContextOneofCase.KurotatoMonsterKilledCtxPb)
			{
				return null;
			}
			return (KurotatoMonsterKilledCtxPb)context_;
		}
		set
		{
			context_ = value;
			contextCase_ = ((value != null) ? ContextOneofCase.KurotatoMonsterKilledCtxPb : ContextOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoDropAbsorbedCtxPb KurotatoDropAbsorbedCtxPb
	{
		get
		{
			if (contextCase_ != ContextOneofCase.KurotatoDropAbsorbedCtxPb)
			{
				return null;
			}
			return (KurotatoDropAbsorbedCtxPb)context_;
		}
		set
		{
			context_ = value;
			contextCase_ = ((value != null) ? ContextOneofCase.KurotatoDropAbsorbedCtxPb : ContextOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoRoleKilledCtxPb KurotatoRoleKilledCtxPb
	{
		get
		{
			if (contextCase_ != ContextOneofCase.KurotatoRoleKilledCtxPb)
			{
				return null;
			}
			return (KurotatoRoleKilledCtxPb)context_;
		}
		set
		{
			context_ = value;
			contextCase_ = ((value != null) ? ContextOneofCase.KurotatoRoleKilledCtxPb : ContextOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoStructureKilledCtxPb KurotatoStructureKilledCtxPb
	{
		get
		{
			if (contextCase_ != ContextOneofCase.KurotatoStructureKilledCtxPb)
			{
				return null;
			}
			return (KurotatoStructureKilledCtxPb)context_;
		}
		set
		{
			context_ = value;
			contextCase_ = ((value != null) ? ContextOneofCase.KurotatoStructureKilledCtxPb : ContextOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballMonsterKilledCtxPb PinballMonsterKilledCtx
	{
		get
		{
			if (contextCase_ != ContextOneofCase.PinballMonsterKilledCtx)
			{
				return null;
			}
			return (PinballMonsterKilledCtxPb)context_;
		}
		set
		{
			context_ = value;
			contextCase_ = ((value != null) ? ContextOneofCase.PinballMonsterKilledCtx : ContextOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballEntityKilledCtxPb PinballEntityKilledCtx
	{
		get
		{
			if (contextCase_ != ContextOneofCase.PinballEntityKilledCtx)
			{
				return null;
			}
			return (PinballEntityKilledCtxPb)context_;
		}
		set
		{
			context_ = value;
			contextCase_ = ((value != null) ? ContextOneofCase.PinballEntityKilledCtx : ContextOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GPUMonsterKilledCtxPb GPUMonsterKilledCtx
	{
		get
		{
			if (contextCase_ != ContextOneofCase.GPUMonsterKilledCtx)
			{
				return null;
			}
			return (GPUMonsterKilledCtxPb)context_;
		}
		set
		{
			context_ = value;
			contextCase_ = ((value != null) ? ContextOneofCase.GPUMonsterKilledCtx : ContextOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GPURoleKilledCtxPb GPURoleKilledCtx
	{
		get
		{
			if (contextCase_ != ContextOneofCase.GPURoleKilledCtx)
			{
				return null;
			}
			return (GPURoleKilledCtxPb)context_;
		}
		set
		{
			context_ = value;
			contextCase_ = ((value != null) ? ContextOneofCase.GPURoleKilledCtx : ContextOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ContextOneofCase ContextCase => contextCase_;

	public static SimpleCombatEntityDieContext Create()
	{
		return new SimpleCombatEntityDieContext();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimpleCombatEntityDieContext()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimpleCombatEntityDieContext(SimpleCombatEntityDieContext other)
		: this()
	{
		diePos_ = ((other.diePos_ != null) ? other.diePos_.Clone() : null);
		switch (other.ContextCase)
		{
		case ContextOneofCase.TrapDefenseTrapKillCtx:
			TrapDefenseTrapKillCtx = other.TrapDefenseTrapKillCtx.Clone();
			break;
		case ContextOneofCase.TrapDefenseTrapSelfDestructCtx:
			TrapDefenseTrapSelfDestructCtx = other.TrapDefenseTrapSelfDestructCtx.Clone();
			break;
		case ContextOneofCase.TrapDefenseGoldenCoinAbosorbedCtx:
			TrapDefenseGoldenCoinAbosorbedCtx = other.TrapDefenseGoldenCoinAbosorbedCtx.Clone();
			break;
		case ContextOneofCase.TrapDefenseReachInstEndpointCtx:
			TrapDefenseReachInstEndpointCtx = other.TrapDefenseReachInstEndpointCtx.Clone();
			break;
		case ContextOneofCase.TrapDefenseEnvironmentalKillCtx:
			TrapDefenseEnvironmentalKillCtx = other.TrapDefenseEnvironmentalKillCtx.Clone();
			break;
		case ContextOneofCase.TrapDefenseMonsterKilledCtx:
			TrapDefenseMonsterKilledCtx = other.TrapDefenseMonsterKilledCtx.Clone();
			break;
		case ContextOneofCase.TrapDefenseSpcecialCellDestructCtx:
			TrapDefenseSpcecialCellDestructCtx = other.TrapDefenseSpcecialCellDestructCtx.Clone();
			break;
		case ContextOneofCase.SurvivorsMonsterKilledCtx:
			SurvivorsMonsterKilledCtx = other.SurvivorsMonsterKilledCtx.Clone();
			break;
		case ContextOneofCase.SurvivorsGoldenCoinAbosorbedCtx:
			SurvivorsGoldenCoinAbosorbedCtx = other.SurvivorsGoldenCoinAbosorbedCtx.Clone();
			break;
		case ContextOneofCase.SurvivorsRoleKilledCtx:
			SurvivorsRoleKilledCtx = other.SurvivorsRoleKilledCtx.Clone();
			break;
		case ContextOneofCase.KurotatoMonsterKilledCtxPb:
			KurotatoMonsterKilledCtxPb = other.KurotatoMonsterKilledCtxPb.Clone();
			break;
		case ContextOneofCase.KurotatoDropAbsorbedCtxPb:
			KurotatoDropAbsorbedCtxPb = other.KurotatoDropAbsorbedCtxPb.Clone();
			break;
		case ContextOneofCase.KurotatoRoleKilledCtxPb:
			KurotatoRoleKilledCtxPb = other.KurotatoRoleKilledCtxPb.Clone();
			break;
		case ContextOneofCase.KurotatoStructureKilledCtxPb:
			KurotatoStructureKilledCtxPb = other.KurotatoStructureKilledCtxPb.Clone();
			break;
		case ContextOneofCase.PinballMonsterKilledCtx:
			PinballMonsterKilledCtx = other.PinballMonsterKilledCtx.Clone();
			break;
		case ContextOneofCase.PinballEntityKilledCtx:
			PinballEntityKilledCtx = other.PinballEntityKilledCtx.Clone();
			break;
		case ContextOneofCase.GPUMonsterKilledCtx:
			GPUMonsterKilledCtx = other.GPUMonsterKilledCtx.Clone();
			break;
		case ContextOneofCase.GPURoleKilledCtx:
			GPURoleKilledCtx = other.GPURoleKilledCtx.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimpleCombatEntityDieContext Clone()
	{
		return new SimpleCombatEntityDieContext(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearContext()
	{
		contextCase_ = ContextOneofCase.None;
		context_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SimpleCombatEntityDieContext);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SimpleCombatEntityDieContext other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(DiePos, other.DiePos))
		{
			return false;
		}
		if (!object.Equals(TrapDefenseTrapKillCtx, other.TrapDefenseTrapKillCtx))
		{
			return false;
		}
		if (!object.Equals(TrapDefenseTrapSelfDestructCtx, other.TrapDefenseTrapSelfDestructCtx))
		{
			return false;
		}
		if (!object.Equals(TrapDefenseGoldenCoinAbosorbedCtx, other.TrapDefenseGoldenCoinAbosorbedCtx))
		{
			return false;
		}
		if (!object.Equals(TrapDefenseReachInstEndpointCtx, other.TrapDefenseReachInstEndpointCtx))
		{
			return false;
		}
		if (!object.Equals(TrapDefenseEnvironmentalKillCtx, other.TrapDefenseEnvironmentalKillCtx))
		{
			return false;
		}
		if (!object.Equals(TrapDefenseMonsterKilledCtx, other.TrapDefenseMonsterKilledCtx))
		{
			return false;
		}
		if (!object.Equals(TrapDefenseSpcecialCellDestructCtx, other.TrapDefenseSpcecialCellDestructCtx))
		{
			return false;
		}
		if (!object.Equals(SurvivorsMonsterKilledCtx, other.SurvivorsMonsterKilledCtx))
		{
			return false;
		}
		if (!object.Equals(SurvivorsGoldenCoinAbosorbedCtx, other.SurvivorsGoldenCoinAbosorbedCtx))
		{
			return false;
		}
		if (!object.Equals(SurvivorsRoleKilledCtx, other.SurvivorsRoleKilledCtx))
		{
			return false;
		}
		if (!object.Equals(KurotatoMonsterKilledCtxPb, other.KurotatoMonsterKilledCtxPb))
		{
			return false;
		}
		if (!object.Equals(KurotatoDropAbsorbedCtxPb, other.KurotatoDropAbsorbedCtxPb))
		{
			return false;
		}
		if (!object.Equals(KurotatoRoleKilledCtxPb, other.KurotatoRoleKilledCtxPb))
		{
			return false;
		}
		if (!object.Equals(KurotatoStructureKilledCtxPb, other.KurotatoStructureKilledCtxPb))
		{
			return false;
		}
		if (!object.Equals(PinballMonsterKilledCtx, other.PinballMonsterKilledCtx))
		{
			return false;
		}
		if (!object.Equals(PinballEntityKilledCtx, other.PinballEntityKilledCtx))
		{
			return false;
		}
		if (!object.Equals(GPUMonsterKilledCtx, other.GPUMonsterKilledCtx))
		{
			return false;
		}
		if (!object.Equals(GPURoleKilledCtx, other.GPURoleKilledCtx))
		{
			return false;
		}
		if (ContextCase != other.ContextCase)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (diePos_ != null)
		{
			num ^= DiePos.GetHashCode();
		}
		if (contextCase_ == ContextOneofCase.TrapDefenseTrapKillCtx)
		{
			num ^= TrapDefenseTrapKillCtx.GetHashCode();
		}
		if (contextCase_ == ContextOneofCase.TrapDefenseTrapSelfDestructCtx)
		{
			num ^= TrapDefenseTrapSelfDestructCtx.GetHashCode();
		}
		if (contextCase_ == ContextOneofCase.TrapDefenseGoldenCoinAbosorbedCtx)
		{
			num ^= TrapDefenseGoldenCoinAbosorbedCtx.GetHashCode();
		}
		if (contextCase_ == ContextOneofCase.TrapDefenseReachInstEndpointCtx)
		{
			num ^= TrapDefenseReachInstEndpointCtx.GetHashCode();
		}
		if (contextCase_ == ContextOneofCase.TrapDefenseEnvironmentalKillCtx)
		{
			num ^= TrapDefenseEnvironmentalKillCtx.GetHashCode();
		}
		if (contextCase_ == ContextOneofCase.TrapDefenseMonsterKilledCtx)
		{
			num ^= TrapDefenseMonsterKilledCtx.GetHashCode();
		}
		if (contextCase_ == ContextOneofCase.TrapDefenseSpcecialCellDestructCtx)
		{
			num ^= TrapDefenseSpcecialCellDestructCtx.GetHashCode();
		}
		if (contextCase_ == ContextOneofCase.SurvivorsMonsterKilledCtx)
		{
			num ^= SurvivorsMonsterKilledCtx.GetHashCode();
		}
		if (contextCase_ == ContextOneofCase.SurvivorsGoldenCoinAbosorbedCtx)
		{
			num ^= SurvivorsGoldenCoinAbosorbedCtx.GetHashCode();
		}
		if (contextCase_ == ContextOneofCase.SurvivorsRoleKilledCtx)
		{
			num ^= SurvivorsRoleKilledCtx.GetHashCode();
		}
		if (contextCase_ == ContextOneofCase.KurotatoMonsterKilledCtxPb)
		{
			num ^= KurotatoMonsterKilledCtxPb.GetHashCode();
		}
		if (contextCase_ == ContextOneofCase.KurotatoDropAbsorbedCtxPb)
		{
			num ^= KurotatoDropAbsorbedCtxPb.GetHashCode();
		}
		if (contextCase_ == ContextOneofCase.KurotatoRoleKilledCtxPb)
		{
			num ^= KurotatoRoleKilledCtxPb.GetHashCode();
		}
		if (contextCase_ == ContextOneofCase.KurotatoStructureKilledCtxPb)
		{
			num ^= KurotatoStructureKilledCtxPb.GetHashCode();
		}
		if (contextCase_ == ContextOneofCase.PinballMonsterKilledCtx)
		{
			num ^= PinballMonsterKilledCtx.GetHashCode();
		}
		if (contextCase_ == ContextOneofCase.PinballEntityKilledCtx)
		{
			num ^= PinballEntityKilledCtx.GetHashCode();
		}
		if (contextCase_ == ContextOneofCase.GPUMonsterKilledCtx)
		{
			num ^= GPUMonsterKilledCtx.GetHashCode();
		}
		if (contextCase_ == ContextOneofCase.GPURoleKilledCtx)
		{
			num ^= GPURoleKilledCtx.GetHashCode();
		}
		num ^= (int)contextCase_;
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (diePos_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)DiePos);
		}
		if (contextCase_ == ContextOneofCase.TrapDefenseTrapKillCtx)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)TrapDefenseTrapKillCtx);
		}
		if (contextCase_ == ContextOneofCase.TrapDefenseTrapSelfDestructCtx)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)TrapDefenseTrapSelfDestructCtx);
		}
		if (contextCase_ == ContextOneofCase.TrapDefenseGoldenCoinAbosorbedCtx)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)TrapDefenseGoldenCoinAbosorbedCtx);
		}
		if (contextCase_ == ContextOneofCase.TrapDefenseReachInstEndpointCtx)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)TrapDefenseReachInstEndpointCtx);
		}
		if (contextCase_ == ContextOneofCase.TrapDefenseEnvironmentalKillCtx)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)TrapDefenseEnvironmentalKillCtx);
		}
		if (contextCase_ == ContextOneofCase.TrapDefenseMonsterKilledCtx)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)TrapDefenseMonsterKilledCtx);
		}
		if (contextCase_ == ContextOneofCase.TrapDefenseSpcecialCellDestructCtx)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)TrapDefenseSpcecialCellDestructCtx);
		}
		if (contextCase_ == ContextOneofCase.SurvivorsMonsterKilledCtx)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)SurvivorsMonsterKilledCtx);
		}
		if (contextCase_ == ContextOneofCase.SurvivorsGoldenCoinAbosorbedCtx)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)SurvivorsGoldenCoinAbosorbedCtx);
		}
		if (contextCase_ == ContextOneofCase.SurvivorsRoleKilledCtx)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)SurvivorsRoleKilledCtx);
		}
		if (contextCase_ == ContextOneofCase.KurotatoMonsterKilledCtxPb)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)KurotatoMonsterKilledCtxPb);
		}
		if (contextCase_ == ContextOneofCase.KurotatoDropAbsorbedCtxPb)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)KurotatoDropAbsorbedCtxPb);
		}
		if (contextCase_ == ContextOneofCase.KurotatoRoleKilledCtxPb)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)KurotatoRoleKilledCtxPb);
		}
		if (contextCase_ == ContextOneofCase.PinballMonsterKilledCtx)
		{
			output.WriteRawTag((byte)130, (byte)1);
			output.WriteMessage((IMessage)(object)PinballMonsterKilledCtx);
		}
		if (contextCase_ == ContextOneofCase.PinballEntityKilledCtx)
		{
			output.WriteRawTag((byte)138, (byte)1);
			output.WriteMessage((IMessage)(object)PinballEntityKilledCtx);
		}
		if (contextCase_ == ContextOneofCase.KurotatoStructureKilledCtxPb)
		{
			output.WriteRawTag((byte)146, (byte)1);
			output.WriteMessage((IMessage)(object)KurotatoStructureKilledCtxPb);
		}
		if (contextCase_ == ContextOneofCase.GPUMonsterKilledCtx)
		{
			output.WriteRawTag((byte)154, (byte)1);
			output.WriteMessage((IMessage)(object)GPUMonsterKilledCtx);
		}
		if (contextCase_ == ContextOneofCase.GPURoleKilledCtx)
		{
			output.WriteRawTag((byte)162, (byte)1);
			output.WriteMessage((IMessage)(object)GPURoleKilledCtx);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (diePos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DiePos);
		}
		if (contextCase_ == ContextOneofCase.TrapDefenseTrapKillCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TrapDefenseTrapKillCtx);
		}
		if (contextCase_ == ContextOneofCase.TrapDefenseTrapSelfDestructCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TrapDefenseTrapSelfDestructCtx);
		}
		if (contextCase_ == ContextOneofCase.TrapDefenseGoldenCoinAbosorbedCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TrapDefenseGoldenCoinAbosorbedCtx);
		}
		if (contextCase_ == ContextOneofCase.TrapDefenseReachInstEndpointCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TrapDefenseReachInstEndpointCtx);
		}
		if (contextCase_ == ContextOneofCase.TrapDefenseEnvironmentalKillCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TrapDefenseEnvironmentalKillCtx);
		}
		if (contextCase_ == ContextOneofCase.TrapDefenseMonsterKilledCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TrapDefenseMonsterKilledCtx);
		}
		if (contextCase_ == ContextOneofCase.TrapDefenseSpcecialCellDestructCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TrapDefenseSpcecialCellDestructCtx);
		}
		if (contextCase_ == ContextOneofCase.SurvivorsMonsterKilledCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SurvivorsMonsterKilledCtx);
		}
		if (contextCase_ == ContextOneofCase.SurvivorsGoldenCoinAbosorbedCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SurvivorsGoldenCoinAbosorbedCtx);
		}
		if (contextCase_ == ContextOneofCase.SurvivorsRoleKilledCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SurvivorsRoleKilledCtx);
		}
		if (contextCase_ == ContextOneofCase.KurotatoMonsterKilledCtxPb)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)KurotatoMonsterKilledCtxPb);
		}
		if (contextCase_ == ContextOneofCase.KurotatoDropAbsorbedCtxPb)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)KurotatoDropAbsorbedCtxPb);
		}
		if (contextCase_ == ContextOneofCase.KurotatoRoleKilledCtxPb)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)KurotatoRoleKilledCtxPb);
		}
		if (contextCase_ == ContextOneofCase.KurotatoStructureKilledCtxPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)KurotatoStructureKilledCtxPb);
		}
		if (contextCase_ == ContextOneofCase.PinballMonsterKilledCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PinballMonsterKilledCtx);
		}
		if (contextCase_ == ContextOneofCase.PinballEntityKilledCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PinballEntityKilledCtx);
		}
		if (contextCase_ == ContextOneofCase.GPUMonsterKilledCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GPUMonsterKilledCtx);
		}
		if (contextCase_ == ContextOneofCase.GPURoleKilledCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GPURoleKilledCtx);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SimpleCombatEntityDieContext other)
	{
		if (other == null)
		{
			return;
		}
		if (other.diePos_ != null)
		{
			if (diePos_ == null)
			{
				DiePos = new Vector();
			}
			DiePos.MergeFrom(other.DiePos);
		}
		switch (other.ContextCase)
		{
		case ContextOneofCase.TrapDefenseTrapKillCtx:
			if (TrapDefenseTrapKillCtx == null)
			{
				TrapDefenseTrapKillCtx = new TrapDefenseTrapKillCtxPb();
			}
			TrapDefenseTrapKillCtx.MergeFrom(other.TrapDefenseTrapKillCtx);
			break;
		case ContextOneofCase.TrapDefenseTrapSelfDestructCtx:
			if (TrapDefenseTrapSelfDestructCtx == null)
			{
				TrapDefenseTrapSelfDestructCtx = new TrapDefenseTrapSelfDestructCtxPb();
			}
			TrapDefenseTrapSelfDestructCtx.MergeFrom(other.TrapDefenseTrapSelfDestructCtx);
			break;
		case ContextOneofCase.TrapDefenseGoldenCoinAbosorbedCtx:
			if (TrapDefenseGoldenCoinAbosorbedCtx == null)
			{
				TrapDefenseGoldenCoinAbosorbedCtx = new TrapDefenseGoldenCoinAbosorbedCtxPb();
			}
			TrapDefenseGoldenCoinAbosorbedCtx.MergeFrom(other.TrapDefenseGoldenCoinAbosorbedCtx);
			break;
		case ContextOneofCase.TrapDefenseReachInstEndpointCtx:
			if (TrapDefenseReachInstEndpointCtx == null)
			{
				TrapDefenseReachInstEndpointCtx = new TrapDefenseReachInstEndpointCtxPb();
			}
			TrapDefenseReachInstEndpointCtx.MergeFrom(other.TrapDefenseReachInstEndpointCtx);
			break;
		case ContextOneofCase.TrapDefenseEnvironmentalKillCtx:
			if (TrapDefenseEnvironmentalKillCtx == null)
			{
				TrapDefenseEnvironmentalKillCtx = new TrapDefenseEnvironmentalKillCtxPb();
			}
			TrapDefenseEnvironmentalKillCtx.MergeFrom(other.TrapDefenseEnvironmentalKillCtx);
			break;
		case ContextOneofCase.TrapDefenseMonsterKilledCtx:
			if (TrapDefenseMonsterKilledCtx == null)
			{
				TrapDefenseMonsterKilledCtx = new TrapDefenseMonsterKilledCtxPb();
			}
			TrapDefenseMonsterKilledCtx.MergeFrom(other.TrapDefenseMonsterKilledCtx);
			break;
		case ContextOneofCase.TrapDefenseSpcecialCellDestructCtx:
			if (TrapDefenseSpcecialCellDestructCtx == null)
			{
				TrapDefenseSpcecialCellDestructCtx = new TrapDefenseSpcecialCellDestructCtxPb();
			}
			TrapDefenseSpcecialCellDestructCtx.MergeFrom(other.TrapDefenseSpcecialCellDestructCtx);
			break;
		case ContextOneofCase.SurvivorsMonsterKilledCtx:
			if (SurvivorsMonsterKilledCtx == null)
			{
				SurvivorsMonsterKilledCtx = new SurvivorsMonsterKilledCtxPb();
			}
			SurvivorsMonsterKilledCtx.MergeFrom(other.SurvivorsMonsterKilledCtx);
			break;
		case ContextOneofCase.SurvivorsGoldenCoinAbosorbedCtx:
			if (SurvivorsGoldenCoinAbosorbedCtx == null)
			{
				SurvivorsGoldenCoinAbosorbedCtx = new SurvivorsGoldenCoinAbosorbedCtxPb();
			}
			SurvivorsGoldenCoinAbosorbedCtx.MergeFrom(other.SurvivorsGoldenCoinAbosorbedCtx);
			break;
		case ContextOneofCase.SurvivorsRoleKilledCtx:
			if (SurvivorsRoleKilledCtx == null)
			{
				SurvivorsRoleKilledCtx = new SurvivorsRoleKilledCtxPb();
			}
			SurvivorsRoleKilledCtx.MergeFrom(other.SurvivorsRoleKilledCtx);
			break;
		case ContextOneofCase.KurotatoMonsterKilledCtxPb:
			if (KurotatoMonsterKilledCtxPb == null)
			{
				KurotatoMonsterKilledCtxPb = new KurotatoMonsterKilledCtxPb();
			}
			KurotatoMonsterKilledCtxPb.MergeFrom(other.KurotatoMonsterKilledCtxPb);
			break;
		case ContextOneofCase.KurotatoDropAbsorbedCtxPb:
			if (KurotatoDropAbsorbedCtxPb == null)
			{
				KurotatoDropAbsorbedCtxPb = new KurotatoDropAbsorbedCtxPb();
			}
			KurotatoDropAbsorbedCtxPb.MergeFrom(other.KurotatoDropAbsorbedCtxPb);
			break;
		case ContextOneofCase.KurotatoRoleKilledCtxPb:
			if (KurotatoRoleKilledCtxPb == null)
			{
				KurotatoRoleKilledCtxPb = new KurotatoRoleKilledCtxPb();
			}
			KurotatoRoleKilledCtxPb.MergeFrom(other.KurotatoRoleKilledCtxPb);
			break;
		case ContextOneofCase.KurotatoStructureKilledCtxPb:
			if (KurotatoStructureKilledCtxPb == null)
			{
				KurotatoStructureKilledCtxPb = new KurotatoStructureKilledCtxPb();
			}
			KurotatoStructureKilledCtxPb.MergeFrom(other.KurotatoStructureKilledCtxPb);
			break;
		case ContextOneofCase.PinballMonsterKilledCtx:
			if (PinballMonsterKilledCtx == null)
			{
				PinballMonsterKilledCtx = new PinballMonsterKilledCtxPb();
			}
			PinballMonsterKilledCtx.MergeFrom(other.PinballMonsterKilledCtx);
			break;
		case ContextOneofCase.PinballEntityKilledCtx:
			if (PinballEntityKilledCtx == null)
			{
				PinballEntityKilledCtx = new PinballEntityKilledCtxPb();
			}
			PinballEntityKilledCtx.MergeFrom(other.PinballEntityKilledCtx);
			break;
		case ContextOneofCase.GPUMonsterKilledCtx:
			if (GPUMonsterKilledCtx == null)
			{
				GPUMonsterKilledCtx = new GPUMonsterKilledCtxPb();
			}
			GPUMonsterKilledCtx.MergeFrom(other.GPUMonsterKilledCtx);
			break;
		case ContextOneofCase.GPURoleKilledCtx:
			if (GPURoleKilledCtx == null)
			{
				GPURoleKilledCtx = new GPURoleKilledCtxPb();
			}
			GPURoleKilledCtx.MergeFrom(other.GPURoleKilledCtx);
			break;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 10u:
				if (diePos_ == null)
				{
					DiePos = new Vector();
				}
				input.ReadMessage((IMessage)(object)DiePos);
				break;
			case 26u:
			{
				TrapDefenseTrapKillCtxPb trapDefenseTrapKillCtxPb = new TrapDefenseTrapKillCtxPb();
				if (contextCase_ == ContextOneofCase.TrapDefenseTrapKillCtx)
				{
					trapDefenseTrapKillCtxPb.MergeFrom(TrapDefenseTrapKillCtx);
				}
				input.ReadMessage((IMessage)(object)trapDefenseTrapKillCtxPb);
				TrapDefenseTrapKillCtx = trapDefenseTrapKillCtxPb;
				break;
			}
			case 34u:
			{
				TrapDefenseTrapSelfDestructCtxPb trapDefenseTrapSelfDestructCtxPb = new TrapDefenseTrapSelfDestructCtxPb();
				if (contextCase_ == ContextOneofCase.TrapDefenseTrapSelfDestructCtx)
				{
					trapDefenseTrapSelfDestructCtxPb.MergeFrom(TrapDefenseTrapSelfDestructCtx);
				}
				input.ReadMessage((IMessage)(object)trapDefenseTrapSelfDestructCtxPb);
				TrapDefenseTrapSelfDestructCtx = trapDefenseTrapSelfDestructCtxPb;
				break;
			}
			case 42u:
			{
				TrapDefenseGoldenCoinAbosorbedCtxPb trapDefenseGoldenCoinAbosorbedCtxPb = new TrapDefenseGoldenCoinAbosorbedCtxPb();
				if (contextCase_ == ContextOneofCase.TrapDefenseGoldenCoinAbosorbedCtx)
				{
					trapDefenseGoldenCoinAbosorbedCtxPb.MergeFrom(TrapDefenseGoldenCoinAbosorbedCtx);
				}
				input.ReadMessage((IMessage)(object)trapDefenseGoldenCoinAbosorbedCtxPb);
				TrapDefenseGoldenCoinAbosorbedCtx = trapDefenseGoldenCoinAbosorbedCtxPb;
				break;
			}
			case 50u:
			{
				TrapDefenseReachInstEndpointCtxPb trapDefenseReachInstEndpointCtxPb = new TrapDefenseReachInstEndpointCtxPb();
				if (contextCase_ == ContextOneofCase.TrapDefenseReachInstEndpointCtx)
				{
					trapDefenseReachInstEndpointCtxPb.MergeFrom(TrapDefenseReachInstEndpointCtx);
				}
				input.ReadMessage((IMessage)(object)trapDefenseReachInstEndpointCtxPb);
				TrapDefenseReachInstEndpointCtx = trapDefenseReachInstEndpointCtxPb;
				break;
			}
			case 58u:
			{
				TrapDefenseEnvironmentalKillCtxPb trapDefenseEnvironmentalKillCtxPb = new TrapDefenseEnvironmentalKillCtxPb();
				if (contextCase_ == ContextOneofCase.TrapDefenseEnvironmentalKillCtx)
				{
					trapDefenseEnvironmentalKillCtxPb.MergeFrom(TrapDefenseEnvironmentalKillCtx);
				}
				input.ReadMessage((IMessage)(object)trapDefenseEnvironmentalKillCtxPb);
				TrapDefenseEnvironmentalKillCtx = trapDefenseEnvironmentalKillCtxPb;
				break;
			}
			case 66u:
			{
				TrapDefenseMonsterKilledCtxPb trapDefenseMonsterKilledCtxPb = new TrapDefenseMonsterKilledCtxPb();
				if (contextCase_ == ContextOneofCase.TrapDefenseMonsterKilledCtx)
				{
					trapDefenseMonsterKilledCtxPb.MergeFrom(TrapDefenseMonsterKilledCtx);
				}
				input.ReadMessage((IMessage)(object)trapDefenseMonsterKilledCtxPb);
				TrapDefenseMonsterKilledCtx = trapDefenseMonsterKilledCtxPb;
				break;
			}
			case 74u:
			{
				TrapDefenseSpcecialCellDestructCtxPb trapDefenseSpcecialCellDestructCtxPb = new TrapDefenseSpcecialCellDestructCtxPb();
				if (contextCase_ == ContextOneofCase.TrapDefenseSpcecialCellDestructCtx)
				{
					trapDefenseSpcecialCellDestructCtxPb.MergeFrom(TrapDefenseSpcecialCellDestructCtx);
				}
				input.ReadMessage((IMessage)(object)trapDefenseSpcecialCellDestructCtxPb);
				TrapDefenseSpcecialCellDestructCtx = trapDefenseSpcecialCellDestructCtxPb;
				break;
			}
			case 82u:
			{
				SurvivorsMonsterKilledCtxPb survivorsMonsterKilledCtxPb = new SurvivorsMonsterKilledCtxPb();
				if (contextCase_ == ContextOneofCase.SurvivorsMonsterKilledCtx)
				{
					survivorsMonsterKilledCtxPb.MergeFrom(SurvivorsMonsterKilledCtx);
				}
				input.ReadMessage((IMessage)(object)survivorsMonsterKilledCtxPb);
				SurvivorsMonsterKilledCtx = survivorsMonsterKilledCtxPb;
				break;
			}
			case 90u:
			{
				SurvivorsGoldenCoinAbosorbedCtxPb survivorsGoldenCoinAbosorbedCtxPb = new SurvivorsGoldenCoinAbosorbedCtxPb();
				if (contextCase_ == ContextOneofCase.SurvivorsGoldenCoinAbosorbedCtx)
				{
					survivorsGoldenCoinAbosorbedCtxPb.MergeFrom(SurvivorsGoldenCoinAbosorbedCtx);
				}
				input.ReadMessage((IMessage)(object)survivorsGoldenCoinAbosorbedCtxPb);
				SurvivorsGoldenCoinAbosorbedCtx = survivorsGoldenCoinAbosorbedCtxPb;
				break;
			}
			case 98u:
			{
				SurvivorsRoleKilledCtxPb survivorsRoleKilledCtxPb = new SurvivorsRoleKilledCtxPb();
				if (contextCase_ == ContextOneofCase.SurvivorsRoleKilledCtx)
				{
					survivorsRoleKilledCtxPb.MergeFrom(SurvivorsRoleKilledCtx);
				}
				input.ReadMessage((IMessage)(object)survivorsRoleKilledCtxPb);
				SurvivorsRoleKilledCtx = survivorsRoleKilledCtxPb;
				break;
			}
			case 106u:
			{
				KurotatoMonsterKilledCtxPb kurotatoMonsterKilledCtxPb = new KurotatoMonsterKilledCtxPb();
				if (contextCase_ == ContextOneofCase.KurotatoMonsterKilledCtxPb)
				{
					kurotatoMonsterKilledCtxPb.MergeFrom(KurotatoMonsterKilledCtxPb);
				}
				input.ReadMessage((IMessage)(object)kurotatoMonsterKilledCtxPb);
				KurotatoMonsterKilledCtxPb = kurotatoMonsterKilledCtxPb;
				break;
			}
			case 114u:
			{
				KurotatoDropAbsorbedCtxPb kurotatoDropAbsorbedCtxPb = new KurotatoDropAbsorbedCtxPb();
				if (contextCase_ == ContextOneofCase.KurotatoDropAbsorbedCtxPb)
				{
					kurotatoDropAbsorbedCtxPb.MergeFrom(KurotatoDropAbsorbedCtxPb);
				}
				input.ReadMessage((IMessage)(object)kurotatoDropAbsorbedCtxPb);
				KurotatoDropAbsorbedCtxPb = kurotatoDropAbsorbedCtxPb;
				break;
			}
			case 122u:
			{
				KurotatoRoleKilledCtxPb kurotatoRoleKilledCtxPb = new KurotatoRoleKilledCtxPb();
				if (contextCase_ == ContextOneofCase.KurotatoRoleKilledCtxPb)
				{
					kurotatoRoleKilledCtxPb.MergeFrom(KurotatoRoleKilledCtxPb);
				}
				input.ReadMessage((IMessage)(object)kurotatoRoleKilledCtxPb);
				KurotatoRoleKilledCtxPb = kurotatoRoleKilledCtxPb;
				break;
			}
			case 130u:
			{
				PinballMonsterKilledCtxPb pinballMonsterKilledCtxPb = new PinballMonsterKilledCtxPb();
				if (contextCase_ == ContextOneofCase.PinballMonsterKilledCtx)
				{
					pinballMonsterKilledCtxPb.MergeFrom(PinballMonsterKilledCtx);
				}
				input.ReadMessage((IMessage)(object)pinballMonsterKilledCtxPb);
				PinballMonsterKilledCtx = pinballMonsterKilledCtxPb;
				break;
			}
			case 138u:
			{
				PinballEntityKilledCtxPb pinballEntityKilledCtxPb = new PinballEntityKilledCtxPb();
				if (contextCase_ == ContextOneofCase.PinballEntityKilledCtx)
				{
					pinballEntityKilledCtxPb.MergeFrom(PinballEntityKilledCtx);
				}
				input.ReadMessage((IMessage)(object)pinballEntityKilledCtxPb);
				PinballEntityKilledCtx = pinballEntityKilledCtxPb;
				break;
			}
			case 146u:
			{
				KurotatoStructureKilledCtxPb kurotatoStructureKilledCtxPb = new KurotatoStructureKilledCtxPb();
				if (contextCase_ == ContextOneofCase.KurotatoStructureKilledCtxPb)
				{
					kurotatoStructureKilledCtxPb.MergeFrom(KurotatoStructureKilledCtxPb);
				}
				input.ReadMessage((IMessage)(object)kurotatoStructureKilledCtxPb);
				KurotatoStructureKilledCtxPb = kurotatoStructureKilledCtxPb;
				break;
			}
			case 154u:
			{
				GPUMonsterKilledCtxPb gPUMonsterKilledCtxPb = new GPUMonsterKilledCtxPb();
				if (contextCase_ == ContextOneofCase.GPUMonsterKilledCtx)
				{
					gPUMonsterKilledCtxPb.MergeFrom(GPUMonsterKilledCtx);
				}
				input.ReadMessage((IMessage)(object)gPUMonsterKilledCtxPb);
				GPUMonsterKilledCtx = gPUMonsterKilledCtxPb;
				break;
			}
			case 162u:
			{
				GPURoleKilledCtxPb gPURoleKilledCtxPb = new GPURoleKilledCtxPb();
				if (contextCase_ == ContextOneofCase.GPURoleKilledCtx)
				{
					gPURoleKilledCtxPb.MergeFrom(GPURoleKilledCtx);
				}
				input.ReadMessage((IMessage)(object)gPURoleKilledCtxPb);
				GPURoleKilledCtx = gPURoleKilledCtxPb;
				break;
			}
			}
		}
	}
}
