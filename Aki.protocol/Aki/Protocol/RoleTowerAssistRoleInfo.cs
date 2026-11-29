using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerAssistRoleInfo : IMessage<RoleTowerAssistRoleInfo>, IMessage, IEquatable<RoleTowerAssistRoleInfo>, IDeepCloneable<RoleTowerAssistRoleInfo>, IBufferMessage
{
	private static readonly MessageParser<RoleTowerAssistRoleInfo> _parser = new MessageParser<RoleTowerAssistRoleInfo>((Func<RoleTowerAssistRoleInfo>)(() => new RoleTowerAssistRoleInfo()));

	private UnknownFieldSet _unknownFields;

	public const int RoleFieldNumber = 1;

	private RoleTowerRoleBrief role_;

	public const int EnergyFieldNumber = 2;

	private int energy_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleTowerAssistRoleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRoleBrief Role
	{
		get
		{
			return role_;
		}
		set
		{
			role_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Energy
	{
		get
		{
			return energy_;
		}
		set
		{
			energy_ = value;
		}
	}

	public static RoleTowerAssistRoleInfo Create()
	{
		return new RoleTowerAssistRoleInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerAssistRoleInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerAssistRoleInfo(RoleTowerAssistRoleInfo other)
		: this()
	{
		role_ = ((other.role_ != null) ? other.role_.Clone() : null);
		energy_ = other.energy_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerAssistRoleInfo Clone()
	{
		return new RoleTowerAssistRoleInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerAssistRoleInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerAssistRoleInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Role, other.Role))
		{
			return false;
		}
		if (Energy != other.Energy)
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
		if (role_ != null)
		{
			num ^= Role.GetHashCode();
		}
		if (Energy != 0)
		{
			num ^= Energy.GetHashCode();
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
		if (role_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)Role);
		}
		if (Energy != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Energy);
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
		if (role_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Role);
		}
		if (Energy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Energy);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerAssistRoleInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.role_ != null)
		{
			if (role_ == null)
			{
				Role = new RoleTowerRoleBrief();
			}
			Role.MergeFrom(other.Role);
		}
		if (other.Energy != 0)
		{
			Energy = other.Energy;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 10u:
				if (role_ == null)
				{
					Role = new RoleTowerRoleBrief();
				}
				input.ReadMessage((IMessage)(object)Role);
				break;
			case 16u:
				Energy = input.ReadInt32();
				break;
			}
		}
	}
}
