using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BeControlledNotify)]
public sealed class BeControlledNotify : IMessage<BeControlledNotify>, IMessage, IEquatable<BeControlledNotify>, IDeepCloneable<BeControlledNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 7;

	private long entityId_;

	public const int RoleEntityIdFieldNumber = 12;

	private long roleEntityId_;

	public const int NeedResetFieldNumber = 15;

	private bool needReset_;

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
	public long RoleEntityId
	{
		get
		{
			return roleEntityId_;
		}
		set
		{
			roleEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NeedReset
	{
		get
		{
			return needReset_;
		}
		set
		{
			needReset_ = value;
		}
	}

	public static BeControlledNotify Create()
	{
		return new BeControlledNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BeControlledNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BeControlledNotify(BeControlledNotify other)
		: this()
	{
		entityId_ = other.entityId_;
		roleEntityId_ = other.roleEntityId_;
		needReset_ = other.needReset_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BeControlledNotify Clone()
	{
		return new BeControlledNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BeControlledNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BeControlledNotify other)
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
		if (RoleEntityId != other.RoleEntityId)
		{
			return false;
		}
		if (NeedReset != other.NeedReset)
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
		if (RoleEntityId != 0L)
		{
			num ^= RoleEntityId.GetHashCode();
		}
		if (NeedReset)
		{
			num ^= NeedReset.GetHashCode();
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
			output.WriteRawTag((byte)56);
			output.WriteInt64(EntityId);
		}
		if (RoleEntityId != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(RoleEntityId);
		}
		if (NeedReset)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(NeedReset);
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
		if (RoleEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RoleEntityId);
		}
		if (NeedReset)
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
	public void MergeFrom(BeControlledNotify other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.RoleEntityId != 0L)
			{
				RoleEntityId = other.RoleEntityId;
			}
			if (other.NeedReset)
			{
				NeedReset = other.NeedReset;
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
			case 56u:
				EntityId = input.ReadInt64();
				break;
			case 96u:
				RoleEntityId = input.ReadInt64();
				break;
			case 120u:
				NeedReset = input.ReadBool();
				break;
			}
		}
	}
}
