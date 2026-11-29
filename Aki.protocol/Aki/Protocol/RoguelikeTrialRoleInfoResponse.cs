using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoguelikeTrialRoleInfoResponse)]
public sealed class RoguelikeTrialRoleInfoResponse : IMessage<RoguelikeTrialRoleInfoResponse>, IMessage, IEquatable<RoguelikeTrialRoleInfoResponse>, IDeepCloneable<RoguelikeTrialRoleInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 3;

	private ErrorCode errorCode_;

	public const int ValidTrialRoleIdsFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_validTrialRoleIds_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> validTrialRoleIds_ = new RepeatedField<int>();

	public const int AddLevelFieldNumber = 1;

	private int addLevel_;

	public const int MaxLevelFieldNumber = 7;

	private int maxLevel_;

	public const int RoleLevelFieldNumber = 4;

	private int roleLevel_;

	public const int WeaponLevelFieldNumber = 10;

	private int weaponLevel_;

	public const int RogueInstRoleDatasFieldNumber = 5;

	private static readonly FieldCodec<RogueInstRoleData> _repeated_rogueInstRoleDatas_codec = FieldCodec.ForMessage<RogueInstRoleData>(42u, RogueInstRoleData.Parser);

	private readonly RepeatedField<RogueInstRoleData> rogueInstRoleDatas_ = new RepeatedField<RogueInstRoleData>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ValidTrialRoleIds => validTrialRoleIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AddLevel
	{
		get
		{
			return addLevel_;
		}
		set
		{
			addLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxLevel
	{
		get
		{
			return maxLevel_;
		}
		set
		{
			maxLevel_ = value;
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
	public int WeaponLevel
	{
		get
		{
			return weaponLevel_;
		}
		set
		{
			weaponLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RogueInstRoleData> RogueInstRoleDatas => rogueInstRoleDatas_;

	public static RoguelikeTrialRoleInfoResponse Create()
	{
		return new RoguelikeTrialRoleInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeTrialRoleInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeTrialRoleInfoResponse(RoguelikeTrialRoleInfoResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		validTrialRoleIds_ = other.validTrialRoleIds_.Clone();
		addLevel_ = other.addLevel_;
		maxLevel_ = other.maxLevel_;
		roleLevel_ = other.roleLevel_;
		weaponLevel_ = other.weaponLevel_;
		rogueInstRoleDatas_ = other.rogueInstRoleDatas_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeTrialRoleInfoResponse Clone()
	{
		return new RoguelikeTrialRoleInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoguelikeTrialRoleInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoguelikeTrialRoleInfoResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (!validTrialRoleIds_.Equals(other.validTrialRoleIds_))
		{
			return false;
		}
		if (AddLevel != other.AddLevel)
		{
			return false;
		}
		if (MaxLevel != other.MaxLevel)
		{
			return false;
		}
		if (RoleLevel != other.RoleLevel)
		{
			return false;
		}
		if (WeaponLevel != other.WeaponLevel)
		{
			return false;
		}
		if (!rogueInstRoleDatas_.Equals(other.rogueInstRoleDatas_))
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		num ^= ((object)validTrialRoleIds_).GetHashCode();
		if (AddLevel != 0)
		{
			num ^= AddLevel.GetHashCode();
		}
		if (MaxLevel != 0)
		{
			num ^= MaxLevel.GetHashCode();
		}
		if (RoleLevel != 0)
		{
			num ^= RoleLevel.GetHashCode();
		}
		if (WeaponLevel != 0)
		{
			num ^= WeaponLevel.GetHashCode();
		}
		num ^= ((object)rogueInstRoleDatas_).GetHashCode();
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
		if (AddLevel != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(AddLevel);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)ErrorCode);
		}
		if (RoleLevel != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(RoleLevel);
		}
		rogueInstRoleDatas_.WriteTo(ref output, _repeated_rogueInstRoleDatas_codec);
		if (MaxLevel != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(MaxLevel);
		}
		if (WeaponLevel != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(WeaponLevel);
		}
		validTrialRoleIds_.WriteTo(ref output, _repeated_validTrialRoleIds_codec);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		num += validTrialRoleIds_.CalculateSize(_repeated_validTrialRoleIds_codec);
		if (AddLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AddLevel);
		}
		if (MaxLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxLevel);
		}
		if (RoleLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleLevel);
		}
		if (WeaponLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponLevel);
		}
		num += rogueInstRoleDatas_.CalculateSize(_repeated_rogueInstRoleDatas_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoguelikeTrialRoleInfoResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			validTrialRoleIds_.Add((IEnumerable<int>)other.validTrialRoleIds_);
			if (other.AddLevel != 0)
			{
				AddLevel = other.AddLevel;
			}
			if (other.MaxLevel != 0)
			{
				MaxLevel = other.MaxLevel;
			}
			if (other.RoleLevel != 0)
			{
				RoleLevel = other.RoleLevel;
			}
			if (other.WeaponLevel != 0)
			{
				WeaponLevel = other.WeaponLevel;
			}
			rogueInstRoleDatas_.Add((IEnumerable<RogueInstRoleData>)other.rogueInstRoleDatas_);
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
				AddLevel = input.ReadInt32();
				break;
			case 24u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 32u:
				RoleLevel = input.ReadInt32();
				break;
			case 42u:
				rogueInstRoleDatas_.AddEntriesFrom(ref input, _repeated_rogueInstRoleDatas_codec);
				break;
			case 56u:
				MaxLevel = input.ReadInt32();
				break;
			case 80u:
				WeaponLevel = input.ReadInt32();
				break;
			case 120u:
			case 122u:
				validTrialRoleIds_.AddEntriesFrom(ref input, _repeated_validTrialRoleIds_codec);
				break;
			}
		}
	}
}
