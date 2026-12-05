using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleCardDurableEmptyNotify)]
public sealed class PhantomBattleCardDurableEmptyNotify : IMessage<PhantomBattleCardDurableEmptyNotify>, IMessage, IEquatable<PhantomBattleCardDurableEmptyNotify>, IDeepCloneable<PhantomBattleCardDurableEmptyNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CardUidFieldNumber = 15;

	private int cardUid_;

	public const int DealTypeFieldNumber = 14;

	private PhantomBattleCardDurableDealType dealType_;

	public const int CardHeapSizeFieldNumber = 5;

	private int cardHeapSize_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CardUid
	{
		get
		{
			return cardUid_;
		}
		set
		{
			cardUid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardDurableDealType DealType
	{
		get
		{
			return dealType_;
		}
		set
		{
			dealType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CardHeapSize
	{
		get
		{
			return cardHeapSize_;
		}
		set
		{
			cardHeapSize_ = value;
		}
	}

	public static PhantomBattleCardDurableEmptyNotify Create()
	{
		return new PhantomBattleCardDurableEmptyNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardDurableEmptyNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardDurableEmptyNotify(PhantomBattleCardDurableEmptyNotify other)
		: this()
	{
		cardUid_ = other.cardUid_;
		dealType_ = other.dealType_;
		cardHeapSize_ = other.cardHeapSize_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardDurableEmptyNotify Clone()
	{
		return new PhantomBattleCardDurableEmptyNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleCardDurableEmptyNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleCardDurableEmptyNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CardUid != other.CardUid)
		{
			return false;
		}
		if (DealType != other.DealType)
		{
			return false;
		}
		if (CardHeapSize != other.CardHeapSize)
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
		if (CardUid != 0)
		{
			num ^= CardUid.GetHashCode();
		}
		if (DealType != PhantomBattleCardDurableDealType.BackHeap)
		{
			num ^= DealType.GetHashCode();
		}
		if (CardHeapSize != 0)
		{
			num ^= CardHeapSize.GetHashCode();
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
		if (CardHeapSize != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(CardHeapSize);
		}
		if (DealType != PhantomBattleCardDurableDealType.BackHeap)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)DealType);
		}
		if (CardUid != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(CardUid);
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
		if (CardUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardUid);
		}
		if (DealType != PhantomBattleCardDurableDealType.BackHeap)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DealType);
		}
		if (CardHeapSize != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardHeapSize);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleCardDurableEmptyNotify other)
	{
		if (other != null)
		{
			if (other.CardUid != 0)
			{
				CardUid = other.CardUid;
			}
			if (other.DealType != PhantomBattleCardDurableDealType.BackHeap)
			{
				DealType = other.DealType;
			}
			if (other.CardHeapSize != 0)
			{
				CardHeapSize = other.CardHeapSize;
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
			case 40u:
				CardHeapSize = input.ReadInt32();
				break;
			case 112u:
				DealType = (PhantomBattleCardDurableDealType)input.ReadEnum();
				break;
			case 120u:
				CardUid = input.ReadInt32();
				break;
			}
		}
	}
}
