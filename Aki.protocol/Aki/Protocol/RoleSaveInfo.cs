using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleSaveInfo : IMessage<RoleSaveInfo>, IMessage, IEquatable<RoleSaveInfo>, IDeepCloneable<RoleSaveInfo>, IBufferMessage
{
	private static readonly MessageParser<RoleSaveInfo> _parser = new MessageParser<RoleSaveInfo>((Func<RoleSaveInfo>)(() => new RoleSaveInfo()));

	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private int roleId_;

	public const int WeaponIncIdFieldNumber = 2;

	private int weaponIncId_;

	public const int PhantomIncIdFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_phantomIncId_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> phantomIncId_ = new RepeatedField<int>();

	public const int SkillBranchIdFieldNumber = 4;

	private int skillBranchId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleSaveInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleId
	{
		get
		{
			return roleId_;
		}
		set
		{
			roleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeaponIncId
	{
		get
		{
			return weaponIncId_;
		}
		set
		{
			weaponIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PhantomIncId => phantomIncId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkillBranchId
	{
		get
		{
			return skillBranchId_;
		}
		set
		{
			skillBranchId_ = value;
		}
	}

	public static RoleSaveInfo Create()
	{
		return new RoleSaveInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSaveInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSaveInfo(RoleSaveInfo other)
		: this()
	{
		roleId_ = other.roleId_;
		weaponIncId_ = other.weaponIncId_;
		phantomIncId_ = other.phantomIncId_.Clone();
		skillBranchId_ = other.skillBranchId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSaveInfo Clone()
	{
		return new RoleSaveInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleSaveInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleSaveInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (WeaponIncId != other.WeaponIncId)
		{
			return false;
		}
		if (!phantomIncId_.Equals(other.phantomIncId_))
		{
			return false;
		}
		if (SkillBranchId != other.SkillBranchId)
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
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (WeaponIncId != 0)
		{
			num ^= WeaponIncId.GetHashCode();
		}
		num ^= ((object)phantomIncId_).GetHashCode();
		if (SkillBranchId != 0)
		{
			num ^= SkillBranchId.GetHashCode();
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
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoleId);
		}
		if (WeaponIncId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(WeaponIncId);
		}
		phantomIncId_.WriteTo(ref output, _repeated_phantomIncId_codec);
		if (SkillBranchId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(SkillBranchId);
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
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (WeaponIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponIncId);
		}
		num += phantomIncId_.CalculateSize(_repeated_phantomIncId_codec);
		if (SkillBranchId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillBranchId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleSaveInfo other)
	{
		if (other != null)
		{
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.WeaponIncId != 0)
			{
				WeaponIncId = other.WeaponIncId;
			}
			phantomIncId_.Add((IEnumerable<int>)other.phantomIncId_);
			if (other.SkillBranchId != 0)
			{
				SkillBranchId = other.SkillBranchId;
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
				RoleId = input.ReadInt32();
				break;
			case 16u:
				WeaponIncId = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				phantomIncId_.AddEntriesFrom(ref input, _repeated_phantomIncId_codec);
				break;
			case 32u:
				SkillBranchId = input.ReadInt32();
				break;
			}
		}
	}
}
