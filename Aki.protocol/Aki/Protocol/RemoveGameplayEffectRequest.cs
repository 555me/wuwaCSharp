using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RemoveGameplayEffectRequest)]
public sealed class RemoveGameplayEffectRequest : IMessage<RemoveGameplayEffectRequest>, IMessage, IEquatable<RemoveGameplayEffectRequest>, IDeepCloneable<RemoveGameplayEffectRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HandleFieldNumber = 1;

	private int handle_;

	public const int EntityIdFieldNumber = 6;

	private long entityId_;

	public const int IsPrematureRemovalFieldNumber = 14;

	private bool isPrematureRemoval_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Handle
	{
		get
		{
			return handle_;
		}
		set
		{
			handle_ = value;
		}
	}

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
	public bool IsPrematureRemoval
	{
		get
		{
			return isPrematureRemoval_;
		}
		set
		{
			isPrematureRemoval_ = value;
		}
	}

	public static RemoveGameplayEffectRequest Create()
	{
		return new RemoveGameplayEffectRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveGameplayEffectRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveGameplayEffectRequest(RemoveGameplayEffectRequest other)
		: this()
	{
		handle_ = other.handle_;
		entityId_ = other.entityId_;
		isPrematureRemoval_ = other.isPrematureRemoval_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveGameplayEffectRequest Clone()
	{
		return new RemoveGameplayEffectRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RemoveGameplayEffectRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RemoveGameplayEffectRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Handle != other.Handle)
		{
			return false;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (IsPrematureRemoval != other.IsPrematureRemoval)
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
		if (Handle != 0)
		{
			num ^= Handle.GetHashCode();
		}
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		if (IsPrematureRemoval)
		{
			num ^= IsPrematureRemoval.GetHashCode();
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
		if (Handle != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Handle);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(EntityId);
		}
		if (IsPrematureRemoval)
		{
			output.WriteRawTag((byte)112);
			output.WriteBool(IsPrematureRemoval);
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
		if (Handle != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Handle);
		}
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		if (IsPrematureRemoval)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RemoveGameplayEffectRequest other)
	{
		if (other != null)
		{
			if (other.Handle != 0)
			{
				Handle = other.Handle;
			}
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.IsPrematureRemoval)
			{
				IsPrematureRemoval = other.IsPrematureRemoval;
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
			case 8u:
				Handle = input.ReadInt32();
				break;
			case 48u:
				EntityId = input.ReadInt64();
				break;
			case 112u:
				IsPrematureRemoval = input.ReadBool();
				break;
			}
		}
	}
}
