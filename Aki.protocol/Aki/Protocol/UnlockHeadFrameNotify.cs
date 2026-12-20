using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.UnlockHeadFrameNotify)]
public sealed class UnlockHeadFrameNotify : IMessage<UnlockHeadFrameNotify>, IMessage, IEquatable<UnlockHeadFrameNotify>, IDeepCloneable<UnlockHeadFrameNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HeadFrameIdFieldNumber = 8;

	private int headFrameId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HeadFrameId
	{
		get
		{
			return headFrameId_;
		}
		set
		{
			headFrameId_ = value;
		}
	}

	public static UnlockHeadFrameNotify Create()
	{
		return new UnlockHeadFrameNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UnlockHeadFrameNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UnlockHeadFrameNotify(UnlockHeadFrameNotify other)
		: this()
	{
		headFrameId_ = other.headFrameId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UnlockHeadFrameNotify Clone()
	{
		return new UnlockHeadFrameNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as UnlockHeadFrameNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(UnlockHeadFrameNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (HeadFrameId != other.HeadFrameId)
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
		if (HeadFrameId != 0)
		{
			num ^= HeadFrameId.GetHashCode();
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
		if (HeadFrameId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(HeadFrameId);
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
		if (HeadFrameId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeadFrameId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(UnlockHeadFrameNotify other)
	{
		if (other != null)
		{
			if (other.HeadFrameId != 0)
			{
				HeadFrameId = other.HeadFrameId;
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
			if (num != 64)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				HeadFrameId = input.ReadInt32();
			}
		}
	}
}
