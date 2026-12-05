using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DodgeInfoPush)]
public sealed class DodgeInfoPush : IMessage<DodgeInfoPush>, IMessage, IEquatable<DodgeInfoPush>, IDeepCloneable<DodgeInfoPush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BulletOwnerIdFieldNumber = 4;

	private long bulletOwnerId_;

	public const int BulletIdFieldNumber = 12;

	private long bulletId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BulletOwnerId
	{
		get
		{
			return bulletOwnerId_;
		}
		set
		{
			bulletOwnerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BulletId
	{
		get
		{
			return bulletId_;
		}
		set
		{
			bulletId_ = value;
		}
	}

	public static DodgeInfoPush Create()
	{
		return new DodgeInfoPush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DodgeInfoPush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DodgeInfoPush(DodgeInfoPush other)
		: this()
	{
		bulletOwnerId_ = other.bulletOwnerId_;
		bulletId_ = other.bulletId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DodgeInfoPush Clone()
	{
		return new DodgeInfoPush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DodgeInfoPush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DodgeInfoPush other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BulletOwnerId != other.BulletOwnerId)
		{
			return false;
		}
		if (BulletId != other.BulletId)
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
		if (BulletOwnerId != 0L)
		{
			num ^= BulletOwnerId.GetHashCode();
		}
		if (BulletId != 0L)
		{
			num ^= BulletId.GetHashCode();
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
		if (BulletOwnerId != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(BulletOwnerId);
		}
		if (BulletId != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(BulletId);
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
		if (BulletOwnerId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BulletOwnerId);
		}
		if (BulletId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BulletId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DodgeInfoPush other)
	{
		if (other != null)
		{
			if (other.BulletOwnerId != 0L)
			{
				BulletOwnerId = other.BulletOwnerId;
			}
			if (other.BulletId != 0L)
			{
				BulletId = other.BulletId;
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
			case 32u:
				BulletOwnerId = input.ReadInt64();
				break;
			case 96u:
				BulletId = input.ReadInt64();
				break;
			}
		}
	}
}
