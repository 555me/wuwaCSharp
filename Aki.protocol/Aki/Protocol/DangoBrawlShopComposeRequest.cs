using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DangoBrawlShopComposeRequest)]
public sealed class DangoBrawlShopComposeRequest : IMessage<DangoBrawlShopComposeRequest>, IMessage, IEquatable<DangoBrawlShopComposeRequest>, IDeepCloneable<DangoBrawlShopComposeRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ItemUidsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_itemUids_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> itemUids_ = new RepeatedField<int>();

	public const int ToBenchFieldNumber = 3;

	private bool toBench_;

	public const int SlotFieldNumber = 1;

	private DangoBrawlBagSlotInfo slot_;

	public const int DangoBrawlItemComposeIdFieldNumber = 6;

	private int dangoBrawlItemComposeId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ItemUids => itemUids_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ToBench
	{
		get
		{
			return toBench_;
		}
		set
		{
			toBench_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlBagSlotInfo Slot
	{
		get
		{
			return slot_;
		}
		set
		{
			slot_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DangoBrawlItemComposeId
	{
		get
		{
			return dangoBrawlItemComposeId_;
		}
		set
		{
			dangoBrawlItemComposeId_ = value;
		}
	}

	public static DangoBrawlShopComposeRequest Create()
	{
		return new DangoBrawlShopComposeRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlShopComposeRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlShopComposeRequest(DangoBrawlShopComposeRequest other)
		: this()
	{
		itemUids_ = other.itemUids_.Clone();
		toBench_ = other.toBench_;
		slot_ = ((other.slot_ != null) ? other.slot_.Clone() : null);
		dangoBrawlItemComposeId_ = other.dangoBrawlItemComposeId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlShopComposeRequest Clone()
	{
		return new DangoBrawlShopComposeRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlShopComposeRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlShopComposeRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!itemUids_.Equals(other.itemUids_))
		{
			return false;
		}
		if (ToBench != other.ToBench)
		{
			return false;
		}
		if (!object.Equals(Slot, other.Slot))
		{
			return false;
		}
		if (DangoBrawlItemComposeId != other.DangoBrawlItemComposeId)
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
		num ^= ((object)itemUids_).GetHashCode();
		if (ToBench)
		{
			num ^= ToBench.GetHashCode();
		}
		if (slot_ != null)
		{
			num ^= Slot.GetHashCode();
		}
		if (DangoBrawlItemComposeId != 0)
		{
			num ^= DangoBrawlItemComposeId.GetHashCode();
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
		if (slot_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)Slot);
		}
		if (ToBench)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(ToBench);
		}
		if (DangoBrawlItemComposeId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(DangoBrawlItemComposeId);
		}
		itemUids_.WriteTo(ref output, _repeated_itemUids_codec);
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
		num += itemUids_.CalculateSize(_repeated_itemUids_codec);
		if (ToBench)
		{
			num += 2;
		}
		if (slot_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Slot);
		}
		if (DangoBrawlItemComposeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DangoBrawlItemComposeId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlShopComposeRequest other)
	{
		if (other == null)
		{
			return;
		}
		itemUids_.Add((IEnumerable<int>)other.itemUids_);
		if (other.ToBench)
		{
			ToBench = other.ToBench;
		}
		if (other.slot_ != null)
		{
			if (slot_ == null)
			{
				Slot = new DangoBrawlBagSlotInfo();
			}
			Slot.MergeFrom(other.Slot);
		}
		if (other.DangoBrawlItemComposeId != 0)
		{
			DangoBrawlItemComposeId = other.DangoBrawlItemComposeId;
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
				if (slot_ == null)
				{
					Slot = new DangoBrawlBagSlotInfo();
				}
				input.ReadMessage((IMessage)(object)Slot);
				break;
			case 24u:
				ToBench = input.ReadBool();
				break;
			case 48u:
				DangoBrawlItemComposeId = input.ReadInt32();
				break;
			case 104u:
			case 106u:
				itemUids_.AddEntriesFrom(ref input, _repeated_itemUids_codec);
				break;
			}
		}
	}
}
