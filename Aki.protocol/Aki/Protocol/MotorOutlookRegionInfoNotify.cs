using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorOutlookRegionInfoNotify)]
public sealed class MotorOutlookRegionInfoNotify : IMessage<MotorOutlookRegionInfoNotify>, IMessage, IEquatable<MotorOutlookRegionInfoNotify>, IDeepCloneable<MotorOutlookRegionInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MotorOutlookRegionFieldNumber = 13;

	private MotorOutlookRegionPb motorOutlookRegion_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookRegionPb MotorOutlookRegion
	{
		get
		{
			return motorOutlookRegion_;
		}
		set
		{
			motorOutlookRegion_ = value;
		}
	}

	public static MotorOutlookRegionInfoNotify Create()
	{
		return new MotorOutlookRegionInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookRegionInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookRegionInfoNotify(MotorOutlookRegionInfoNotify other)
		: this()
	{
		motorOutlookRegion_ = ((other.motorOutlookRegion_ != null) ? other.motorOutlookRegion_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookRegionInfoNotify Clone()
	{
		return new MotorOutlookRegionInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorOutlookRegionInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorOutlookRegionInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(MotorOutlookRegion, other.MotorOutlookRegion))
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
		if (motorOutlookRegion_ != null)
		{
			num ^= MotorOutlookRegion.GetHashCode();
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
		if (motorOutlookRegion_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)MotorOutlookRegion);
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
		if (motorOutlookRegion_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MotorOutlookRegion);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorOutlookRegionInfoNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.motorOutlookRegion_ != null)
		{
			if (motorOutlookRegion_ == null)
			{
				MotorOutlookRegion = new MotorOutlookRegionPb();
			}
			MotorOutlookRegion.MergeFrom(other.MotorOutlookRegion);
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
			if (num != 106)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (motorOutlookRegion_ == null)
			{
				MotorOutlookRegion = new MotorOutlookRegionPb();
			}
			input.ReadMessage((IMessage)(object)MotorOutlookRegion);
		}
	}
}
