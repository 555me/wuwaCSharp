using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SheriffAnomalyInfo : IMessage<SheriffAnomalyInfo>, IMessage, IEquatable<SheriffAnomalyInfo>, IDeepCloneable<SheriffAnomalyInfo>, IBufferMessage
{
	private static readonly MessageParser<SheriffAnomalyInfo> _parser = new MessageParser<SheriffAnomalyInfo>((Func<SheriffAnomalyInfo>)(() => new SheriffAnomalyInfo()));

	private UnknownFieldSet _unknownFields;

	public const int AnomalyIdFieldNumber = 1;

	private int anomalyId_;

	public const int ClueIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_clueIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> clueIds_ = new RepeatedField<int>();

	public const int ProgressIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_progressIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> progressIds_ = new RepeatedField<int>();

	public const int EndingIdFieldNumber = 4;

	private int endingId_;

	public const int CompleteTimeFieldNumber = 5;

	private long completeTime_;

	public const int IsActivatedFieldNumber = 6;

	private bool isActivated_;

	public const int IsUnlockedFieldNumber = 7;

	private bool isUnlocked_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SheriffAnomalyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AnomalyId
	{
		get
		{
			return anomalyId_;
		}
		set
		{
			anomalyId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ClueIds => clueIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ProgressIds => progressIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EndingId
	{
		get
		{
			return endingId_;
		}
		set
		{
			endingId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CompleteTime
	{
		get
		{
			return completeTime_;
		}
		set
		{
			completeTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsActivated
	{
		get
		{
			return isActivated_;
		}
		set
		{
			isActivated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsUnlocked
	{
		get
		{
			return isUnlocked_;
		}
		set
		{
			isUnlocked_ = value;
		}
	}

	public static SheriffAnomalyInfo Create()
	{
		return new SheriffAnomalyInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SheriffAnomalyInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SheriffAnomalyInfo(SheriffAnomalyInfo other)
		: this()
	{
		anomalyId_ = other.anomalyId_;
		clueIds_ = other.clueIds_.Clone();
		progressIds_ = other.progressIds_.Clone();
		endingId_ = other.endingId_;
		completeTime_ = other.completeTime_;
		isActivated_ = other.isActivated_;
		isUnlocked_ = other.isUnlocked_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SheriffAnomalyInfo Clone()
	{
		return new SheriffAnomalyInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SheriffAnomalyInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SheriffAnomalyInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AnomalyId != other.AnomalyId)
		{
			return false;
		}
		if (!clueIds_.Equals(other.clueIds_))
		{
			return false;
		}
		if (!progressIds_.Equals(other.progressIds_))
		{
			return false;
		}
		if (EndingId != other.EndingId)
		{
			return false;
		}
		if (CompleteTime != other.CompleteTime)
		{
			return false;
		}
		if (IsActivated != other.IsActivated)
		{
			return false;
		}
		if (IsUnlocked != other.IsUnlocked)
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
		if (AnomalyId != 0)
		{
			num ^= AnomalyId.GetHashCode();
		}
		num ^= ((object)clueIds_).GetHashCode();
		num ^= ((object)progressIds_).GetHashCode();
		if (EndingId != 0)
		{
			num ^= EndingId.GetHashCode();
		}
		if (CompleteTime != 0L)
		{
			num ^= CompleteTime.GetHashCode();
		}
		if (IsActivated)
		{
			num ^= IsActivated.GetHashCode();
		}
		if (IsUnlocked)
		{
			num ^= IsUnlocked.GetHashCode();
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
		if (AnomalyId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(AnomalyId);
		}
		clueIds_.WriteTo(ref output, _repeated_clueIds_codec);
		progressIds_.WriteTo(ref output, _repeated_progressIds_codec);
		if (EndingId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(EndingId);
		}
		if (CompleteTime != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(CompleteTime);
		}
		if (IsActivated)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(IsActivated);
		}
		if (IsUnlocked)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(IsUnlocked);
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
		if (AnomalyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AnomalyId);
		}
		num += clueIds_.CalculateSize(_repeated_clueIds_codec);
		num += progressIds_.CalculateSize(_repeated_progressIds_codec);
		if (EndingId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndingId);
		}
		if (CompleteTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CompleteTime);
		}
		if (IsActivated)
		{
			num += 2;
		}
		if (IsUnlocked)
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
	public void MergeFrom(SheriffAnomalyInfo other)
	{
		if (other != null)
		{
			if (other.AnomalyId != 0)
			{
				AnomalyId = other.AnomalyId;
			}
			clueIds_.Add((IEnumerable<int>)other.clueIds_);
			progressIds_.Add((IEnumerable<int>)other.progressIds_);
			if (other.EndingId != 0)
			{
				EndingId = other.EndingId;
			}
			if (other.CompleteTime != 0L)
			{
				CompleteTime = other.CompleteTime;
			}
			if (other.IsActivated)
			{
				IsActivated = other.IsActivated;
			}
			if (other.IsUnlocked)
			{
				IsUnlocked = other.IsUnlocked;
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
				AnomalyId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				clueIds_.AddEntriesFrom(ref input, _repeated_clueIds_codec);
				break;
			case 24u:
			case 26u:
				progressIds_.AddEntriesFrom(ref input, _repeated_progressIds_codec);
				break;
			case 32u:
				EndingId = input.ReadInt32();
				break;
			case 40u:
				CompleteTime = input.ReadInt64();
				break;
			case 48u:
				IsActivated = input.ReadBool();
				break;
			case 56u:
				IsUnlocked = input.ReadBool();
				break;
			}
		}
	}
}
