using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BulletPatternNotify)]
public sealed class BulletPatternNotify : IMessage<BulletPatternNotify>, IMessage, IEquatable<BulletPatternNotify>, IDeepCloneable<BulletPatternNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BulletPatternHandleIdFieldNumber = 9;

	private long bulletPatternHandleId_;

	public const int BulletPatternIdFieldNumber = 6;

	private int bulletPatternId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BulletPatternHandleId
	{
		get
		{
			return bulletPatternHandleId_;
		}
		set
		{
			bulletPatternHandleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BulletPatternId
	{
		get
		{
			return bulletPatternId_;
		}
		set
		{
			bulletPatternId_ = value;
		}
	}

	public static BulletPatternNotify Create()
	{
		return new BulletPatternNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BulletPatternNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BulletPatternNotify(BulletPatternNotify other)
		: this()
	{
		bulletPatternHandleId_ = other.bulletPatternHandleId_;
		bulletPatternId_ = other.bulletPatternId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BulletPatternNotify Clone()
	{
		return new BulletPatternNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BulletPatternNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BulletPatternNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BulletPatternHandleId != other.BulletPatternHandleId)
		{
			return false;
		}
		if (BulletPatternId != other.BulletPatternId)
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
		if (BulletPatternHandleId != 0L)
		{
			num ^= BulletPatternHandleId.GetHashCode();
		}
		if (BulletPatternId != 0)
		{
			num ^= BulletPatternId.GetHashCode();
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
		if (BulletPatternId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(BulletPatternId);
		}
		if (BulletPatternHandleId != 0L)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt64(BulletPatternHandleId);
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
		if (BulletPatternHandleId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BulletPatternHandleId);
		}
		if (BulletPatternId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BulletPatternId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BulletPatternNotify other)
	{
		if (other != null)
		{
			if (other.BulletPatternHandleId != 0L)
			{
				BulletPatternHandleId = other.BulletPatternHandleId;
			}
			if (other.BulletPatternId != 0)
			{
				BulletPatternId = other.BulletPatternId;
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
			case 48u:
				BulletPatternId = input.ReadInt32();
				break;
			case 72u:
				BulletPatternHandleId = input.ReadInt64();
				break;
			}
		}
	}
}
