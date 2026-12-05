using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MatchPlayerInfo : IMessage<MatchPlayerInfo>, IMessage, IEquatable<MatchPlayerInfo>, IDeepCloneable<MatchPlayerInfo>, IBufferMessage
{
	private static readonly MessageParser<MatchPlayerInfo> _parser = new MessageParser<MatchPlayerInfo>((Func<MatchPlayerInfo>)(() => new MatchPlayerInfo()));

	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 1;

	private int playerId_;

	public const int RoleInfoFieldNumber = 2;

	private static readonly FieldCodec<MatchRoleInfo> _repeated_roleInfo_codec = FieldCodec.ForMessage<MatchRoleInfo>(18u, MatchRoleInfo.Parser);

	private readonly RepeatedField<MatchRoleInfo> roleInfo_ = new RepeatedField<MatchRoleInfo>();

	public const int PlayerNameFieldNumber = 3;

	private string playerName_ = "";

	public const int IsConfirmFieldNumber = 4;

	private bool isConfirm_;

	public const int IsReadyFieldNumber = 5;

	private bool isReady_;

	public const int MatchUiStateFieldNumber = 6;

	private EMatchPlayerUiState matchUiState_;

	public const int PsnOnlineIdFieldNumber = 7;

	private string psnOnlineId_ = "";

	public const int AbyssLikeCountFieldNumber = 8;

	private int abyssLikeCount_;

	public const int XboxOnlineIdFieldNumber = 9;

	private string xboxOnlineId_ = "";

	public const int XboxUserIdFieldNumber = 10;

	private int xboxUserId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MatchPlayerInfo> Parser => _parser;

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
	public RepeatedField<MatchRoleInfo> RoleInfo => roleInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PlayerName
	{
		get
		{
			return playerName_;
		}
		set
		{
			playerName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsConfirm
	{
		get
		{
			return isConfirm_;
		}
		set
		{
			isConfirm_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsReady
	{
		get
		{
			return isReady_;
		}
		set
		{
			isReady_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EMatchPlayerUiState MatchUiState
	{
		get
		{
			return matchUiState_;
		}
		set
		{
			matchUiState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PsnOnlineId
	{
		get
		{
			return psnOnlineId_;
		}
		set
		{
			psnOnlineId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AbyssLikeCount
	{
		get
		{
			return abyssLikeCount_;
		}
		set
		{
			abyssLikeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string XboxOnlineId
	{
		get
		{
			return xboxOnlineId_;
		}
		set
		{
			xboxOnlineId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int XboxUserId
	{
		get
		{
			return xboxUserId_;
		}
		set
		{
			xboxUserId_ = value;
		}
	}

	public static MatchPlayerInfo Create()
	{
		return new MatchPlayerInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchPlayerInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchPlayerInfo(MatchPlayerInfo other)
		: this()
	{
		playerId_ = other.playerId_;
		roleInfo_ = other.roleInfo_.Clone();
		playerName_ = other.playerName_;
		isConfirm_ = other.isConfirm_;
		isReady_ = other.isReady_;
		matchUiState_ = other.matchUiState_;
		psnOnlineId_ = other.psnOnlineId_;
		abyssLikeCount_ = other.abyssLikeCount_;
		xboxOnlineId_ = other.xboxOnlineId_;
		xboxUserId_ = other.xboxUserId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchPlayerInfo Clone()
	{
		return new MatchPlayerInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MatchPlayerInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MatchPlayerInfo other)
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
		if (!roleInfo_.Equals(other.roleInfo_))
		{
			return false;
		}
		if (PlayerName != other.PlayerName)
		{
			return false;
		}
		if (IsConfirm != other.IsConfirm)
		{
			return false;
		}
		if (IsReady != other.IsReady)
		{
			return false;
		}
		if (MatchUiState != other.MatchUiState)
		{
			return false;
		}
		if (PsnOnlineId != other.PsnOnlineId)
		{
			return false;
		}
		if (AbyssLikeCount != other.AbyssLikeCount)
		{
			return false;
		}
		if (XboxOnlineId != other.XboxOnlineId)
		{
			return false;
		}
		if (XboxUserId != other.XboxUserId)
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
		num ^= ((object)roleInfo_).GetHashCode();
		if (PlayerName.Length != 0)
		{
			num ^= PlayerName.GetHashCode();
		}
		if (IsConfirm)
		{
			num ^= IsConfirm.GetHashCode();
		}
		if (IsReady)
		{
			num ^= IsReady.GetHashCode();
		}
		if (MatchUiState != EMatchPlayerUiState.Wait)
		{
			num ^= MatchUiState.GetHashCode();
		}
		if (PsnOnlineId.Length != 0)
		{
			num ^= PsnOnlineId.GetHashCode();
		}
		if (AbyssLikeCount != 0)
		{
			num ^= AbyssLikeCount.GetHashCode();
		}
		if (XboxOnlineId.Length != 0)
		{
			num ^= XboxOnlineId.GetHashCode();
		}
		if (XboxUserId != 0)
		{
			num ^= XboxUserId.GetHashCode();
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
		roleInfo_.WriteTo(ref output, _repeated_roleInfo_codec);
		if (PlayerName.Length != 0)
		{
			output.WriteRawTag((byte)26);
			output.WriteString(PlayerName);
		}
		if (IsConfirm)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsConfirm);
		}
		if (IsReady)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(IsReady);
		}
		if (MatchUiState != EMatchPlayerUiState.Wait)
		{
			output.WriteRawTag((byte)48);
			output.WriteEnum((int)MatchUiState);
		}
		if (PsnOnlineId.Length != 0)
		{
			output.WriteRawTag((byte)58);
			output.WriteString(PsnOnlineId);
		}
		if (AbyssLikeCount != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(AbyssLikeCount);
		}
		if (XboxOnlineId.Length != 0)
		{
			output.WriteRawTag((byte)74);
			output.WriteString(XboxOnlineId);
		}
		if (XboxUserId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(XboxUserId);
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
		num += roleInfo_.CalculateSize(_repeated_roleInfo_codec);
		if (PlayerName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PlayerName);
		}
		if (IsConfirm)
		{
			num += 2;
		}
		if (IsReady)
		{
			num += 2;
		}
		if (MatchUiState != EMatchPlayerUiState.Wait)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MatchUiState);
		}
		if (PsnOnlineId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PsnOnlineId);
		}
		if (AbyssLikeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AbyssLikeCount);
		}
		if (XboxOnlineId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(XboxOnlineId);
		}
		if (XboxUserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(XboxUserId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MatchPlayerInfo other)
	{
		if (other != null)
		{
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			roleInfo_.Add((IEnumerable<MatchRoleInfo>)other.roleInfo_);
			if (other.PlayerName.Length != 0)
			{
				PlayerName = other.PlayerName;
			}
			if (other.IsConfirm)
			{
				IsConfirm = other.IsConfirm;
			}
			if (other.IsReady)
			{
				IsReady = other.IsReady;
			}
			if (other.MatchUiState != EMatchPlayerUiState.Wait)
			{
				MatchUiState = other.MatchUiState;
			}
			if (other.PsnOnlineId.Length != 0)
			{
				PsnOnlineId = other.PsnOnlineId;
			}
			if (other.AbyssLikeCount != 0)
			{
				AbyssLikeCount = other.AbyssLikeCount;
			}
			if (other.XboxOnlineId.Length != 0)
			{
				XboxOnlineId = other.XboxOnlineId;
			}
			if (other.XboxUserId != 0)
			{
				XboxUserId = other.XboxUserId;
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
				roleInfo_.AddEntriesFrom(ref input, _repeated_roleInfo_codec);
				break;
			case 26u:
				PlayerName = input.ReadString();
				break;
			case 32u:
				IsConfirm = input.ReadBool();
				break;
			case 40u:
				IsReady = input.ReadBool();
				break;
			case 48u:
				MatchUiState = (EMatchPlayerUiState)input.ReadEnum();
				break;
			case 58u:
				PsnOnlineId = input.ReadString();
				break;
			case 64u:
				AbyssLikeCount = input.ReadInt32();
				break;
			case 74u:
				XboxOnlineId = input.ReadString();
				break;
			case 80u:
				XboxUserId = input.ReadInt32();
				break;
			}
		}
	}
}
