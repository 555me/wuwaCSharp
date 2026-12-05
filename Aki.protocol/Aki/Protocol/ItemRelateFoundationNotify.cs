using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ItemRelateFoundationNotify)]
public sealed class ItemRelateFoundationNotify : IMessage<ItemRelateFoundationNotify>, IMessage, IEquatable<ItemRelateFoundationNotify>, IDeepCloneable<ItemRelateFoundationNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FoundationEntityIdFieldNumber = 4;

	private long foundationEntityId_;

	public const int ItemEntityIdFieldNumber = 15;

	private long itemEntityId_;

	public const int InstIdFieldNumber = 8;

	private int instId_;

	public const int MatchIndexFieldNumber = 14;

	private int matchIndex_;

	public const int ReasonFieldNumber = 10;

	private ItemRelateFoundationReason reason_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FoundationEntityId
	{
		get
		{
			return foundationEntityId_;
		}
		set
		{
			foundationEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ItemEntityId
	{
		get
		{
			return itemEntityId_;
		}
		set
		{
			itemEntityId_ = value;
		}
	}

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
	public int MatchIndex
	{
		get
		{
			return matchIndex_;
		}
		set
		{
			matchIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemRelateFoundationReason Reason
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

	public static ItemRelateFoundationNotify Create()
	{
		return new ItemRelateFoundationNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemRelateFoundationNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemRelateFoundationNotify(ItemRelateFoundationNotify other)
		: this()
	{
		foundationEntityId_ = other.foundationEntityId_;
		itemEntityId_ = other.itemEntityId_;
		instId_ = other.instId_;
		matchIndex_ = other.matchIndex_;
		reason_ = other.reason_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemRelateFoundationNotify Clone()
	{
		return new ItemRelateFoundationNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ItemRelateFoundationNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ItemRelateFoundationNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FoundationEntityId != other.FoundationEntityId)
		{
			return false;
		}
		if (ItemEntityId != other.ItemEntityId)
		{
			return false;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (MatchIndex != other.MatchIndex)
		{
			return false;
		}
		if (Reason != other.Reason)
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
		if (FoundationEntityId != 0L)
		{
			num ^= FoundationEntityId.GetHashCode();
		}
		if (ItemEntityId != 0L)
		{
			num ^= ItemEntityId.GetHashCode();
		}
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		if (MatchIndex != 0)
		{
			num ^= MatchIndex.GetHashCode();
		}
		if (Reason != ItemRelateFoundationReason.Normal)
		{
			num ^= Reason.GetHashCode();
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
		if (FoundationEntityId != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(FoundationEntityId);
		}
		if (InstId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(InstId);
		}
		if (Reason != ItemRelateFoundationReason.Normal)
		{
			output.WriteRawTag((byte)80);
			output.WriteEnum((int)Reason);
		}
		if (MatchIndex != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(MatchIndex);
		}
		if (ItemEntityId != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(ItemEntityId);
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
		if (FoundationEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FoundationEntityId);
		}
		if (ItemEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ItemEntityId);
		}
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (MatchIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MatchIndex);
		}
		if (Reason != ItemRelateFoundationReason.Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Reason);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ItemRelateFoundationNotify other)
	{
		if (other != null)
		{
			if (other.FoundationEntityId != 0L)
			{
				FoundationEntityId = other.FoundationEntityId;
			}
			if (other.ItemEntityId != 0L)
			{
				ItemEntityId = other.ItemEntityId;
			}
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			if (other.MatchIndex != 0)
			{
				MatchIndex = other.MatchIndex;
			}
			if (other.Reason != ItemRelateFoundationReason.Normal)
			{
				Reason = other.Reason;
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
			case 32u:
				FoundationEntityId = input.ReadInt64();
				break;
			case 64u:
				InstId = input.ReadInt32();
				break;
			case 80u:
				Reason = (ItemRelateFoundationReason)input.ReadEnum();
				break;
			case 112u:
				MatchIndex = input.ReadInt32();
				break;
			case 120u:
				ItemEntityId = input.ReadInt64();
				break;
			}
		}
	}
}
