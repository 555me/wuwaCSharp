using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PinballStartNotify)]
public sealed class PinballStartNotify : IMessage<PinballStartNotify>, IMessage, IEquatable<PinballStartNotify>, IDeepCloneable<PinballStartNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RealLevelIdFieldNumber = 13;

	private int realLevelId_;

	public const int InProgressPbFieldNumber = 7;

	private PinballInProgressPb inProgressPb_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RealLevelId
	{
		get
		{
			return realLevelId_;
		}
		set
		{
			realLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballInProgressPb InProgressPb
	{
		get
		{
			return inProgressPb_;
		}
		set
		{
			inProgressPb_ = value;
		}
	}

	public static PinballStartNotify Create()
	{
		return new PinballStartNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballStartNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballStartNotify(PinballStartNotify other)
		: this()
	{
		realLevelId_ = other.realLevelId_;
		inProgressPb_ = ((other.inProgressPb_ != null) ? other.inProgressPb_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballStartNotify Clone()
	{
		return new PinballStartNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PinballStartNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PinballStartNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RealLevelId != other.RealLevelId)
		{
			return false;
		}
		if (!object.Equals(InProgressPb, other.InProgressPb))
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
		if (RealLevelId != 0)
		{
			num ^= RealLevelId.GetHashCode();
		}
		if (inProgressPb_ != null)
		{
			num ^= InProgressPb.GetHashCode();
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
		if (inProgressPb_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)InProgressPb);
		}
		if (RealLevelId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(RealLevelId);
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
		if (RealLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RealLevelId);
		}
		if (inProgressPb_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InProgressPb);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PinballStartNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.RealLevelId != 0)
		{
			RealLevelId = other.RealLevelId;
		}
		if (other.inProgressPb_ != null)
		{
			if (inProgressPb_ == null)
			{
				InProgressPb = new PinballInProgressPb();
			}
			InProgressPb.MergeFrom(other.InProgressPb);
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 58u:
				if (inProgressPb_ == null)
				{
					InProgressPb = new PinballInProgressPb();
				}
				input.ReadMessage((IMessage)(object)InProgressPb);
				break;
			case 104u:
				RealLevelId = input.ReadInt32();
				break;
			}
		}
	}
}
