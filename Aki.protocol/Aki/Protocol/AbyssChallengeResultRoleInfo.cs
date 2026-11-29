using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AbyssChallengeResultRoleInfo : IMessage<AbyssChallengeResultRoleInfo>, IMessage, IEquatable<AbyssChallengeResultRoleInfo>, IDeepCloneable<AbyssChallengeResultRoleInfo>, IBufferMessage
{
	private static readonly MessageParser<AbyssChallengeResultRoleInfo> _parser = new MessageParser<AbyssChallengeResultRoleInfo>((Func<AbyssChallengeResultRoleInfo>)(() => new AbyssChallengeResultRoleInfo()));

	private UnknownFieldSet _unknownFields;

	public const int RoleSkinIdFieldNumber = 1;

	private int roleSkinId_;

	public const int RoleLevelFieldNumber = 2;

	private int roleLevel_;

	public const int LittleRoleIdFieldNumber = 3;

	private int littleRoleId_;

	public const int MainHonorFieldNumber = 4;

	private AbyssChallengeRoleHonor mainHonor_;

	public const int OtherHonorFieldNumber = 5;

	private static readonly FieldCodec<AbyssChallengeRoleHonor> _repeated_otherHonor_codec = FieldCodec.ForMessage<AbyssChallengeRoleHonor>(42u, AbyssChallengeRoleHonor.Parser);

	private readonly RepeatedField<AbyssChallengeRoleHonor> otherHonor_ = new RepeatedField<AbyssChallengeRoleHonor>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AbyssChallengeResultRoleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleSkinId
	{
		get
		{
			return roleSkinId_;
		}
		set
		{
			roleSkinId_ = value;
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
	public int LittleRoleId
	{
		get
		{
			return littleRoleId_;
		}
		set
		{
			littleRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssChallengeRoleHonor MainHonor
	{
		get
		{
			return mainHonor_;
		}
		set
		{
			mainHonor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AbyssChallengeRoleHonor> OtherHonor => otherHonor_;

	public static AbyssChallengeResultRoleInfo Create()
	{
		return new AbyssChallengeResultRoleInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssChallengeResultRoleInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssChallengeResultRoleInfo(AbyssChallengeResultRoleInfo other)
		: this()
	{
		roleSkinId_ = other.roleSkinId_;
		roleLevel_ = other.roleLevel_;
		littleRoleId_ = other.littleRoleId_;
		mainHonor_ = ((other.mainHonor_ != null) ? other.mainHonor_.Clone() : null);
		otherHonor_ = other.otherHonor_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssChallengeResultRoleInfo Clone()
	{
		return new AbyssChallengeResultRoleInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AbyssChallengeResultRoleInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AbyssChallengeResultRoleInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleSkinId != other.RoleSkinId)
		{
			return false;
		}
		if (RoleLevel != other.RoleLevel)
		{
			return false;
		}
		if (LittleRoleId != other.LittleRoleId)
		{
			return false;
		}
		if (!object.Equals(MainHonor, other.MainHonor))
		{
			return false;
		}
		if (!otherHonor_.Equals(other.otherHonor_))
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
		if (RoleSkinId != 0)
		{
			num ^= RoleSkinId.GetHashCode();
		}
		if (RoleLevel != 0)
		{
			num ^= RoleLevel.GetHashCode();
		}
		if (LittleRoleId != 0)
		{
			num ^= LittleRoleId.GetHashCode();
		}
		if (mainHonor_ != null)
		{
			num ^= MainHonor.GetHashCode();
		}
		num ^= ((object)otherHonor_).GetHashCode();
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
		if (RoleSkinId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoleSkinId);
		}
		if (RoleLevel != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RoleLevel);
		}
		if (LittleRoleId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(LittleRoleId);
		}
		if (mainHonor_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)MainHonor);
		}
		otherHonor_.WriteTo(ref output, _repeated_otherHonor_codec);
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
		if (RoleSkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleSkinId);
		}
		if (RoleLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleLevel);
		}
		if (LittleRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LittleRoleId);
		}
		if (mainHonor_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MainHonor);
		}
		num += otherHonor_.CalculateSize(_repeated_otherHonor_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AbyssChallengeResultRoleInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.RoleSkinId != 0)
		{
			RoleSkinId = other.RoleSkinId;
		}
		if (other.RoleLevel != 0)
		{
			RoleLevel = other.RoleLevel;
		}
		if (other.LittleRoleId != 0)
		{
			LittleRoleId = other.LittleRoleId;
		}
		if (other.mainHonor_ != null)
		{
			if (mainHonor_ == null)
			{
				MainHonor = new AbyssChallengeRoleHonor();
			}
			MainHonor.MergeFrom(other.MainHonor);
		}
		otherHonor_.Add((IEnumerable<AbyssChallengeRoleHonor>)other.otherHonor_);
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
			case 8u:
				RoleSkinId = input.ReadInt32();
				break;
			case 16u:
				RoleLevel = input.ReadInt32();
				break;
			case 24u:
				LittleRoleId = input.ReadInt32();
				break;
			case 34u:
				if (mainHonor_ == null)
				{
					MainHonor = new AbyssChallengeRoleHonor();
				}
				input.ReadMessage((IMessage)(object)MainHonor);
				break;
			case 42u:
				otherHonor_.AddEntriesFrom(ref input, _repeated_otherHonor_codec);
				break;
			}
		}
	}
}
