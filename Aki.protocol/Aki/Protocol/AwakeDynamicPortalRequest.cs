using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AwakeDynamicPortalRequest)]
public sealed class AwakeDynamicPortalRequest : IMessage<AwakeDynamicPortalRequest>, IMessage, IEquatable<AwakeDynamicPortalRequest>, IDeepCloneable<AwakeDynamicPortalRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 6;

	private long entityId_;

	public const int IsAwakeFieldNumber = 9;

	private bool isAwake_;

	public const int BulletIdFieldNumber = 4;

	private int bulletId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EntityId
	{
		get
		{
			return entityId_;
		}
		set
		{
			entityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsAwake
	{
		get
		{
			return isAwake_;
		}
		set
		{
			isAwake_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BulletId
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

	public static AwakeDynamicPortalRequest Create()
	{
		return new AwakeDynamicPortalRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AwakeDynamicPortalRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AwakeDynamicPortalRequest(AwakeDynamicPortalRequest other)
		: this()
	{
		entityId_ = other.entityId_;
		isAwake_ = other.isAwake_;
		bulletId_ = other.bulletId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AwakeDynamicPortalRequest Clone()
	{
		return new AwakeDynamicPortalRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AwakeDynamicPortalRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AwakeDynamicPortalRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (IsAwake != other.IsAwake)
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
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		if (IsAwake)
		{
			num ^= IsAwake.GetHashCode();
		}
		if (BulletId != 0)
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
		if (BulletId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(BulletId);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(EntityId);
		}
		if (IsAwake)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(IsAwake);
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
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		if (IsAwake)
		{
			num += 2;
		}
		if (BulletId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BulletId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AwakeDynamicPortalRequest other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.IsAwake)
			{
				IsAwake = other.IsAwake;
			}
			if (other.BulletId != 0)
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
				BulletId = input.ReadInt32();
				break;
			case 48u:
				EntityId = input.ReadInt64();
				break;
			case 72u:
				IsAwake = input.ReadBool();
				break;
			}
		}
	}
}
