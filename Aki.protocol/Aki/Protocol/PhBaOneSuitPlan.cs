using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhBaOneSuitPlan : IMessage<PhBaOneSuitPlan>, IMessage, IEquatable<PhBaOneSuitPlan>, IDeepCloneable<PhBaOneSuitPlan>, IBufferMessage
{
	private static readonly MessageParser<PhBaOneSuitPlan> _parser = new MessageParser<PhBaOneSuitPlan>((Func<PhBaOneSuitPlan>)(() => new PhBaOneSuitPlan()));

	private UnknownFieldSet _unknownFields;

	public const int SuitIdFieldNumber = 1;

	private int suitId_;

	public const int OneCostListFieldNumber = 2;

	private static readonly FieldCodec<PhBaOneCostPlan> _repeated_oneCostList_codec = FieldCodec.ForMessage<PhBaOneCostPlan>(18u, PhBaOneCostPlan.Parser);

	private readonly RepeatedField<PhBaOneCostPlan> oneCostList_ = new RepeatedField<PhBaOneCostPlan>();

	public const int IsOpenFieldNumber = 3;

	private bool isOpen_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhBaOneSuitPlan> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SuitId
	{
		get
		{
			return suitId_;
		}
		set
		{
			suitId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhBaOneCostPlan> OneCostList => oneCostList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsOpen
	{
		get
		{
			return isOpen_;
		}
		set
		{
			isOpen_ = value;
		}
	}

	public static PhBaOneSuitPlan Create()
	{
		return new PhBaOneSuitPlan();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaOneSuitPlan()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaOneSuitPlan(PhBaOneSuitPlan other)
		: this()
	{
		suitId_ = other.suitId_;
		oneCostList_ = other.oneCostList_.Clone();
		isOpen_ = other.isOpen_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaOneSuitPlan Clone()
	{
		return new PhBaOneSuitPlan(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhBaOneSuitPlan);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhBaOneSuitPlan other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SuitId != other.SuitId)
		{
			return false;
		}
		if (!oneCostList_.Equals(other.oneCostList_))
		{
			return false;
		}
		if (IsOpen != other.IsOpen)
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
		if (SuitId != 0)
		{
			num ^= SuitId.GetHashCode();
		}
		num ^= ((object)oneCostList_).GetHashCode();
		if (IsOpen)
		{
			num ^= IsOpen.GetHashCode();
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
		if (SuitId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SuitId);
		}
		oneCostList_.WriteTo(ref output, _repeated_oneCostList_codec);
		if (IsOpen)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsOpen);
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
		if (SuitId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SuitId);
		}
		num += oneCostList_.CalculateSize(_repeated_oneCostList_codec);
		if (IsOpen)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhBaOneSuitPlan other)
	{
		if (other != null)
		{
			if (other.SuitId != 0)
			{
				SuitId = other.SuitId;
			}
			oneCostList_.Add((IEnumerable<PhBaOneCostPlan>)other.oneCostList_);
			if (other.IsOpen)
			{
				IsOpen = other.IsOpen;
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
				SuitId = input.ReadInt32();
				break;
			case 18u:
				oneCostList_.AddEntriesFrom(ref input, _repeated_oneCostList_codec);
				break;
			case 24u:
				IsOpen = input.ReadBool();
				break;
			}
		}
	}
}
