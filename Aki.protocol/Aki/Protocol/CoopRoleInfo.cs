using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CoopRoleInfo : IMessage<CoopRoleInfo>, IMessage, IEquatable<CoopRoleInfo>, IDeepCloneable<CoopRoleInfo>, IBufferMessage
{
	private static readonly MessageParser<CoopRoleInfo> _parser = new MessageParser<CoopRoleInfo>((Func<CoopRoleInfo>)(() => new CoopRoleInfo()));

	private UnknownFieldSet _unknownFields;

	public const int CoopRoleIdFieldNumber = 1;

	private int coopRoleId_;

	public const int RoleLevelFieldNumber = 2;

	private int roleLevel_;

	public const int RewardLevelFieldNumber = 3;

	private int rewardLevel_;

	public const int FinishTimeFieldNumber = 4;

	private long finishTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CoopRoleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CoopRoleId
	{
		get
		{
			return coopRoleId_;
		}
		set
		{
			coopRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleLevel
	{
		get
		{
			return roleLevel_;
		}
		set
		{
			roleLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RewardLevel
	{
		get
		{
			return rewardLevel_;
		}
		set
		{
			rewardLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FinishTime
	{
		get
		{
			return finishTime_;
		}
		set
		{
			finishTime_ = value;
		}
	}

	public static CoopRoleInfo Create()
	{
		return new CoopRoleInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CoopRoleInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CoopRoleInfo(CoopRoleInfo other)
		: this()
	{
		coopRoleId_ = other.coopRoleId_;
		roleLevel_ = other.roleLevel_;
		rewardLevel_ = other.rewardLevel_;
		finishTime_ = other.finishTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CoopRoleInfo Clone()
	{
		return new CoopRoleInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CoopRoleInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CoopRoleInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CoopRoleId != other.CoopRoleId)
		{
			return false;
		}
		if (RoleLevel != other.RoleLevel)
		{
			return false;
		}
		if (RewardLevel != other.RewardLevel)
		{
			return false;
		}
		if (FinishTime != other.FinishTime)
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
		if (CoopRoleId != 0)
		{
			num ^= CoopRoleId.GetHashCode();
		}
		if (RoleLevel != 0)
		{
			num ^= RoleLevel.GetHashCode();
		}
		if (RewardLevel != 0)
		{
			num ^= RewardLevel.GetHashCode();
		}
		if (FinishTime != 0L)
		{
			num ^= FinishTime.GetHashCode();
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
		if (CoopRoleId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CoopRoleId);
		}
		if (RoleLevel != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RoleLevel);
		}
		if (RewardLevel != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RewardLevel);
		}
		if (FinishTime != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(FinishTime);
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
		if (CoopRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CoopRoleId);
		}
		if (RoleLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleLevel);
		}
		if (RewardLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardLevel);
		}
		if (FinishTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FinishTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CoopRoleInfo other)
	{
		if (other != null)
		{
			if (other.CoopRoleId != 0)
			{
				CoopRoleId = other.CoopRoleId;
			}
			if (other.RoleLevel != 0)
			{
				RoleLevel = other.RoleLevel;
			}
			if (other.RewardLevel != 0)
			{
				RewardLevel = other.RewardLevel;
			}
			if (other.FinishTime != 0L)
			{
				FinishTime = other.FinishTime;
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
				CoopRoleId = input.ReadInt32();
				break;
			case 16u:
				RoleLevel = input.ReadInt32();
				break;
			case 24u:
				RewardLevel = input.ReadInt32();
				break;
			case 32u:
				FinishTime = input.ReadInt64();
				break;
			}
		}
	}
}
