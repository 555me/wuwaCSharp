using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FollowShooterInteractPointLeaveNotify)]
public sealed class FollowShooterInteractPointLeaveNotify : IMessage<FollowShooterInteractPointLeaveNotify>, IMessage, IEquatable<FollowShooterInteractPointLeaveNotify>, IDeepCloneable<FollowShooterInteractPointLeaveNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FollowShooterEntityIdFieldNumber = 12;

	private long followShooterEntityId_;

	public const int InteractPointEntityIdFieldNumber = 15;

	private long interactPointEntityId_;

	public const int StateFieldNumber = 4;

	private FollowShooterInteractPointLeaveState state_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FollowShooterEntityId
	{
		get
		{
			return followShooterEntityId_;
		}
		set
		{
			followShooterEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long InteractPointEntityId
	{
		get
		{
			return interactPointEntityId_;
		}
		set
		{
			interactPointEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FollowShooterInteractPointLeaveState State
	{
		get
		{
			return state_;
		}
		set
		{
			state_ = value;
		}
	}

	public static FollowShooterInteractPointLeaveNotify Create()
	{
		return new FollowShooterInteractPointLeaveNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FollowShooterInteractPointLeaveNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FollowShooterInteractPointLeaveNotify(FollowShooterInteractPointLeaveNotify other)
		: this()
	{
		followShooterEntityId_ = other.followShooterEntityId_;
		interactPointEntityId_ = other.interactPointEntityId_;
		state_ = other.state_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FollowShooterInteractPointLeaveNotify Clone()
	{
		return new FollowShooterInteractPointLeaveNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FollowShooterInteractPointLeaveNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FollowShooterInteractPointLeaveNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FollowShooterEntityId != other.FollowShooterEntityId)
		{
			return false;
		}
		if (InteractPointEntityId != other.InteractPointEntityId)
		{
			return false;
		}
		if (State != other.State)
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
		if (FollowShooterEntityId != 0L)
		{
			num ^= FollowShooterEntityId.GetHashCode();
		}
		if (InteractPointEntityId != 0L)
		{
			num ^= InteractPointEntityId.GetHashCode();
		}
		if (State != FollowShooterInteractPointLeaveState.LeaveStarted)
		{
			num ^= State.GetHashCode();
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
		if (State != FollowShooterInteractPointLeaveState.LeaveStarted)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)State);
		}
		if (FollowShooterEntityId != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(FollowShooterEntityId);
		}
		if (InteractPointEntityId != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(InteractPointEntityId);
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
		if (FollowShooterEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FollowShooterEntityId);
		}
		if (InteractPointEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(InteractPointEntityId);
		}
		if (State != FollowShooterInteractPointLeaveState.LeaveStarted)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)State);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FollowShooterInteractPointLeaveNotify other)
	{
		if (other != null)
		{
			if (other.FollowShooterEntityId != 0L)
			{
				FollowShooterEntityId = other.FollowShooterEntityId;
			}
			if (other.InteractPointEntityId != 0L)
			{
				InteractPointEntityId = other.InteractPointEntityId;
			}
			if (other.State != FollowShooterInteractPointLeaveState.LeaveStarted)
			{
				State = other.State;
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
				State = (FollowShooterInteractPointLeaveState)input.ReadEnum();
				break;
			case 96u:
				FollowShooterEntityId = input.ReadInt64();
				break;
			case 120u:
				InteractPointEntityId = input.ReadInt64();
				break;
			}
		}
	}
}
