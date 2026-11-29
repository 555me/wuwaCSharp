using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PlayerFightRolesInfo : IMessage<PlayerFightRolesInfo>, IMessage, IEquatable<PlayerFightRolesInfo>, IDeepCloneable<PlayerFightRolesInfo>, IBufferMessage
{
	private static readonly MessageParser<PlayerFightRolesInfo> _parser = new MessageParser<PlayerFightRolesInfo>((Func<PlayerFightRolesInfo>)(() => new PlayerFightRolesInfo()));

	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 1;

	private int playerId_;

	public const int FightRolesInfoFieldNumber = 2;

	private static readonly FieldCodec<FightRoleInformation> _repeated_fightRolesInfo_codec = FieldCodec.ForMessage<FightRoleInformation>(18u, FightRoleInformation.Parser);

	private readonly RepeatedField<FightRoleInformation> fightRolesInfo_ = new RepeatedField<FightRoleInformation>();

	public const int IsPhantomFieldNumber = 3;

	private bool isPhantom_;

	public const int IsRetainFieldNumber = 4;

	private bool isRetain_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PlayerFightRolesInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FightRoleInformation> FightRolesInfo => fightRolesInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsPhantom
	{
		get
		{
			return isPhantom_;
		}
		set
		{
			isPhantom_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsRetain
	{
		get
		{
			return isRetain_;
		}
		set
		{
			isRetain_ = value;
		}
	}

	public static PlayerFightRolesInfo Create()
	{
		return new PlayerFightRolesInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerFightRolesInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerFightRolesInfo(PlayerFightRolesInfo other)
		: this()
	{
		playerId_ = other.playerId_;
		fightRolesInfo_ = other.fightRolesInfo_.Clone();
		isPhantom_ = other.isPhantom_;
		isRetain_ = other.isRetain_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerFightRolesInfo Clone()
	{
		return new PlayerFightRolesInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerFightRolesInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerFightRolesInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (!fightRolesInfo_.Equals(other.fightRolesInfo_))
		{
			return false;
		}
		if (IsPhantom != other.IsPhantom)
		{
			return false;
		}
		if (IsRetain != other.IsRetain)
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
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		num ^= ((object)fightRolesInfo_).GetHashCode();
		if (IsPhantom)
		{
			num ^= IsPhantom.GetHashCode();
		}
		if (IsRetain)
		{
			num ^= IsRetain.GetHashCode();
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
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PlayerId);
		}
		fightRolesInfo_.WriteTo(ref output, _repeated_fightRolesInfo_codec);
		if (IsPhantom)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsPhantom);
		}
		if (IsRetain)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsRetain);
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
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		num += fightRolesInfo_.CalculateSize(_repeated_fightRolesInfo_codec);
		if (IsPhantom)
		{
			num += 2;
		}
		if (IsRetain)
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
	public void MergeFrom(PlayerFightRolesInfo other)
	{
		if (other != null)
		{
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			fightRolesInfo_.Add((IEnumerable<FightRoleInformation>)other.fightRolesInfo_);
			if (other.IsPhantom)
			{
				IsPhantom = other.IsPhantom;
			}
			if (other.IsRetain)
			{
				IsRetain = other.IsRetain;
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
				PlayerId = input.ReadInt32();
				break;
			case 18u:
				fightRolesInfo_.AddEntriesFrom(ref input, _repeated_fightRolesInfo_codec);
				break;
			case 24u:
				IsPhantom = input.ReadBool();
				break;
			case 32u:
				IsRetain = input.ReadBool();
				break;
			}
		}
	}
}
