using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PlayerDetails : IMessage<PlayerDetails>, IMessage, IEquatable<PlayerDetails>, IDeepCloneable<PlayerDetails>, IBufferMessage
{
	private static readonly MessageParser<PlayerDetails> _parser = new MessageParser<PlayerDetails>((Func<PlayerDetails>)(() => new PlayerDetails()));

	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 1;

	private int playerId_;

	public const int NameFieldNumber = 2;

	private string name_ = "";

	public const int LevelFieldNumber = 3;

	private int level_;

	public const int OriginWorldLevelFieldNumber = 4;

	private int originWorldLevel_;

	public const int CurWorldLevelFieldNumber = 5;

	private int curWorldLevel_;

	public const int HeadIdFieldNumber = 6;

	private int headId_;

	public const int HeadFrameIdFieldNumber = 7;

	private int headFrameId_;

	public const int SignatureFieldNumber = 8;

	private string signature_ = "";

	public const int IsOnlineFieldNumber = 9;

	private bool isOnline_;

	public const int IsCanLobbyOnlineFieldNumber = 10;

	private bool isCanLobbyOnline_;

	public const int LastOfflineTimeFieldNumber = 11;

	private long lastOfflineTime_;

	public const int TeamMemberCountFieldNumber = 12;

	private int teamMemberCount_;

	public const int LevelGapFieldNumber = 13;

	private int levelGap_;

	public const int BirthdayFieldNumber = 14;

	private int birthday_;

	public const int RoleShowListFieldNumber = 15;

	private static readonly FieldCodec<RoleShowEntry> _repeated_roleShowList_codec = FieldCodec.ForMessage<RoleShowEntry>(122u, RoleShowEntry.Parser);

	private readonly RepeatedField<RoleShowEntry> roleShowList_ = new RepeatedField<RoleShowEntry>();

	public const int CardShowListFieldNumber = 16;

	private static readonly FieldCodec<int> _repeated_cardShowList_codec = FieldCodec.ForInt32(130u);

	private readonly RepeatedField<int> cardShowList_ = new RepeatedField<int>();

	public const int CurCardFieldNumber = 17;

	private int curCard_;

	public const int DisplayBirthdayFieldNumber = 18;

	private bool displayBirthday_;

	public const int LastEnterMultiWillTimeFieldNumber = 19;

	private long lastEnterMultiWillTime_;

	public const int PsnUserIdFieldNumber = 20;

	private string psnUserId_ = "";

	public const int PsnOnlineIdFieldNumber = 21;

	private string psnOnlineId_ = "";

	public const int PsnAccountIdFieldNumber = 22;

	private string psnAccountId_ = "";

	public const int MatchPsnUserFieldNumber = 23;

	private bool matchPsnUser_;

	public const int PsnSocialStateFieldNumber = 24;

	private int psnSocialState_;

	public const int PlayerTitleIdFieldNumber = 25;

	private int playerTitleId_;

	public const int PlayerTitleExtraParamFieldNumber = 26;

	private int playerTitleExtraParam_;

	public const int SexFieldNumber = 27;

	private int sex_;

	public const int DeactivationFieldNumber = 28;

	private bool deactivation_;

	public const int XboxUserIdFieldNumber = 29;

	private string xboxUserId_ = "";

	public const int XboxOnlineIdFieldNumber = 30;

	private string xboxOnlineId_ = "";

	public const int XboxAccountIdFieldNumber = 31;

	private string xboxAccountId_ = "";

	public const int MatchXboxUserFieldNumber = 32;

	private bool matchXboxUser_;

	public const int XboxSocialStateFieldNumber = 33;

	private int xboxSocialState_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PlayerDetails> Parser => _parser;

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
	public string Name
	{
		get
		{
			return name_;
		}
		set
		{
			name_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OriginWorldLevel
	{
		get
		{
			return originWorldLevel_;
		}
		set
		{
			originWorldLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurWorldLevel
	{
		get
		{
			return curWorldLevel_;
		}
		set
		{
			curWorldLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HeadId
	{
		get
		{
			return headId_;
		}
		set
		{
			headId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HeadFrameId
	{
		get
		{
			return headFrameId_;
		}
		set
		{
			headFrameId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Signature
	{
		get
		{
			return signature_;
		}
		set
		{
			signature_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsOnline
	{
		get
		{
			return isOnline_;
		}
		set
		{
			isOnline_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsCanLobbyOnline
	{
		get
		{
			return isCanLobbyOnline_;
		}
		set
		{
			isCanLobbyOnline_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LastOfflineTime
	{
		get
		{
			return lastOfflineTime_;
		}
		set
		{
			lastOfflineTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TeamMemberCount
	{
		get
		{
			return teamMemberCount_;
		}
		set
		{
			teamMemberCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelGap
	{
		get
		{
			return levelGap_;
		}
		set
		{
			levelGap_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Birthday
	{
		get
		{
			return birthday_;
		}
		set
		{
			birthday_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleShowEntry> RoleShowList => roleShowList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> CardShowList => cardShowList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurCard
	{
		get
		{
			return curCard_;
		}
		set
		{
			curCard_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DisplayBirthday
	{
		get
		{
			return displayBirthday_;
		}
		set
		{
			displayBirthday_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LastEnterMultiWillTime
	{
		get
		{
			return lastEnterMultiWillTime_;
		}
		set
		{
			lastEnterMultiWillTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PsnUserId
	{
		get
		{
			return psnUserId_;
		}
		set
		{
			psnUserId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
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
	public string PsnAccountId
	{
		get
		{
			return psnAccountId_;
		}
		set
		{
			psnAccountId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MatchPsnUser
	{
		get
		{
			return matchPsnUser_;
		}
		set
		{
			matchPsnUser_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PsnSocialState
	{
		get
		{
			return psnSocialState_;
		}
		set
		{
			psnSocialState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerTitleId
	{
		get
		{
			return playerTitleId_;
		}
		set
		{
			playerTitleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerTitleExtraParam
	{
		get
		{
			return playerTitleExtraParam_;
		}
		set
		{
			playerTitleExtraParam_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Sex
	{
		get
		{
			return sex_;
		}
		set
		{
			sex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Deactivation
	{
		get
		{
			return deactivation_;
		}
		set
		{
			deactivation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string XboxUserId
	{
		get
		{
			return xboxUserId_;
		}
		set
		{
			xboxUserId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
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
	public string XboxAccountId
	{
		get
		{
			return xboxAccountId_;
		}
		set
		{
			xboxAccountId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MatchXboxUser
	{
		get
		{
			return matchXboxUser_;
		}
		set
		{
			matchXboxUser_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int XboxSocialState
	{
		get
		{
			return xboxSocialState_;
		}
		set
		{
			xboxSocialState_ = value;
		}
	}

	public static PlayerDetails Create()
	{
		return new PlayerDetails();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerDetails()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerDetails(PlayerDetails other)
		: this()
	{
		playerId_ = other.playerId_;
		name_ = other.name_;
		level_ = other.level_;
		originWorldLevel_ = other.originWorldLevel_;
		curWorldLevel_ = other.curWorldLevel_;
		headId_ = other.headId_;
		headFrameId_ = other.headFrameId_;
		signature_ = other.signature_;
		isOnline_ = other.isOnline_;
		isCanLobbyOnline_ = other.isCanLobbyOnline_;
		lastOfflineTime_ = other.lastOfflineTime_;
		teamMemberCount_ = other.teamMemberCount_;
		levelGap_ = other.levelGap_;
		birthday_ = other.birthday_;
		roleShowList_ = other.roleShowList_.Clone();
		cardShowList_ = other.cardShowList_.Clone();
		curCard_ = other.curCard_;
		displayBirthday_ = other.displayBirthday_;
		lastEnterMultiWillTime_ = other.lastEnterMultiWillTime_;
		psnUserId_ = other.psnUserId_;
		psnOnlineId_ = other.psnOnlineId_;
		psnAccountId_ = other.psnAccountId_;
		matchPsnUser_ = other.matchPsnUser_;
		psnSocialState_ = other.psnSocialState_;
		playerTitleId_ = other.playerTitleId_;
		playerTitleExtraParam_ = other.playerTitleExtraParam_;
		sex_ = other.sex_;
		deactivation_ = other.deactivation_;
		xboxUserId_ = other.xboxUserId_;
		xboxOnlineId_ = other.xboxOnlineId_;
		xboxAccountId_ = other.xboxAccountId_;
		matchXboxUser_ = other.matchXboxUser_;
		xboxSocialState_ = other.xboxSocialState_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerDetails Clone()
	{
		return new PlayerDetails(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerDetails);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerDetails other)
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
		if (Name != other.Name)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (OriginWorldLevel != other.OriginWorldLevel)
		{
			return false;
		}
		if (CurWorldLevel != other.CurWorldLevel)
		{
			return false;
		}
		if (HeadId != other.HeadId)
		{
			return false;
		}
		if (HeadFrameId != other.HeadFrameId)
		{
			return false;
		}
		if (Signature != other.Signature)
		{
			return false;
		}
		if (IsOnline != other.IsOnline)
		{
			return false;
		}
		if (IsCanLobbyOnline != other.IsCanLobbyOnline)
		{
			return false;
		}
		if (LastOfflineTime != other.LastOfflineTime)
		{
			return false;
		}
		if (TeamMemberCount != other.TeamMemberCount)
		{
			return false;
		}
		if (LevelGap != other.LevelGap)
		{
			return false;
		}
		if (Birthday != other.Birthday)
		{
			return false;
		}
		if (!roleShowList_.Equals(other.roleShowList_))
		{
			return false;
		}
		if (!cardShowList_.Equals(other.cardShowList_))
		{
			return false;
		}
		if (CurCard != other.CurCard)
		{
			return false;
		}
		if (DisplayBirthday != other.DisplayBirthday)
		{
			return false;
		}
		if (LastEnterMultiWillTime != other.LastEnterMultiWillTime)
		{
			return false;
		}
		if (PsnUserId != other.PsnUserId)
		{
			return false;
		}
		if (PsnOnlineId != other.PsnOnlineId)
		{
			return false;
		}
		if (PsnAccountId != other.PsnAccountId)
		{
			return false;
		}
		if (MatchPsnUser != other.MatchPsnUser)
		{
			return false;
		}
		if (PsnSocialState != other.PsnSocialState)
		{
			return false;
		}
		if (PlayerTitleId != other.PlayerTitleId)
		{
			return false;
		}
		if (PlayerTitleExtraParam != other.PlayerTitleExtraParam)
		{
			return false;
		}
		if (Sex != other.Sex)
		{
			return false;
		}
		if (Deactivation != other.Deactivation)
		{
			return false;
		}
		if (XboxUserId != other.XboxUserId)
		{
			return false;
		}
		if (XboxOnlineId != other.XboxOnlineId)
		{
			return false;
		}
		if (XboxAccountId != other.XboxAccountId)
		{
			return false;
		}
		if (MatchXboxUser != other.MatchXboxUser)
		{
			return false;
		}
		if (XboxSocialState != other.XboxSocialState)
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (OriginWorldLevel != 0)
		{
			num ^= OriginWorldLevel.GetHashCode();
		}
		if (CurWorldLevel != 0)
		{
			num ^= CurWorldLevel.GetHashCode();
		}
		if (HeadId != 0)
		{
			num ^= HeadId.GetHashCode();
		}
		if (HeadFrameId != 0)
		{
			num ^= HeadFrameId.GetHashCode();
		}
		if (Signature.Length != 0)
		{
			num ^= Signature.GetHashCode();
		}
		if (IsOnline)
		{
			num ^= IsOnline.GetHashCode();
		}
		if (IsCanLobbyOnline)
		{
			num ^= IsCanLobbyOnline.GetHashCode();
		}
		if (LastOfflineTime != 0L)
		{
			num ^= LastOfflineTime.GetHashCode();
		}
		if (TeamMemberCount != 0)
		{
			num ^= TeamMemberCount.GetHashCode();
		}
		if (LevelGap != 0)
		{
			num ^= LevelGap.GetHashCode();
		}
		if (Birthday != 0)
		{
			num ^= Birthday.GetHashCode();
		}
		num ^= ((object)roleShowList_).GetHashCode();
		num ^= ((object)cardShowList_).GetHashCode();
		if (CurCard != 0)
		{
			num ^= CurCard.GetHashCode();
		}
		if (DisplayBirthday)
		{
			num ^= DisplayBirthday.GetHashCode();
		}
		if (LastEnterMultiWillTime != 0L)
		{
			num ^= LastEnterMultiWillTime.GetHashCode();
		}
		if (PsnUserId.Length != 0)
		{
			num ^= PsnUserId.GetHashCode();
		}
		if (PsnOnlineId.Length != 0)
		{
			num ^= PsnOnlineId.GetHashCode();
		}
		if (PsnAccountId.Length != 0)
		{
			num ^= PsnAccountId.GetHashCode();
		}
		if (MatchPsnUser)
		{
			num ^= MatchPsnUser.GetHashCode();
		}
		if (PsnSocialState != 0)
		{
			num ^= PsnSocialState.GetHashCode();
		}
		if (PlayerTitleId != 0)
		{
			num ^= PlayerTitleId.GetHashCode();
		}
		if (PlayerTitleExtraParam != 0)
		{
			num ^= PlayerTitleExtraParam.GetHashCode();
		}
		if (Sex != 0)
		{
			num ^= Sex.GetHashCode();
		}
		if (Deactivation)
		{
			num ^= Deactivation.GetHashCode();
		}
		if (XboxUserId.Length != 0)
		{
			num ^= XboxUserId.GetHashCode();
		}
		if (XboxOnlineId.Length != 0)
		{
			num ^= XboxOnlineId.GetHashCode();
		}
		if (XboxAccountId.Length != 0)
		{
			num ^= XboxAccountId.GetHashCode();
		}
		if (MatchXboxUser)
		{
			num ^= MatchXboxUser.GetHashCode();
		}
		if (XboxSocialState != 0)
		{
			num ^= XboxSocialState.GetHashCode();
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
		if (Name.Length != 0)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(Name);
		}
		if (Level != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Level);
		}
		if (OriginWorldLevel != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(OriginWorldLevel);
		}
		if (CurWorldLevel != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(CurWorldLevel);
		}
		if (HeadId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(HeadId);
		}
		if (HeadFrameId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(HeadFrameId);
		}
		if (Signature.Length != 0)
		{
			output.WriteRawTag((byte)66);
			output.WriteString(Signature);
		}
		if (IsOnline)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(IsOnline);
		}
		if (IsCanLobbyOnline)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(IsCanLobbyOnline);
		}
		if (LastOfflineTime != 0L)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt64(LastOfflineTime);
		}
		if (TeamMemberCount != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(TeamMemberCount);
		}
		if (LevelGap != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(LevelGap);
		}
		if (Birthday != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(Birthday);
		}
		roleShowList_.WriteTo(ref output, _repeated_roleShowList_codec);
		cardShowList_.WriteTo(ref output, _repeated_cardShowList_codec);
		if (CurCard != 0)
		{
			output.WriteRawTag((byte)136, (byte)1);
			output.WriteInt32(CurCard);
		}
		if (DisplayBirthday)
		{
			output.WriteRawTag((byte)144, (byte)1);
			output.WriteBool(DisplayBirthday);
		}
		if (LastEnterMultiWillTime != 0L)
		{
			output.WriteRawTag((byte)152, (byte)1);
			output.WriteInt64(LastEnterMultiWillTime);
		}
		if (PsnUserId.Length != 0)
		{
			output.WriteRawTag((byte)162, (byte)1);
			output.WriteString(PsnUserId);
		}
		if (PsnOnlineId.Length != 0)
		{
			output.WriteRawTag((byte)170, (byte)1);
			output.WriteString(PsnOnlineId);
		}
		if (PsnAccountId.Length != 0)
		{
			output.WriteRawTag((byte)178, (byte)1);
			output.WriteString(PsnAccountId);
		}
		if (MatchPsnUser)
		{
			output.WriteRawTag((byte)184, (byte)1);
			output.WriteBool(MatchPsnUser);
		}
		if (PsnSocialState != 0)
		{
			output.WriteRawTag((byte)192, (byte)1);
			output.WriteInt32(PsnSocialState);
		}
		if (PlayerTitleId != 0)
		{
			output.WriteRawTag((byte)200, (byte)1);
			output.WriteInt32(PlayerTitleId);
		}
		if (PlayerTitleExtraParam != 0)
		{
			output.WriteRawTag((byte)208, (byte)1);
			output.WriteInt32(PlayerTitleExtraParam);
		}
		if (Sex != 0)
		{
			output.WriteRawTag((byte)216, (byte)1);
			output.WriteInt32(Sex);
		}
		if (Deactivation)
		{
			output.WriteRawTag((byte)224, (byte)1);
			output.WriteBool(Deactivation);
		}
		if (XboxUserId.Length != 0)
		{
			output.WriteRawTag((byte)234, (byte)1);
			output.WriteString(XboxUserId);
		}
		if (XboxOnlineId.Length != 0)
		{
			output.WriteRawTag((byte)242, (byte)1);
			output.WriteString(XboxOnlineId);
		}
		if (XboxAccountId.Length != 0)
		{
			output.WriteRawTag((byte)250, (byte)1);
			output.WriteString(XboxAccountId);
		}
		if (MatchXboxUser)
		{
			output.WriteRawTag((byte)128, (byte)2);
			output.WriteBool(MatchXboxUser);
		}
		if (XboxSocialState != 0)
		{
			output.WriteRawTag((byte)136, (byte)2);
			output.WriteInt32(XboxSocialState);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (OriginWorldLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OriginWorldLevel);
		}
		if (CurWorldLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurWorldLevel);
		}
		if (HeadId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeadId);
		}
		if (HeadFrameId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeadFrameId);
		}
		if (Signature.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Signature);
		}
		if (IsOnline)
		{
			num += 2;
		}
		if (IsCanLobbyOnline)
		{
			num += 2;
		}
		if (LastOfflineTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastOfflineTime);
		}
		if (TeamMemberCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamMemberCount);
		}
		if (LevelGap != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelGap);
		}
		if (Birthday != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Birthday);
		}
		num += roleShowList_.CalculateSize(_repeated_roleShowList_codec);
		num += cardShowList_.CalculateSize(_repeated_cardShowList_codec);
		if (CurCard != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CurCard);
		}
		if (DisplayBirthday)
		{
			num += 3;
		}
		if (LastEnterMultiWillTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(LastEnterMultiWillTime);
		}
		if (PsnUserId.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PsnUserId);
		}
		if (PsnOnlineId.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PsnOnlineId);
		}
		if (PsnAccountId.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PsnAccountId);
		}
		if (MatchPsnUser)
		{
			num += 3;
		}
		if (PsnSocialState != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PsnSocialState);
		}
		if (PlayerTitleId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PlayerTitleId);
		}
		if (PlayerTitleExtraParam != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PlayerTitleExtraParam);
		}
		if (Sex != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Sex);
		}
		if (Deactivation)
		{
			num += 3;
		}
		if (XboxUserId.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(XboxUserId);
		}
		if (XboxOnlineId.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(XboxOnlineId);
		}
		if (XboxAccountId.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(XboxAccountId);
		}
		if (MatchXboxUser)
		{
			num += 3;
		}
		if (XboxSocialState != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(XboxSocialState);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlayerDetails other)
	{
		if (other != null)
		{
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			if (other.Name.Length != 0)
			{
				Name = other.Name;
			}
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			if (other.OriginWorldLevel != 0)
			{
				OriginWorldLevel = other.OriginWorldLevel;
			}
			if (other.CurWorldLevel != 0)
			{
				CurWorldLevel = other.CurWorldLevel;
			}
			if (other.HeadId != 0)
			{
				HeadId = other.HeadId;
			}
			if (other.HeadFrameId != 0)
			{
				HeadFrameId = other.HeadFrameId;
			}
			if (other.Signature.Length != 0)
			{
				Signature = other.Signature;
			}
			if (other.IsOnline)
			{
				IsOnline = other.IsOnline;
			}
			if (other.IsCanLobbyOnline)
			{
				IsCanLobbyOnline = other.IsCanLobbyOnline;
			}
			if (other.LastOfflineTime != 0L)
			{
				LastOfflineTime = other.LastOfflineTime;
			}
			if (other.TeamMemberCount != 0)
			{
				TeamMemberCount = other.TeamMemberCount;
			}
			if (other.LevelGap != 0)
			{
				LevelGap = other.LevelGap;
			}
			if (other.Birthday != 0)
			{
				Birthday = other.Birthday;
			}
			roleShowList_.Add((IEnumerable<RoleShowEntry>)other.roleShowList_);
			cardShowList_.Add((IEnumerable<int>)other.cardShowList_);
			if (other.CurCard != 0)
			{
				CurCard = other.CurCard;
			}
			if (other.DisplayBirthday)
			{
				DisplayBirthday = other.DisplayBirthday;
			}
			if (other.LastEnterMultiWillTime != 0L)
			{
				LastEnterMultiWillTime = other.LastEnterMultiWillTime;
			}
			if (other.PsnUserId.Length != 0)
			{
				PsnUserId = other.PsnUserId;
			}
			if (other.PsnOnlineId.Length != 0)
			{
				PsnOnlineId = other.PsnOnlineId;
			}
			if (other.PsnAccountId.Length != 0)
			{
				PsnAccountId = other.PsnAccountId;
			}
			if (other.MatchPsnUser)
			{
				MatchPsnUser = other.MatchPsnUser;
			}
			if (other.PsnSocialState != 0)
			{
				PsnSocialState = other.PsnSocialState;
			}
			if (other.PlayerTitleId != 0)
			{
				PlayerTitleId = other.PlayerTitleId;
			}
			if (other.PlayerTitleExtraParam != 0)
			{
				PlayerTitleExtraParam = other.PlayerTitleExtraParam;
			}
			if (other.Sex != 0)
			{
				Sex = other.Sex;
			}
			if (other.Deactivation)
			{
				Deactivation = other.Deactivation;
			}
			if (other.XboxUserId.Length != 0)
			{
				XboxUserId = other.XboxUserId;
			}
			if (other.XboxOnlineId.Length != 0)
			{
				XboxOnlineId = other.XboxOnlineId;
			}
			if (other.XboxAccountId.Length != 0)
			{
				XboxAccountId = other.XboxAccountId;
			}
			if (other.MatchXboxUser)
			{
				MatchXboxUser = other.MatchXboxUser;
			}
			if (other.XboxSocialState != 0)
			{
				XboxSocialState = other.XboxSocialState;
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
				Name = input.ReadString();
				break;
			case 24u:
				Level = input.ReadInt32();
				break;
			case 32u:
				OriginWorldLevel = input.ReadInt32();
				break;
			case 40u:
				CurWorldLevel = input.ReadInt32();
				break;
			case 48u:
				HeadId = input.ReadInt32();
				break;
			case 56u:
				HeadFrameId = input.ReadInt32();
				break;
			case 66u:
				Signature = input.ReadString();
				break;
			case 72u:
				IsOnline = input.ReadBool();
				break;
			case 80u:
				IsCanLobbyOnline = input.ReadBool();
				break;
			case 88u:
				LastOfflineTime = input.ReadInt64();
				break;
			case 96u:
				TeamMemberCount = input.ReadInt32();
				break;
			case 104u:
				LevelGap = input.ReadInt32();
				break;
			case 112u:
				Birthday = input.ReadInt32();
				break;
			case 122u:
				roleShowList_.AddEntriesFrom(ref input, _repeated_roleShowList_codec);
				break;
			case 128u:
			case 130u:
				cardShowList_.AddEntriesFrom(ref input, _repeated_cardShowList_codec);
				break;
			case 136u:
				CurCard = input.ReadInt32();
				break;
			case 144u:
				DisplayBirthday = input.ReadBool();
				break;
			case 152u:
				LastEnterMultiWillTime = input.ReadInt64();
				break;
			case 162u:
				PsnUserId = input.ReadString();
				break;
			case 170u:
				PsnOnlineId = input.ReadString();
				break;
			case 178u:
				PsnAccountId = input.ReadString();
				break;
			case 184u:
				MatchPsnUser = input.ReadBool();
				break;
			case 192u:
				PsnSocialState = input.ReadInt32();
				break;
			case 200u:
				PlayerTitleId = input.ReadInt32();
				break;
			case 208u:
				PlayerTitleExtraParam = input.ReadInt32();
				break;
			case 216u:
				Sex = input.ReadInt32();
				break;
			case 224u:
				Deactivation = input.ReadBool();
				break;
			case 234u:
				XboxUserId = input.ReadString();
				break;
			case 242u:
				XboxOnlineId = input.ReadString();
				break;
			case 250u:
				XboxAccountId = input.ReadString();
				break;
			case 256u:
				MatchXboxUser = input.ReadBool();
				break;
			case 264u:
				XboxSocialState = input.ReadInt32();
				break;
			}
		}
	}
}
