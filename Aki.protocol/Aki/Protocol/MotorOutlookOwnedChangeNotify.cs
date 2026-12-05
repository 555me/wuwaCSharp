using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorOutlookOwnedChangeNotify)]
public sealed class MotorOutlookOwnedChangeNotify : IMessage<MotorOutlookOwnedChangeNotify>, IMessage, IEquatable<MotorOutlookOwnedChangeNotify>, IDeepCloneable<MotorOutlookOwnedChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MotorOutlookOwnedFieldNumber = 8;

	private MotorOutlookOwnedPb motorOutlookOwned_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookOwnedPb MotorOutlookOwned
	{
		get
		{
			return motorOutlookOwned_;
		}
		set
		{
			motorOutlookOwned_ = value;
		}
	}

	public static MotorOutlookOwnedChangeNotify Create()
	{
		return new MotorOutlookOwnedChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookOwnedChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookOwnedChangeNotify(MotorOutlookOwnedChangeNotify other)
		: this()
	{
		motorOutlookOwned_ = ((other.motorOutlookOwned_ != null) ? other.motorOutlookOwned_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookOwnedChangeNotify Clone()
	{
		return new MotorOutlookOwnedChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorOutlookOwnedChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorOutlookOwnedChangeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(MotorOutlookOwned, other.MotorOutlookOwned))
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
		if (motorOutlookOwned_ != null)
		{
			num ^= MotorOutlookOwned.GetHashCode();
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
		if (motorOutlookOwned_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)MotorOutlookOwned);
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
		if (motorOutlookOwned_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MotorOutlookOwned);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorOutlookOwnedChangeNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.motorOutlookOwned_ != null)
		{
			if (motorOutlookOwned_ == null)
			{
				MotorOutlookOwned = new MotorOutlookOwnedPb();
			}
			MotorOutlookOwned.MergeFrom(other.MotorOutlookOwned);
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
			if (num != 66)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (motorOutlookOwned_ == null)
			{
				MotorOutlookOwned = new MotorOutlookOwnedPb();
			}
			input.ReadMessage((IMessage)(object)MotorOutlookOwned);
		}
	}
}
