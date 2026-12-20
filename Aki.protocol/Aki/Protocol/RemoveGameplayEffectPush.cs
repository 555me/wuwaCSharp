using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RemoveGameplayEffectPush)]
public sealed class RemoveGameplayEffectPush : IMessage<RemoveGameplayEffectPush>, IMessage, IEquatable<RemoveGameplayEffectPush>, IDeepCloneable<RemoveGameplayEffectPush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HandleFieldNumber = 11;

	private int handle_;

	public const int EntityIdFieldNumber = 3;

	private long entityId_;

	public const int IsPrematureRemovalFieldNumber = 4;

	private bool isPrematureRemoval_;

	public const int ReasonFieldNumber = 10;

	private string reason_ = "";

	public const int InstigatorIdFieldNumber = 5;

	private long instigatorId_;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Reason
	{
		get
		{
			return reason_;
		}
		set
		{
			reason_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long InstigatorId
	{
		get
		{
			return instigatorId_;
		}
		set
		{
			instigatorId_ = value;
		}
	}

	public static RemoveGameplayEffectPush Create()
	{
		return new RemoveGameplayEffectPush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveGameplayEffectPush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveGameplayEffectPush(RemoveGameplayEffectPush other)
		: this()
	{
		handle_ = other.handle_;
		entityId_ = other.entityId_;
		isPrematureRemoval_ = other.isPrematureRemoval_;
		reason_ = other.reason_;
		instigatorId_ = other.instigatorId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveGameplayEffectPush Clone()
	{
		return new RemoveGameplayEffectPush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RemoveGameplayEffectPush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RemoveGameplayEffectPush other)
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
		if (Reason != other.Reason)
		{
			return false;
		}
		if (InstigatorId != other.InstigatorId)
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
		if (Reason.Length != 0)
		{
			num ^= Reason.GetHashCode();
		}
		if (InstigatorId != 0L)
		{
			num ^= InstigatorId.GetHashCode();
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
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(EntityId);
		}
		if (IsPrematureRemoval)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsPrematureRemoval);
		}
		if (InstigatorId != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(InstigatorId);
		}
		if (Reason.Length != 0)
		{
			output.WriteRawTag((byte)82);
			output.WriteString(Reason);
		}
		if (Handle != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(Handle);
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
		if (Reason.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Reason);
		}
		if (InstigatorId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(InstigatorId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RemoveGameplayEffectPush other)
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
			if (other.Reason.Length != 0)
			{
				Reason = other.Reason;
			}
			if (other.InstigatorId != 0L)
			{
				InstigatorId = other.InstigatorId;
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
				EntityId = input.ReadInt64();
				break;
			case 32u:
				IsPrematureRemoval = input.ReadBool();
				break;
			case 40u:
				InstigatorId = input.ReadInt64();
				break;
			case 82u:
				Reason = input.ReadString();
				break;
			case 88u:
				Handle = input.ReadInt32();
				break;
			}
		}
	}
}
