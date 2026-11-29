using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DropCatchLevelRewardRequest)]
public sealed class DropCatchLevelRewardRequest : IMessage<DropCatchLevelRewardRequest>, IMessage, IEquatable<DropCatchLevelRewardRequest>, IDeepCloneable<DropCatchLevelRewardRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DropCatchIdFieldNumber = 7;

	private int dropCatchId_;

	public const int RewardIdxsFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_rewardIdxs_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> rewardIdxs_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DropCatchId
	{
		get
		{
			return dropCatchId_;
		}
		set
		{
			dropCatchId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RewardIdxs => rewardIdxs_;

	public static DropCatchLevelRewardRequest Create()
	{
		return new DropCatchLevelRewardRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DropCatchLevelRewardRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DropCatchLevelRewardRequest(DropCatchLevelRewardRequest other)
		: this()
	{
		dropCatchId_ = other.dropCatchId_;
		rewardIdxs_ = other.rewardIdxs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DropCatchLevelRewardRequest Clone()
	{
		return new DropCatchLevelRewardRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DropCatchLevelRewardRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DropCatchLevelRewardRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DropCatchId != other.DropCatchId)
		{
			return false;
		}
		if (!rewardIdxs_.Equals(other.rewardIdxs_))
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
		if (DropCatchId != 0)
		{
			num ^= DropCatchId.GetHashCode();
		}
		num ^= ((object)rewardIdxs_).GetHashCode();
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
		if (DropCatchId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(DropCatchId);
		}
		rewardIdxs_.WriteTo(ref output, _repeated_rewardIdxs_codec);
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
		if (DropCatchId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropCatchId);
		}
		num += rewardIdxs_.CalculateSize(_repeated_rewardIdxs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DropCatchLevelRewardRequest other)
	{
		if (other != null)
		{
			if (other.DropCatchId != 0)
			{
				DropCatchId = other.DropCatchId;
			}
			rewardIdxs_.Add((IEnumerable<int>)other.rewardIdxs_);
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
			case 56u:
				DropCatchId = input.ReadInt32();
				break;
			case 112u:
			case 114u:
				rewardIdxs_.AddEntriesFrom(ref input, _repeated_rewardIdxs_codec);
				break;
			}
		}
	}
}
