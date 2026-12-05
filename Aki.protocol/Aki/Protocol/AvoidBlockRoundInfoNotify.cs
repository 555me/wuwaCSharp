using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AvoidBlockRoundInfoNotify)]
public sealed class AvoidBlockRoundInfoNotify : IMessage<AvoidBlockRoundInfoNotify>, IMessage, IEquatable<AvoidBlockRoundInfoNotify>, IDeepCloneable<AvoidBlockRoundInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InstIdFieldNumber = 8;

	private int instId_;

	public const int HistoryScoreFieldNumber = 15;

	private int historyScore_;

	public const int RewardIdFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_rewardId_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> rewardId_ = new RepeatedField<int>();

	public const int HistoryPassFieldNumber = 13;

	private bool historyPass_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstId
	{
		get
		{
			return instId_;
		}
		set
		{
			instId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HistoryScore
	{
		get
		{
			return historyScore_;
		}
		set
		{
			historyScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RewardId => rewardId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HistoryPass
	{
		get
		{
			return historyPass_;
		}
		set
		{
			historyPass_ = value;
		}
	}

	public static AvoidBlockRoundInfoNotify Create()
	{
		return new AvoidBlockRoundInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AvoidBlockRoundInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AvoidBlockRoundInfoNotify(AvoidBlockRoundInfoNotify other)
		: this()
	{
		instId_ = other.instId_;
		historyScore_ = other.historyScore_;
		rewardId_ = other.rewardId_.Clone();
		historyPass_ = other.historyPass_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AvoidBlockRoundInfoNotify Clone()
	{
		return new AvoidBlockRoundInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AvoidBlockRoundInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AvoidBlockRoundInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (HistoryScore != other.HistoryScore)
		{
			return false;
		}
		if (!rewardId_.Equals(other.rewardId_))
		{
			return false;
		}
		if (HistoryPass != other.HistoryPass)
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
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		if (HistoryScore != 0)
		{
			num ^= HistoryScore.GetHashCode();
		}
		num ^= ((object)rewardId_).GetHashCode();
		if (HistoryPass)
		{
			num ^= HistoryPass.GetHashCode();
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
		rewardId_.WriteTo(ref output, _repeated_rewardId_codec);
		if (InstId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(InstId);
		}
		if (HistoryPass)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(HistoryPass);
		}
		if (HistoryScore != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(HistoryScore);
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
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (HistoryScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HistoryScore);
		}
		num += rewardId_.CalculateSize(_repeated_rewardId_codec);
		if (HistoryPass)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AvoidBlockRoundInfoNotify other)
	{
		if (other != null)
		{
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			if (other.HistoryScore != 0)
			{
				HistoryScore = other.HistoryScore;
			}
			rewardId_.Add((IEnumerable<int>)other.rewardId_);
			if (other.HistoryPass)
			{
				HistoryPass = other.HistoryPass;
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
			case 8u:
			case 10u:
				rewardId_.AddEntriesFrom(ref input, _repeated_rewardId_codec);
				break;
			case 64u:
				InstId = input.ReadInt32();
				break;
			case 104u:
				HistoryPass = input.ReadBool();
				break;
			case 120u:
				HistoryScore = input.ReadInt32();
				break;
			}
		}
	}
}
