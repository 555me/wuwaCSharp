using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TrampleGearTransitionNotify)]
public sealed class TrampleGearTransitionNotify : IMessage<TrampleGearTransitionNotify>, IMessage, IEquatable<TrampleGearTransitionNotify>, IDeepCloneable<TrampleGearTransitionNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TrampleGearEntiyIdFieldNumber = 14;

	private long trampleGearEntiyId_;

	public const int TrampleGearTransitionFieldNumber = 3;

	private TrampleGearTransition trampleGearTransition_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TrampleGearEntiyId
	{
		get
		{
			return trampleGearEntiyId_;
		}
		set
		{
			trampleGearEntiyId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrampleGearTransition TrampleGearTransition
	{
		get
		{
			return trampleGearTransition_;
		}
		set
		{
			trampleGearTransition_ = value;
		}
	}

	public static TrampleGearTransitionNotify Create()
	{
		return new TrampleGearTransitionNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrampleGearTransitionNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrampleGearTransitionNotify(TrampleGearTransitionNotify other)
		: this()
	{
		trampleGearEntiyId_ = other.trampleGearEntiyId_;
		trampleGearTransition_ = other.trampleGearTransition_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrampleGearTransitionNotify Clone()
	{
		return new TrampleGearTransitionNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrampleGearTransitionNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrampleGearTransitionNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TrampleGearEntiyId != other.TrampleGearEntiyId)
		{
			return false;
		}
		if (TrampleGearTransition != other.TrampleGearTransition)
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
		if (TrampleGearEntiyId != 0L)
		{
			num ^= TrampleGearEntiyId.GetHashCode();
		}
		if (TrampleGearTransition != TrampleGearTransition.Up)
		{
			num ^= TrampleGearTransition.GetHashCode();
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
		if (TrampleGearTransition != TrampleGearTransition.Up)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)TrampleGearTransition);
		}
		if (TrampleGearEntiyId != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(TrampleGearEntiyId);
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
		if (TrampleGearEntiyId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TrampleGearEntiyId);
		}
		if (TrampleGearTransition != TrampleGearTransition.Up)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TrampleGearTransition);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrampleGearTransitionNotify other)
	{
		if (other != null)
		{
			if (other.TrampleGearEntiyId != 0L)
			{
				TrampleGearEntiyId = other.TrampleGearEntiyId;
			}
			if (other.TrampleGearTransition != TrampleGearTransition.Up)
			{
				TrampleGearTransition = other.TrampleGearTransition;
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
				TrampleGearTransition = (TrampleGearTransition)input.ReadEnum();
				break;
			case 112u:
				TrampleGearEntiyId = input.ReadInt64();
				break;
			}
		}
	}
}
