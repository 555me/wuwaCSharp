using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorOutlookFullChangeNotify)]
public sealed class MotorOutlookFullChangeNotify : IMessage<MotorOutlookFullChangeNotify>, IMessage, IEquatable<MotorOutlookFullChangeNotify>, IDeepCloneable<MotorOutlookFullChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MotorOutlookFieldNumber = 13;

	private MotorOutlookPb motorOutlook_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookPb MotorOutlook
	{
		get
		{
			return motorOutlook_;
		}
		set
		{
			motorOutlook_ = value;
		}
	}

	public static MotorOutlookFullChangeNotify Create()
	{
		return new MotorOutlookFullChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookFullChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookFullChangeNotify(MotorOutlookFullChangeNotify other)
		: this()
	{
		motorOutlook_ = ((other.motorOutlook_ != null) ? other.motorOutlook_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookFullChangeNotify Clone()
	{
		return new MotorOutlookFullChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorOutlookFullChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorOutlookFullChangeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(MotorOutlook, other.MotorOutlook))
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
		if (motorOutlook_ != null)
		{
			num ^= MotorOutlook.GetHashCode();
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
		if (motorOutlook_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)MotorOutlook);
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
		if (motorOutlook_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MotorOutlook);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorOutlookFullChangeNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.motorOutlook_ != null)
		{
			if (motorOutlook_ == null)
			{
				MotorOutlook = new MotorOutlookPb();
			}
			MotorOutlook.MergeFrom(other.MotorOutlook);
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
			if (motorOutlook_ == null)
			{
				MotorOutlook = new MotorOutlookPb();
			}
			input.ReadMessage((IMessage)(object)MotorOutlook);
		}
	}
}
