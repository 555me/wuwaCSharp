using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DangoBrawlShopBuyRequest)]
public sealed class DangoBrawlShopBuyRequest : IMessage<DangoBrawlShopBuyRequest>, IMessage, IEquatable<DangoBrawlShopBuyRequest>, IDeepCloneable<DangoBrawlShopBuyRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SlotUidFieldNumber = 9;

	private int slotUid_;

	public const int ToBenchFieldNumber = 5;

	private bool toBench_;

	public const int SlotFieldNumber = 10;

	private DangoBrawlBagSlotInfo slot_;

	public const int ToBenchUidsFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_toBenchUids_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> toBenchUids_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SlotUid
	{
		get
		{
			return slotUid_;
		}
		set
		{
			slotUid_ = value;
		}
	}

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
	public RepeatedField<int> ToBenchUids => toBenchUids_;

	public static DangoBrawlShopBuyRequest Create()
	{
		return new DangoBrawlShopBuyRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlShopBuyRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlShopBuyRequest(DangoBrawlShopBuyRequest other)
		: this()
	{
		slotUid_ = other.slotUid_;
		toBench_ = other.toBench_;
		slot_ = ((other.slot_ != null) ? other.slot_.Clone() : null);
		toBenchUids_ = other.toBenchUids_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlShopBuyRequest Clone()
	{
		return new DangoBrawlShopBuyRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlShopBuyRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlShopBuyRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SlotUid != other.SlotUid)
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
		if (!toBenchUids_.Equals(other.toBenchUids_))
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
		if (SlotUid != 0)
		{
			num ^= SlotUid.GetHashCode();
		}
		if (ToBench)
		{
			num ^= ToBench.GetHashCode();
		}
		if (slot_ != null)
		{
			num ^= Slot.GetHashCode();
		}
		num ^= ((object)toBenchUids_).GetHashCode();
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
		if (ToBench)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(ToBench);
		}
		if (SlotUid != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(SlotUid);
		}
		if (slot_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)Slot);
		}
		toBenchUids_.WriteTo(ref output, _repeated_toBenchUids_codec);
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
		if (SlotUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotUid);
		}
		if (ToBench)
		{
			num += 2;
		}
		if (slot_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Slot);
		}
		num += toBenchUids_.CalculateSize(_repeated_toBenchUids_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlShopBuyRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SlotUid != 0)
		{
			SlotUid = other.SlotUid;
		}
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
		toBenchUids_.Add((IEnumerable<int>)other.toBenchUids_);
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
			case 40u:
				ToBench = input.ReadBool();
				break;
			case 72u:
				SlotUid = input.ReadInt32();
				break;
			case 82u:
				if (slot_ == null)
				{
					Slot = new DangoBrawlBagSlotInfo();
				}
				input.ReadMessage((IMessage)(object)Slot);
				break;
			case 96u:
			case 98u:
				toBenchUids_.AddEntriesFrom(ref input, _repeated_toBenchUids_codec);
				break;
			}
		}
	}
}
