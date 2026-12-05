using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhBaOneCostPlan : IMessage<PhBaOneCostPlan>, IMessage, IEquatable<PhBaOneCostPlan>, IDeepCloneable<PhBaOneCostPlan>, IBufferMessage
{
	private static readonly MessageParser<PhBaOneCostPlan> _parser = new MessageParser<PhBaOneCostPlan>((Func<PhBaOneCostPlan>)(() => new PhBaOneCostPlan()));

	private UnknownFieldSet _unknownFields;

	public const int CostTypeFieldNumber = 1;

	private PhBaCostType costType_;

	public const int AttrListFieldNumber = 2;

	private static readonly FieldCodec<PhBaPlanAttr> _repeated_attrList_codec = FieldCodec.ForMessage<PhBaPlanAttr>(18u, PhBaPlanAttr.Parser);

	private readonly RepeatedField<PhBaPlanAttr> attrList_ = new RepeatedField<PhBaPlanAttr>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhBaOneCostPlan> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaCostType CostType
	{
		get
		{
			return costType_;
		}
		set
		{
			costType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhBaPlanAttr> AttrList => attrList_;

	public static PhBaOneCostPlan Create()
	{
		return new PhBaOneCostPlan();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaOneCostPlan()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaOneCostPlan(PhBaOneCostPlan other)
		: this()
	{
		costType_ = other.costType_;
		attrList_ = other.attrList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaOneCostPlan Clone()
	{
		return new PhBaOneCostPlan(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhBaOneCostPlan);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhBaOneCostPlan other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CostType != other.CostType)
		{
			return false;
		}
		if (!attrList_.Equals(other.attrList_))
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
		if (CostType != PhBaCostType.PhBaCostDefault)
		{
			num ^= CostType.GetHashCode();
		}
		num ^= ((object)attrList_).GetHashCode();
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
		if (CostType != PhBaCostType.PhBaCostDefault)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)CostType);
		}
		attrList_.WriteTo(ref output, _repeated_attrList_codec);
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
		if (CostType != PhBaCostType.PhBaCostDefault)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CostType);
		}
		num += attrList_.CalculateSize(_repeated_attrList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhBaOneCostPlan other)
	{
		if (other != null)
		{
			if (other.CostType != PhBaCostType.PhBaCostDefault)
			{
				CostType = other.CostType;
			}
			attrList_.Add((IEnumerable<PhBaPlanAttr>)other.attrList_);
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
				CostType = (PhBaCostType)input.ReadEnum();
				break;
			case 18u:
				attrList_.AddEntriesFrom(ref input, _repeated_attrList_codec);
				break;
			}
		}
	}
}
