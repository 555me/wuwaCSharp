using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhBaPlanAttr : IMessage<PhBaPlanAttr>, IMessage, IEquatable<PhBaPlanAttr>, IDeepCloneable<PhBaPlanAttr>, IBufferMessage
{
	private static readonly MessageParser<PhBaPlanAttr> _parser = new MessageParser<PhBaPlanAttr>((Func<PhBaPlanAttr>)(() => new PhBaPlanAttr()));

	private UnknownFieldSet _unknownFields;

	public const int AttrIdFieldNumber = 1;

	private int attrId_;

	public const int DealFieldNumber = 2;

	private PhBaPlanAttrDeal deal_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhBaPlanAttr> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AttrId
	{
		get
		{
			return attrId_;
		}
		set
		{
			attrId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaPlanAttrDeal Deal
	{
		get
		{
			return deal_;
		}
		set
		{
			deal_ = value;
		}
	}

	public static PhBaPlanAttr Create()
	{
		return new PhBaPlanAttr();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaPlanAttr()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaPlanAttr(PhBaPlanAttr other)
		: this()
	{
		attrId_ = other.attrId_;
		deal_ = other.deal_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaPlanAttr Clone()
	{
		return new PhBaPlanAttr(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhBaPlanAttr);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhBaPlanAttr other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AttrId != other.AttrId)
		{
			return false;
		}
		if (Deal != other.Deal)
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
		if (AttrId != 0)
		{
			num ^= AttrId.GetHashCode();
		}
		if (Deal != PhBaPlanAttrDeal.PhBaDefault)
		{
			num ^= Deal.GetHashCode();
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
		if (AttrId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(AttrId);
		}
		if (Deal != PhBaPlanAttrDeal.PhBaDefault)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Deal);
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
		if (AttrId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttrId);
		}
		if (Deal != PhBaPlanAttrDeal.PhBaDefault)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Deal);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhBaPlanAttr other)
	{
		if (other != null)
		{
			if (other.AttrId != 0)
			{
				AttrId = other.AttrId;
			}
			if (other.Deal != PhBaPlanAttrDeal.PhBaDefault)
			{
				Deal = other.Deal;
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
				AttrId = input.ReadInt32();
				break;
			case 16u:
				Deal = (PhBaPlanAttrDeal)input.ReadEnum();
				break;
			}
		}
	}
}
