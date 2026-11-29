using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FollowShooterLeisureInteractNotify)]
public sealed class FollowShooterLeisureInteractNotify : IMessage<FollowShooterLeisureInteractNotify>, IMessage, IEquatable<FollowShooterLeisureInteractNotify>, IDeepCloneable<FollowShooterLeisureInteractNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FollowShooterIdFieldNumber = 9;

	private int followShooterId_;

	public const int InteractTypeFieldNumber = 3;

	private FollowShooterLeisureInteractType interactType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FollowShooterId
	{
		get
		{
			return followShooterId_;
		}
		set
		{
			followShooterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FollowShooterLeisureInteractType InteractType
	{
		get
		{
			return interactType_;
		}
		set
		{
			interactType_ = value;
		}
	}

	public static FollowShooterLeisureInteractNotify Create()
	{
		return new FollowShooterLeisureInteractNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FollowShooterLeisureInteractNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FollowShooterLeisureInteractNotify(FollowShooterLeisureInteractNotify other)
		: this()
	{
		followShooterId_ = other.followShooterId_;
		interactType_ = other.interactType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FollowShooterLeisureInteractNotify Clone()
	{
		return new FollowShooterLeisureInteractNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FollowShooterLeisureInteractNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FollowShooterLeisureInteractNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FollowShooterId != other.FollowShooterId)
		{
			return false;
		}
		if (InteractType != other.InteractType)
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
		if (FollowShooterId != 0)
		{
			num ^= FollowShooterId.GetHashCode();
		}
		if (InteractType != FollowShooterLeisureInteractType.ResetToPlayer)
		{
			num ^= InteractType.GetHashCode();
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
		if (InteractType != FollowShooterLeisureInteractType.ResetToPlayer)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)InteractType);
		}
		if (FollowShooterId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(FollowShooterId);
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
		if (FollowShooterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FollowShooterId);
		}
		if (InteractType != FollowShooterLeisureInteractType.ResetToPlayer)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)InteractType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FollowShooterLeisureInteractNotify other)
	{
		if (other != null)
		{
			if (other.FollowShooterId != 0)
			{
				FollowShooterId = other.FollowShooterId;
			}
			if (other.InteractType != FollowShooterLeisureInteractType.ResetToPlayer)
			{
				InteractType = other.InteractType;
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
				InteractType = (FollowShooterLeisureInteractType)input.ReadEnum();
				break;
			case 72u:
				FollowShooterId = input.ReadInt32();
				break;
			}
		}
	}
}
