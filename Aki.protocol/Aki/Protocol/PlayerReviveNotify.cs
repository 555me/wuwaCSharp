using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PlayerReviveNotify)]
public sealed class PlayerReviveNotify : IMessage<PlayerReviveNotify>, IMessage, IEquatable<PlayerReviveNotify>, IDeepCloneable<PlayerReviveNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 8;

	private int playerId_;

	public const int ReviveTypeFieldNumber = 11;

	private int reviveType_;

	public const int LocationFieldNumber = 1;

	private Vector location_;

	public const int RotatorFieldNumber = 10;

	private Rotator rotator_;

	public const int ReviveRoleInfosFieldNumber = 5;

	private static readonly FieldCodec<ReviveRoleInformation> _repeated_reviveRoleInfos_codec = FieldCodec.ForMessage<ReviveRoleInformation>(42u, ReviveRoleInformation.Parser);

	private readonly RepeatedField<ReviveRoleInformation> reviveRoleInfos_ = new RepeatedField<ReviveRoleInformation>();

	public const int NeedRollbackSubLevelFieldNumber = 7;

	private bool needRollbackSubLevel_;

	public const int RollbackSubLevelFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_rollbackSubLevel_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> rollbackSubLevel_ = new RepeatedField<string>();

	public const int TeleportIdFieldNumber = 15;

	private int teleportId_;

	public const int NeedLoadingFieldNumber = 3;

	private bool needLoading_;

	public const int RollbackHideSubLevelFieldNumber = 6;

	private static readonly FieldCodec<string> _repeated_rollbackHideSubLevel_codec = FieldCodec.ForString(50u);

	private readonly RepeatedField<string> rollbackHideSubLevel_ = new RepeatedField<string>();

	public const int GravityFieldNumber = 14;

	private Vector gravity_;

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
	public int ReviveType
	{
		get
		{
			return reviveType_;
		}
		set
		{
			reviveType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Location
	{
		get
		{
			return location_;
		}
		set
		{
			location_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rotator Rotator
	{
		get
		{
			return rotator_;
		}
		set
		{
			rotator_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ReviveRoleInformation> ReviveRoleInfos => reviveRoleInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NeedRollbackSubLevel
	{
		get
		{
			return needRollbackSubLevel_;
		}
		set
		{
			needRollbackSubLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> RollbackSubLevel => rollbackSubLevel_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TeleportId
	{
		get
		{
			return teleportId_;
		}
		set
		{
			teleportId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NeedLoading
	{
		get
		{
			return needLoading_;
		}
		set
		{
			needLoading_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> RollbackHideSubLevel => rollbackHideSubLevel_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Gravity
	{
		get
		{
			return gravity_;
		}
		set
		{
			gravity_ = value;
		}
	}

	public static PlayerReviveNotify Create()
	{
		return new PlayerReviveNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerReviveNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerReviveNotify(PlayerReviveNotify other)
		: this()
	{
		playerId_ = other.playerId_;
		reviveType_ = other.reviveType_;
		location_ = ((other.location_ != null) ? other.location_.Clone() : null);
		rotator_ = ((other.rotator_ != null) ? other.rotator_.Clone() : null);
		reviveRoleInfos_ = other.reviveRoleInfos_.Clone();
		needRollbackSubLevel_ = other.needRollbackSubLevel_;
		rollbackSubLevel_ = other.rollbackSubLevel_.Clone();
		teleportId_ = other.teleportId_;
		needLoading_ = other.needLoading_;
		rollbackHideSubLevel_ = other.rollbackHideSubLevel_.Clone();
		gravity_ = ((other.gravity_ != null) ? other.gravity_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerReviveNotify Clone()
	{
		return new PlayerReviveNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerReviveNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerReviveNotify other)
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
		if (ReviveType != other.ReviveType)
		{
			return false;
		}
		if (!object.Equals(Location, other.Location))
		{
			return false;
		}
		if (!object.Equals(Rotator, other.Rotator))
		{
			return false;
		}
		if (!reviveRoleInfos_.Equals(other.reviveRoleInfos_))
		{
			return false;
		}
		if (NeedRollbackSubLevel != other.NeedRollbackSubLevel)
		{
			return false;
		}
		if (!rollbackSubLevel_.Equals(other.rollbackSubLevel_))
		{
			return false;
		}
		if (TeleportId != other.TeleportId)
		{
			return false;
		}
		if (NeedLoading != other.NeedLoading)
		{
			return false;
		}
		if (!rollbackHideSubLevel_.Equals(other.rollbackHideSubLevel_))
		{
			return false;
		}
		if (!object.Equals(Gravity, other.Gravity))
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
		if (ReviveType != 0)
		{
			num ^= ReviveType.GetHashCode();
		}
		if (location_ != null)
		{
			num ^= Location.GetHashCode();
		}
		if (rotator_ != null)
		{
			num ^= Rotator.GetHashCode();
		}
		num ^= ((object)reviveRoleInfos_).GetHashCode();
		if (NeedRollbackSubLevel)
		{
			num ^= NeedRollbackSubLevel.GetHashCode();
		}
		num ^= ((object)rollbackSubLevel_).GetHashCode();
		if (TeleportId != 0)
		{
			num ^= TeleportId.GetHashCode();
		}
		if (NeedLoading)
		{
			num ^= NeedLoading.GetHashCode();
		}
		num ^= ((object)rollbackHideSubLevel_).GetHashCode();
		if (gravity_ != null)
		{
			num ^= Gravity.GetHashCode();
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
		if (location_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)Location);
		}
		rollbackSubLevel_.WriteTo(ref output, _repeated_rollbackSubLevel_codec);
		if (NeedLoading)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(NeedLoading);
		}
		reviveRoleInfos_.WriteTo(ref output, _repeated_reviveRoleInfos_codec);
		rollbackHideSubLevel_.WriteTo(ref output, _repeated_rollbackHideSubLevel_codec);
		if (NeedRollbackSubLevel)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(NeedRollbackSubLevel);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(PlayerId);
		}
		if (rotator_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)Rotator);
		}
		if (ReviveType != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(ReviveType);
		}
		if (gravity_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)Gravity);
		}
		if (TeleportId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(TeleportId);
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
		if (ReviveType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReviveType);
		}
		if (location_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Location);
		}
		if (rotator_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rotator);
		}
		num += reviveRoleInfos_.CalculateSize(_repeated_reviveRoleInfos_codec);
		if (NeedRollbackSubLevel)
		{
			num += 2;
		}
		num += rollbackSubLevel_.CalculateSize(_repeated_rollbackSubLevel_codec);
		if (TeleportId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeleportId);
		}
		if (NeedLoading)
		{
			num += 2;
		}
		num += rollbackHideSubLevel_.CalculateSize(_repeated_rollbackHideSubLevel_codec);
		if (gravity_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Gravity);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlayerReviveNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.PlayerId != 0)
		{
			PlayerId = other.PlayerId;
		}
		if (other.ReviveType != 0)
		{
			ReviveType = other.ReviveType;
		}
		if (other.location_ != null)
		{
			if (location_ == null)
			{
				Location = new Vector();
			}
			Location.MergeFrom(other.Location);
		}
		if (other.rotator_ != null)
		{
			if (rotator_ == null)
			{
				Rotator = new Rotator();
			}
			Rotator.MergeFrom(other.Rotator);
		}
		reviveRoleInfos_.Add((IEnumerable<ReviveRoleInformation>)other.reviveRoleInfos_);
		if (other.NeedRollbackSubLevel)
		{
			NeedRollbackSubLevel = other.NeedRollbackSubLevel;
		}
		rollbackSubLevel_.Add((IEnumerable<string>)other.rollbackSubLevel_);
		if (other.TeleportId != 0)
		{
			TeleportId = other.TeleportId;
		}
		if (other.NeedLoading)
		{
			NeedLoading = other.NeedLoading;
		}
		rollbackHideSubLevel_.Add((IEnumerable<string>)other.rollbackHideSubLevel_);
		if (other.gravity_ != null)
		{
			if (gravity_ == null)
			{
				Gravity = new Vector();
			}
			Gravity.MergeFrom(other.Gravity);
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
				if (location_ == null)
				{
					Location = new Vector();
				}
				input.ReadMessage((IMessage)(object)Location);
				break;
			case 18u:
				rollbackSubLevel_.AddEntriesFrom(ref input, _repeated_rollbackSubLevel_codec);
				break;
			case 24u:
				NeedLoading = input.ReadBool();
				break;
			case 42u:
				reviveRoleInfos_.AddEntriesFrom(ref input, _repeated_reviveRoleInfos_codec);
				break;
			case 50u:
				rollbackHideSubLevel_.AddEntriesFrom(ref input, _repeated_rollbackHideSubLevel_codec);
				break;
			case 56u:
				NeedRollbackSubLevel = input.ReadBool();
				break;
			case 64u:
				PlayerId = input.ReadInt32();
				break;
			case 82u:
				if (rotator_ == null)
				{
					Rotator = new Rotator();
				}
				input.ReadMessage((IMessage)(object)Rotator);
				break;
			case 88u:
				ReviveType = input.ReadInt32();
				break;
			case 114u:
				if (gravity_ == null)
				{
					Gravity = new Vector();
				}
				input.ReadMessage((IMessage)(object)Gravity);
				break;
			case 120u:
				TeleportId = input.ReadInt32();
				break;
			}
		}
	}
}
