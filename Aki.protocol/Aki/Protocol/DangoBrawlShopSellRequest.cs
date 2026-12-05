using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DangoBrawlShopSellRequest)]
public sealed class DangoBrawlShopSellRequest : IMessage<DangoBrawlShopSellRequest>, IMessage, IEquatable<DangoBrawlShopSellRequest>, IDeepCloneable<DangoBrawlShopSellRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ItemUidFieldNumber = 13;

	private int itemUid_;

	public const int FromBenchFieldNumber = 3;

	private bool fromBench_;

	public const int ToBenchUidsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_toBenchUids_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> toBenchUids_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemUid
	{
		get
		{
			return itemUid_;
		}
		set
		{
			itemUid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FromBench
	{
		get
		{
			return fromBench_;
		}
		set
		{
			fromBench_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ToBenchUids => toBenchUids_;

	public static DangoBrawlShopSellRequest Create()
	{
		return new DangoBrawlShopSellRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlShopSellRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlShopSellRequest(DangoBrawlShopSellRequest other)
		: this()
	{
		itemUid_ = other.itemUid_;
		fromBench_ = other.fromBench_;
		toBenchUids_ = other.toBenchUids_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlShopSellRequest Clone()
	{
		return new DangoBrawlShopSellRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlShopSellRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlShopSellRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ItemUid != other.ItemUid)
		{
			return false;
		}
		if (FromBench != other.FromBench)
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
		if (ItemUid != 0)
		{
			num ^= ItemUid.GetHashCode();
		}
		if (FromBench)
		{
			num ^= FromBench.GetHashCode();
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
		if (FromBench)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(FromBench);
		}
		toBenchUids_.WriteTo(ref output, _repeated_toBenchUids_codec);
		if (ItemUid != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(ItemUid);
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
		if (ItemUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemUid);
		}
		if (FromBench)
		{
			num += 2;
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
	public void MergeFrom(DangoBrawlShopSellRequest other)
	{
		if (other != null)
		{
			if (other.ItemUid != 0)
			{
				ItemUid = other.ItemUid;
			}
			if (other.FromBench)
			{
				FromBench = other.FromBench;
			}
			toBenchUids_.Add((IEnumerable<int>)other.toBenchUids_);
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
			case 24u:
				FromBench = input.ReadBool();
				break;
			case 48u:
			case 50u:
				toBenchUids_.AddEntriesFrom(ref input, _repeated_toBenchUids_codec);
				break;
			case 104u:
				ItemUid = input.ReadInt32();
				break;
			}
		}
	}
}
