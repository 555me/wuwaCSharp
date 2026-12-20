using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RecallItemRewardNotify)]
public sealed class RecallItemRewardNotify : IMessage<RecallItemRewardNotify>, IMessage, IEquatable<RecallItemRewardNotify>, IDeepCloneable<RecallItemRewardNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RecallIdFieldNumber = 11;

	private int recallId_;

	public const int DropIdFieldNumber = 7;

	private int dropId_;

	public const int ReasonFieldNumber = 15;

	private int reason_;

	public const int RewardItemsFieldNumber = 9;

	private static readonly FieldCodec<RewardItemInfo> _repeated_rewardItems_codec = FieldCodec.ForMessage<RewardItemInfo>(74u, RewardItemInfo.Parser);

	private readonly RepeatedField<RewardItemInfo> rewardItems_ = new RepeatedField<RewardItemInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RecallId
	{
		get
		{
			return recallId_;
		}
		set
		{
			recallId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DropId
	{
		get
		{
			return dropId_;
		}
		set
		{
			dropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Reason
	{
		get
		{
			return reason_;
		}
		set
		{
			reason_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RewardItemInfo> RewardItems => rewardItems_;

	public static RecallItemRewardNotify Create()
	{
		return new RecallItemRewardNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallItemRewardNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallItemRewardNotify(RecallItemRewardNotify other)
		: this()
	{
		recallId_ = other.recallId_;
		dropId_ = other.dropId_;
		reason_ = other.reason_;
		rewardItems_ = other.rewardItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallItemRewardNotify Clone()
	{
		return new RecallItemRewardNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RecallItemRewardNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RecallItemRewardNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RecallId != other.RecallId)
		{
			return false;
		}
		if (DropId != other.DropId)
		{
			return false;
		}
		if (Reason != other.Reason)
		{
			return false;
		}
		if (!rewardItems_.Equals(other.rewardItems_))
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
		if (RecallId != 0)
		{
			num ^= RecallId.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
		}
		if (Reason != 0)
		{
			num ^= Reason.GetHashCode();
		}
		num ^= ((object)rewardItems_).GetHashCode();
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
		if (DropId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(DropId);
		}
		rewardItems_.WriteTo(ref output, _repeated_rewardItems_codec);
		if (RecallId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(RecallId);
		}
		if (Reason != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(Reason);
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
		if (RecallId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecallId);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (Reason != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reason);
		}
		num += rewardItems_.CalculateSize(_repeated_rewardItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RecallItemRewardNotify other)
	{
		if (other != null)
		{
			if (other.RecallId != 0)
			{
				RecallId = other.RecallId;
			}
			if (other.DropId != 0)
			{
				DropId = other.DropId;
			}
			if (other.Reason != 0)
			{
				Reason = other.Reason;
			}
			rewardItems_.Add((IEnumerable<RewardItemInfo>)other.rewardItems_);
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
				DropId = input.ReadInt32();
				break;
			case 74u:
				rewardItems_.AddEntriesFrom(ref input, _repeated_rewardItems_codec);
				break;
			case 88u:
				RecallId = input.ReadInt32();
				break;
			case 120u:
				Reason = input.ReadInt32();
				break;
			}
		}
	}
}
