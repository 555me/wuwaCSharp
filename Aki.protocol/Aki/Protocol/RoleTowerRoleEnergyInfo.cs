using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerRoleEnergyInfo : IMessage<RoleTowerRoleEnergyInfo>, IMessage, IEquatable<RoleTowerRoleEnergyInfo>, IDeepCloneable<RoleTowerRoleEnergyInfo>, IBufferMessage
{
	private static readonly MessageParser<RoleTowerRoleEnergyInfo> _parser = new MessageParser<RoleTowerRoleEnergyInfo>((Func<RoleTowerRoleEnergyInfo>)(() => new RoleTowerRoleEnergyInfo()));

	private UnknownFieldSet _unknownFields;

	public const int RoleIdOrTrialRoleIdFieldNumber = 1;

	private int roleIdOrTrialRoleId_;

	public const int TrialRoleIdFieldNumber = 2;

	private int trialRoleId_;

	public const int CurEnergyFieldNumber = 3;

	private int curEnergy_;

	public const int MaxEnergyFieldNumber = 4;

	private int maxEnergy_;

	public const int EnergyCostFieldNumber = 5;

	private int energyCost_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleTowerRoleEnergyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleIdOrTrialRoleId
	{
		get
		{
			return roleIdOrTrialRoleId_;
		}
		set
		{
			roleIdOrTrialRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TrialRoleId
	{
		get
		{
			return trialRoleId_;
		}
		set
		{
			trialRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurEnergy
	{
		get
		{
			return curEnergy_;
		}
		set
		{
			curEnergy_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxEnergy
	{
		get
		{
			return maxEnergy_;
		}
		set
		{
			maxEnergy_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EnergyCost
	{
		get
		{
			return energyCost_;
		}
		set
		{
			energyCost_ = value;
		}
	}

	public static RoleTowerRoleEnergyInfo Create()
	{
		return new RoleTowerRoleEnergyInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRoleEnergyInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRoleEnergyInfo(RoleTowerRoleEnergyInfo other)
		: this()
	{
		roleIdOrTrialRoleId_ = other.roleIdOrTrialRoleId_;
		trialRoleId_ = other.trialRoleId_;
		curEnergy_ = other.curEnergy_;
		maxEnergy_ = other.maxEnergy_;
		energyCost_ = other.energyCost_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRoleEnergyInfo Clone()
	{
		return new RoleTowerRoleEnergyInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerRoleEnergyInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerRoleEnergyInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleIdOrTrialRoleId != other.RoleIdOrTrialRoleId)
		{
			return false;
		}
		if (TrialRoleId != other.TrialRoleId)
		{
			return false;
		}
		if (CurEnergy != other.CurEnergy)
		{
			return false;
		}
		if (MaxEnergy != other.MaxEnergy)
		{
			return false;
		}
		if (EnergyCost != other.EnergyCost)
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
		if (RoleIdOrTrialRoleId != 0)
		{
			num ^= RoleIdOrTrialRoleId.GetHashCode();
		}
		if (TrialRoleId != 0)
		{
			num ^= TrialRoleId.GetHashCode();
		}
		if (CurEnergy != 0)
		{
			num ^= CurEnergy.GetHashCode();
		}
		if (MaxEnergy != 0)
		{
			num ^= MaxEnergy.GetHashCode();
		}
		if (EnergyCost != 0)
		{
			num ^= EnergyCost.GetHashCode();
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
		if (RoleIdOrTrialRoleId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoleIdOrTrialRoleId);
		}
		if (TrialRoleId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(TrialRoleId);
		}
		if (CurEnergy != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(CurEnergy);
		}
		if (MaxEnergy != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(MaxEnergy);
		}
		if (EnergyCost != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(EnergyCost);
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
		if (RoleIdOrTrialRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleIdOrTrialRoleId);
		}
		if (TrialRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TrialRoleId);
		}
		if (CurEnergy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurEnergy);
		}
		if (MaxEnergy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxEnergy);
		}
		if (EnergyCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergyCost);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerRoleEnergyInfo other)
	{
		if (other != null)
		{
			if (other.RoleIdOrTrialRoleId != 0)
			{
				RoleIdOrTrialRoleId = other.RoleIdOrTrialRoleId;
			}
			if (other.TrialRoleId != 0)
			{
				TrialRoleId = other.TrialRoleId;
			}
			if (other.CurEnergy != 0)
			{
				CurEnergy = other.CurEnergy;
			}
			if (other.MaxEnergy != 0)
			{
				MaxEnergy = other.MaxEnergy;
			}
			if (other.EnergyCost != 0)
			{
				EnergyCost = other.EnergyCost;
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
				RoleIdOrTrialRoleId = input.ReadInt32();
				break;
			case 16u:
				TrialRoleId = input.ReadInt32();
				break;
			case 24u:
				CurEnergy = input.ReadInt32();
				break;
			case 32u:
				MaxEnergy = input.ReadInt32();
				break;
			case 40u:
				EnergyCost = input.ReadInt32();
				break;
			}
		}
	}
}
