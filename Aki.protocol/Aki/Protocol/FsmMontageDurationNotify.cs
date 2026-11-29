using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FsmMontageDurationNotify)]
public sealed class FsmMontageDurationNotify : IMessage<FsmMontageDurationNotify>, IMessage, IEquatable<FsmMontageDurationNotify>, IDeepCloneable<FsmMontageDurationNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MontageHashCodeFieldNumber = 1;

	private int montageHashCode_;

	public const int DurationTimeFieldNumber = 12;

	private int durationTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MontageHashCode
	{
		get
		{
			return montageHashCode_;
		}
		set
		{
			montageHashCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DurationTime
	{
		get
		{
			return durationTime_;
		}
		set
		{
			durationTime_ = value;
		}
	}

	public static FsmMontageDurationNotify Create()
	{
		return new FsmMontageDurationNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmMontageDurationNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmMontageDurationNotify(FsmMontageDurationNotify other)
		: this()
	{
		montageHashCode_ = other.montageHashCode_;
		durationTime_ = other.durationTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmMontageDurationNotify Clone()
	{
		return new FsmMontageDurationNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FsmMontageDurationNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FsmMontageDurationNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MontageHashCode != other.MontageHashCode)
		{
			return false;
		}
		if (DurationTime != other.DurationTime)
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
		if (MontageHashCode != 0)
		{
			num ^= MontageHashCode.GetHashCode();
		}
		if (DurationTime != 0)
		{
			num ^= DurationTime.GetHashCode();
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
		if (MontageHashCode != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(MontageHashCode);
		}
		if (DurationTime != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(DurationTime);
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
		if (MontageHashCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MontageHashCode);
		}
		if (DurationTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DurationTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FsmMontageDurationNotify other)
	{
		if (other != null)
		{
			if (other.MontageHashCode != 0)
			{
				MontageHashCode = other.MontageHashCode;
			}
			if (other.DurationTime != 0)
			{
				DurationTime = other.DurationTime;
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
				MontageHashCode = input.ReadInt32();
				break;
			case 96u:
				DurationTime = input.ReadInt32();
				break;
			}
		}
	}
}
