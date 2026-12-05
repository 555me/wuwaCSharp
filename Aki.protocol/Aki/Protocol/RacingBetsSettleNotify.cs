using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RacingBetsSettleNotify)]
public sealed class RacingBetsSettleNotify : IMessage<RacingBetsSettleNotify>, IMessage, IEquatable<RacingBetsSettleNotify>, IDeepCloneable<RacingBetsSettleNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 2;

	private int activityId_;

	public const int LegMatchIdFieldNumber = 9;

	private int legMatchId_;

	public const int DangoRankFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_dangoRank_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> dangoRank_ = new RepeatedField<int>();

	public const int SelfOddsDangoIdFieldNumber = 10;

	private int selfOddsDangoId_;

	public const int RewardFundsFieldNumber = 13;

	private int rewardFunds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LegMatchId
	{
		get
		{
			return legMatchId_;
		}
		set
		{
			legMatchId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DangoRank => dangoRank_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SelfOddsDangoId
	{
		get
		{
			return selfOddsDangoId_;
		}
		set
		{
			selfOddsDangoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RewardFunds
	{
		get
		{
			return rewardFunds_;
		}
		set
		{
			rewardFunds_ = value;
		}
	}

	public static RacingBetsSettleNotify Create()
	{
		return new RacingBetsSettleNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsSettleNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsSettleNotify(RacingBetsSettleNotify other)
		: this()
	{
		activityId_ = other.activityId_;
		legMatchId_ = other.legMatchId_;
		dangoRank_ = other.dangoRank_.Clone();
		selfOddsDangoId_ = other.selfOddsDangoId_;
		rewardFunds_ = other.rewardFunds_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsSettleNotify Clone()
	{
		return new RacingBetsSettleNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetsSettleNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetsSettleNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (LegMatchId != other.LegMatchId)
		{
			return false;
		}
		if (!dangoRank_.Equals(other.dangoRank_))
		{
			return false;
		}
		if (SelfOddsDangoId != other.SelfOddsDangoId)
		{
			return false;
		}
		if (RewardFunds != other.RewardFunds)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (LegMatchId != 0)
		{
			num ^= LegMatchId.GetHashCode();
		}
		num ^= ((object)dangoRank_).GetHashCode();
		if (SelfOddsDangoId != 0)
		{
			num ^= SelfOddsDangoId.GetHashCode();
		}
		if (RewardFunds != 0)
		{
			num ^= RewardFunds.GetHashCode();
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
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ActivityId);
		}
		if (LegMatchId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(LegMatchId);
		}
		if (SelfOddsDangoId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(SelfOddsDangoId);
		}
		if (RewardFunds != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(RewardFunds);
		}
		dangoRank_.WriteTo(ref output, _repeated_dangoRank_codec);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (LegMatchId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LegMatchId);
		}
		num += dangoRank_.CalculateSize(_repeated_dangoRank_codec);
		if (SelfOddsDangoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelfOddsDangoId);
		}
		if (RewardFunds != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardFunds);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RacingBetsSettleNotify other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.LegMatchId != 0)
			{
				LegMatchId = other.LegMatchId;
			}
			dangoRank_.Add((IEnumerable<int>)other.dangoRank_);
			if (other.SelfOddsDangoId != 0)
			{
				SelfOddsDangoId = other.SelfOddsDangoId;
			}
			if (other.RewardFunds != 0)
			{
				RewardFunds = other.RewardFunds;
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
			case 16u:
				ActivityId = input.ReadInt32();
				break;
			case 72u:
				LegMatchId = input.ReadInt32();
				break;
			case 80u:
				SelfOddsDangoId = input.ReadInt32();
				break;
			case 104u:
				RewardFunds = input.ReadInt32();
				break;
			case 112u:
			case 114u:
				dangoRank_.AddEntriesFrom(ref input, _repeated_dangoRank_codec);
				break;
			}
		}
	}
}
