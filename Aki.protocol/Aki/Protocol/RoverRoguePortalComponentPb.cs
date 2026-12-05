using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoverRoguePortalComponentPb : IMessage<RoverRoguePortalComponentPb>, IMessage, IEquatable<RoverRoguePortalComponentPb>, IDeepCloneable<RoverRoguePortalComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RewardTypeFieldNumber = 1;

	private int rewardType_;

	public const int BlessRoleIdFieldNumber = 2;

	private int blessRoleId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RewardType
	{
		get
		{
			return rewardType_;
		}
		set
		{
			rewardType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BlessRoleId
	{
		get
		{
			return blessRoleId_;
		}
		set
		{
			blessRoleId_ = value;
		}
	}

	public static RoverRoguePortalComponentPb Create()
	{
		return new RoverRoguePortalComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRoguePortalComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRoguePortalComponentPb(RoverRoguePortalComponentPb other)
		: this()
	{
		rewardType_ = other.rewardType_;
		blessRoleId_ = other.blessRoleId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRoguePortalComponentPb Clone()
	{
		return new RoverRoguePortalComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRoguePortalComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRoguePortalComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RewardType != other.RewardType)
		{
			return false;
		}
		if (BlessRoleId != other.BlessRoleId)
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
		if (RewardType != 0)
		{
			num ^= RewardType.GetHashCode();
		}
		if (BlessRoleId != 0)
		{
			num ^= BlessRoleId.GetHashCode();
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
		if (RewardType != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RewardType);
		}
		if (BlessRoleId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(BlessRoleId);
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
		if (RewardType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardType);
		}
		if (BlessRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BlessRoleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRoguePortalComponentPb other)
	{
		if (other != null)
		{
			if (other.RewardType != 0)
			{
				RewardType = other.RewardType;
			}
			if (other.BlessRoleId != 0)
			{
				BlessRoleId = other.BlessRoleId;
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
				RewardType = input.ReadInt32();
				break;
			case 16u:
				BlessRoleId = input.ReadInt32();
				break;
			}
		}
	}
}
