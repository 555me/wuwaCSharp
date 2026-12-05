using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PayGiftSuccessNotify)]
public sealed class PayGiftSuccessNotify : IMessage<PayGiftSuccessNotify>, IMessage, IEquatable<PayGiftSuccessNotify>, IDeepCloneable<PayGiftSuccessNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 14;

	private int id_;

	public const int ReceiptIdFieldNumber = 3;

	private string receiptId_ = "";

	public const int ItemIdFieldNumber = 5;

	private int itemId_;

	public const int ItemCountFieldNumber = 11;

	private int itemCount_;

	public const int PayGiftInfoFieldNumber = 15;

	private PayGiftInfo payGiftInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ReceiptId
	{
		get
		{
			return receiptId_;
		}
		set
		{
			receiptId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemId
	{
		get
		{
			return itemId_;
		}
		set
		{
			itemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemCount
	{
		get
		{
			return itemCount_;
		}
		set
		{
			itemCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayGiftInfo PayGiftInfo
	{
		get
		{
			return payGiftInfo_;
		}
		set
		{
			payGiftInfo_ = value;
		}
	}

	public static PayGiftSuccessNotify Create()
	{
		return new PayGiftSuccessNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayGiftSuccessNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayGiftSuccessNotify(PayGiftSuccessNotify other)
		: this()
	{
		id_ = other.id_;
		receiptId_ = other.receiptId_;
		itemId_ = other.itemId_;
		itemCount_ = other.itemCount_;
		payGiftInfo_ = ((other.payGiftInfo_ != null) ? other.payGiftInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayGiftSuccessNotify Clone()
	{
		return new PayGiftSuccessNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PayGiftSuccessNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PayGiftSuccessNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (ReceiptId != other.ReceiptId)
		{
			return false;
		}
		if (ItemId != other.ItemId)
		{
			return false;
		}
		if (ItemCount != other.ItemCount)
		{
			return false;
		}
		if (!object.Equals(PayGiftInfo, other.PayGiftInfo))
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (ReceiptId.Length != 0)
		{
			num ^= ReceiptId.GetHashCode();
		}
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (ItemCount != 0)
		{
			num ^= ItemCount.GetHashCode();
		}
		if (payGiftInfo_ != null)
		{
			num ^= PayGiftInfo.GetHashCode();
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
		if (ReceiptId.Length != 0)
		{
			output.WriteRawTag((byte)26);
			output.WriteString(ReceiptId);
		}
		if (ItemId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(ItemId);
		}
		if (ItemCount != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(ItemCount);
		}
		if (Id != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(Id);
		}
		if (payGiftInfo_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)PayGiftInfo);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (ReceiptId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ReceiptId);
		}
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (ItemCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemCount);
		}
		if (payGiftInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PayGiftInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PayGiftSuccessNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Id != 0)
		{
			Id = other.Id;
		}
		if (other.ReceiptId.Length != 0)
		{
			ReceiptId = other.ReceiptId;
		}
		if (other.ItemId != 0)
		{
			ItemId = other.ItemId;
		}
		if (other.ItemCount != 0)
		{
			ItemCount = other.ItemCount;
		}
		if (other.payGiftInfo_ != null)
		{
			if (payGiftInfo_ == null)
			{
				PayGiftInfo = new PayGiftInfo();
			}
			PayGiftInfo.MergeFrom(other.PayGiftInfo);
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
			case 26u:
				ReceiptId = input.ReadString();
				break;
			case 40u:
				ItemId = input.ReadInt32();
				break;
			case 88u:
				ItemCount = input.ReadInt32();
				break;
			case 112u:
				Id = input.ReadInt32();
				break;
			case 122u:
				if (payGiftInfo_ == null)
				{
					PayGiftInfo = new PayGiftInfo();
				}
				input.ReadMessage((IMessage)(object)PayGiftInfo);
				break;
			}
		}
	}
}
