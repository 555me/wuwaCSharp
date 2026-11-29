using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomRefiningResponse)]
public sealed class PhantomRefiningResponse : IMessage<PhantomRefiningResponse>, IMessage, IEquatable<PhantomRefiningResponse>, IDeepCloneable<PhantomRefiningResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 11;

	private ErrorCode errorCode_;

	public const int ItemsFieldNumber = 2;

	private static readonly FieldCodec<AddCountItemInfo> _repeated_items_codec = FieldCodec.ForMessage<AddCountItemInfo>(18u, AddCountItemInfo.Parser);

	private readonly RepeatedField<AddCountItemInfo> items_ = new RepeatedField<AddCountItemInfo>();

	public const int ExtraItemsFieldNumber = 4;

	private static readonly FieldCodec<AddCountItemInfo> _repeated_extraItems_codec = FieldCodec.ForMessage<AddCountItemInfo>(34u, AddCountItemInfo.Parser);

	private readonly RepeatedField<AddCountItemInfo> extraItems_ = new RepeatedField<AddCountItemInfo>();

	public const int CostPhantomsFieldNumber = 5;

	private static readonly FieldCodec<PhantomItem> _repeated_costPhantoms_codec = FieldCodec.ForMessage<PhantomItem>(42u, PhantomItem.Parser);

	private readonly RepeatedField<PhantomItem> costPhantoms_ = new RepeatedField<PhantomItem>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AddCountItemInfo> Items => items_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AddCountItemInfo> ExtraItems => extraItems_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomItem> CostPhantoms => costPhantoms_;

	public static PhantomRefiningResponse Create()
	{
		return new PhantomRefiningResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomRefiningResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomRefiningResponse(PhantomRefiningResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		items_ = other.items_.Clone();
		extraItems_ = other.extraItems_.Clone();
		costPhantoms_ = other.costPhantoms_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomRefiningResponse Clone()
	{
		return new PhantomRefiningResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomRefiningResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomRefiningResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (!items_.Equals(other.items_))
		{
			return false;
		}
		if (!extraItems_.Equals(other.extraItems_))
		{
			return false;
		}
		if (!costPhantoms_.Equals(other.costPhantoms_))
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		num ^= ((object)items_).GetHashCode();
		num ^= ((object)extraItems_).GetHashCode();
		num ^= ((object)costPhantoms_).GetHashCode();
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
		items_.WriteTo(ref output, _repeated_items_codec);
		extraItems_.WriteTo(ref output, _repeated_extraItems_codec);
		costPhantoms_.WriteTo(ref output, _repeated_costPhantoms_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)88);
			output.WriteEnum((int)ErrorCode);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		num += items_.CalculateSize(_repeated_items_codec);
		num += extraItems_.CalculateSize(_repeated_extraItems_codec);
		num += costPhantoms_.CalculateSize(_repeated_costPhantoms_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomRefiningResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			items_.Add((IEnumerable<AddCountItemInfo>)other.items_);
			extraItems_.Add((IEnumerable<AddCountItemInfo>)other.extraItems_);
			costPhantoms_.Add((IEnumerable<PhantomItem>)other.costPhantoms_);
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
			case 18u:
				items_.AddEntriesFrom(ref input, _repeated_items_codec);
				break;
			case 34u:
				extraItems_.AddEntriesFrom(ref input, _repeated_extraItems_codec);
				break;
			case 42u:
				costPhantoms_.AddEntriesFrom(ref input, _repeated_costPhantoms_codec);
				break;
			case 88u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
