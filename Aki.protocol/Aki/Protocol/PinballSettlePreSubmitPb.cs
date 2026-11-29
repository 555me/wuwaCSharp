using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PinballSettlePreSubmitPb : IMessage<PinballSettlePreSubmitPb>, IMessage, IEquatable<PinballSettlePreSubmitPb>, IDeepCloneable<PinballSettlePreSubmitPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ReviveTimesCostFieldNumber = 3;

	private int reviveTimesCost_;

	public const int MaxReviveTimesFieldNumber = 4;

	private int maxReviveTimes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ReviveTimesCost
	{
		get
		{
			return reviveTimesCost_;
		}
		set
		{
			reviveTimesCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxReviveTimes
	{
		get
		{
			return maxReviveTimes_;
		}
		set
		{
			maxReviveTimes_ = value;
		}
	}

	public static PinballSettlePreSubmitPb Create()
	{
		return new PinballSettlePreSubmitPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballSettlePreSubmitPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballSettlePreSubmitPb(PinballSettlePreSubmitPb other)
		: this()
	{
		reviveTimesCost_ = other.reviveTimesCost_;
		maxReviveTimes_ = other.maxReviveTimes_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballSettlePreSubmitPb Clone()
	{
		return new PinballSettlePreSubmitPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PinballSettlePreSubmitPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PinballSettlePreSubmitPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ReviveTimesCost != other.ReviveTimesCost)
		{
			return false;
		}
		if (MaxReviveTimes != other.MaxReviveTimes)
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
		if (ReviveTimesCost != 0)
		{
			num ^= ReviveTimesCost.GetHashCode();
		}
		if (MaxReviveTimes != 0)
		{
			num ^= MaxReviveTimes.GetHashCode();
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
		if (ReviveTimesCost != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ReviveTimesCost);
		}
		if (MaxReviveTimes != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(MaxReviveTimes);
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
		if (ReviveTimesCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReviveTimesCost);
		}
		if (MaxReviveTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxReviveTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PinballSettlePreSubmitPb other)
	{
		if (other != null)
		{
			if (other.ReviveTimesCost != 0)
			{
				ReviveTimesCost = other.ReviveTimesCost;
			}
			if (other.MaxReviveTimes != 0)
			{
				MaxReviveTimes = other.MaxReviveTimes;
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
			case 24u:
				ReviveTimesCost = input.ReadInt32();
				break;
			case 32u:
				MaxReviveTimes = input.ReadInt32();
				break;
			}
		}
	}
}
