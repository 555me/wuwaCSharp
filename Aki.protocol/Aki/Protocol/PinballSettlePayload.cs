using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PinballSettlePayload : IMessage<PinballSettlePayload>, IMessage, IEquatable<PinballSettlePayload>, IDeepCloneable<PinballSettlePayload>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RolePbsFieldNumber = 1;

	private static readonly FieldCodec<PinballResultRolePb> _repeated_rolePbs_codec = FieldCodec.ForMessage<PinballResultRolePb>(10u, PinballResultRolePb.Parser);

	private readonly RepeatedField<PinballResultRolePb> rolePbs_ = new RepeatedField<PinballResultRolePb>();

	public const int ScoreFieldNumber = 2;

	private int score_;

	public const int DashTimesFieldNumber = 3;

	private int dashTimes_;

	public const int BossSkillTimesFieldNumber = 4;

	private int bossSkillTimes_;

	public const int FullEnergyTimesFieldNumber = 5;

	private int fullEnergyTimes_;

	public const int AttackTimesFieldNumber = 6;

	private int attackTimes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PinballResultRolePb> RolePbs => rolePbs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Score
	{
		get
		{
			return score_;
		}
		set
		{
			score_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DashTimes
	{
		get
		{
			return dashTimes_;
		}
		set
		{
			dashTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BossSkillTimes
	{
		get
		{
			return bossSkillTimes_;
		}
		set
		{
			bossSkillTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FullEnergyTimes
	{
		get
		{
			return fullEnergyTimes_;
		}
		set
		{
			fullEnergyTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AttackTimes
	{
		get
		{
			return attackTimes_;
		}
		set
		{
			attackTimes_ = value;
		}
	}

	public static PinballSettlePayload Create()
	{
		return new PinballSettlePayload();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballSettlePayload()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballSettlePayload(PinballSettlePayload other)
		: this()
	{
		rolePbs_ = other.rolePbs_.Clone();
		score_ = other.score_;
		dashTimes_ = other.dashTimes_;
		bossSkillTimes_ = other.bossSkillTimes_;
		fullEnergyTimes_ = other.fullEnergyTimes_;
		attackTimes_ = other.attackTimes_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballSettlePayload Clone()
	{
		return new PinballSettlePayload(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PinballSettlePayload);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PinballSettlePayload other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!rolePbs_.Equals(other.rolePbs_))
		{
			return false;
		}
		if (Score != other.Score)
		{
			return false;
		}
		if (DashTimes != other.DashTimes)
		{
			return false;
		}
		if (BossSkillTimes != other.BossSkillTimes)
		{
			return false;
		}
		if (FullEnergyTimes != other.FullEnergyTimes)
		{
			return false;
		}
		if (AttackTimes != other.AttackTimes)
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
		num ^= ((object)rolePbs_).GetHashCode();
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (DashTimes != 0)
		{
			num ^= DashTimes.GetHashCode();
		}
		if (BossSkillTimes != 0)
		{
			num ^= BossSkillTimes.GetHashCode();
		}
		if (FullEnergyTimes != 0)
		{
			num ^= FullEnergyTimes.GetHashCode();
		}
		if (AttackTimes != 0)
		{
			num ^= AttackTimes.GetHashCode();
		}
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
		rolePbs_.WriteTo(ref output, _repeated_rolePbs_codec);
		if (Score != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Score);
		}
		if (DashTimes != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(DashTimes);
		}
		if (BossSkillTimes != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(BossSkillTimes);
		}
		if (FullEnergyTimes != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(FullEnergyTimes);
		}
		if (AttackTimes != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(AttackTimes);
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
		num += rolePbs_.CalculateSize(_repeated_rolePbs_codec);
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (DashTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DashTimes);
		}
		if (BossSkillTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossSkillTimes);
		}
		if (FullEnergyTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FullEnergyTimes);
		}
		if (AttackTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttackTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PinballSettlePayload other)
	{
		if (other != null)
		{
			rolePbs_.Add((IEnumerable<PinballResultRolePb>)other.rolePbs_);
			if (other.Score != 0)
			{
				Score = other.Score;
			}
			if (other.DashTimes != 0)
			{
				DashTimes = other.DashTimes;
			}
			if (other.BossSkillTimes != 0)
			{
				BossSkillTimes = other.BossSkillTimes;
			}
			if (other.FullEnergyTimes != 0)
			{
				FullEnergyTimes = other.FullEnergyTimes;
			}
			if (other.AttackTimes != 0)
			{
				AttackTimes = other.AttackTimes;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
				rolePbs_.AddEntriesFrom(ref input, _repeated_rolePbs_codec);
				break;
			case 16u:
				Score = input.ReadInt32();
				break;
			case 24u:
				DashTimes = input.ReadInt32();
				break;
			case 32u:
				BossSkillTimes = input.ReadInt32();
				break;
			case 40u:
				FullEnergyTimes = input.ReadInt32();
				break;
			case 48u:
				AttackTimes = input.ReadInt32();
				break;
			}
		}
	}
}
