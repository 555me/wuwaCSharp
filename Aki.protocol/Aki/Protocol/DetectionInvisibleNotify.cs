using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DetectionInvisibleNotify)]
public sealed class DetectionInvisibleNotify : IMessage<DetectionInvisibleNotify>, IMessage, IEquatable<DetectionInvisibleNotify>, IDeepCloneable<DetectionInvisibleNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TargetChangeFieldNumber = 11;

	private DetectionTarget targetChange_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionTarget TargetChange
	{
		get
		{
			return targetChange_;
		}
		set
		{
			targetChange_ = value;
		}
	}

	public static DetectionInvisibleNotify Create()
	{
		return new DetectionInvisibleNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionInvisibleNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionInvisibleNotify(DetectionInvisibleNotify other)
		: this()
	{
		targetChange_ = ((other.targetChange_ != null) ? other.targetChange_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionInvisibleNotify Clone()
	{
		return new DetectionInvisibleNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DetectionInvisibleNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DetectionInvisibleNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(TargetChange, other.TargetChange))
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
		if (targetChange_ != null)
		{
			num ^= TargetChange.GetHashCode();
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
		if (targetChange_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)TargetChange);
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
		if (targetChange_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TargetChange);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DetectionInvisibleNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.targetChange_ != null)
		{
			if (targetChange_ == null)
			{
				TargetChange = new DetectionTarget();
			}
			TargetChange.MergeFrom(other.TargetChange);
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
			if (num != 90)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (targetChange_ == null)
			{
				TargetChange = new DetectionTarget();
			}
			input.ReadMessage((IMessage)(object)TargetChange);
		}
	}
}
