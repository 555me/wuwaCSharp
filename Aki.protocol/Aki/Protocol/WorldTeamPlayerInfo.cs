using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class WorldTeamPlayerInfo : IMessage<WorldTeamPlayerInfo>, IMessage, IEquatable<WorldTeamPlayerInfo>, IDeepCloneable<WorldTeamPlayerInfo>, IBufferMessage
{
	private static readonly MessageParser<WorldTeamPlayerInfo> _parser = new MessageParser<WorldTeamPlayerInfo>((Func<WorldTeamPlayerInfo>)(() => new WorldTeamPlayerInfo()));

	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 1;

	private int playerId_;

	public const int PlayerNameFieldNumber = 2;

	private string playerName_ = "";

	public const int HeadIdFieldNumber = 3;

	private int headId_;

	public const int LevelFieldNumber = 4;

	private int level_;

	public const int SignatureFieldNumber = 5;

	private string signature_ = "";

	public const int FightInfoFieldNumber = 6;

	private WorldTeamPlayerFightInfo fightInfo_;

	public const int PingStateFieldNumber = 7;

	private ENetPingState pingState_;

	public const int ItemFieldNumber = 8;

	private PlayerDetails item_;

	public const int PlayerTitleIdFieldNumber = 9;

	private int playerTitleId_;

	public const int PlayerTitleExtraParamFieldNumber = 10;

	private int playerTitleExtraParam_;

	public const int SexFieldNumber = 11;

	private int sex_;

	public const int WorldLevelFieldNumber = 12;

	private int worldLevel_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<WorldTeamPlayerInfo> Parser => _parser;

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
	public WorldTeamPlayerFightInfo FightInfo
	{
		get
		{
			return fightInfo_;
		}
		set
		{
			fightInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ENetPingState PingState
	{
		get
		{
			return pingState_;
		}
		set
		{
			pingState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerDetails Item
	{
		get
		{
			return item_;
		}
		set
		{
			item_ = value;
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
	public int WorldLevel
	{
		get
		{
			return worldLevel_;
		}
		set
		{
			worldLevel_ = value;
		}
	}

	public static WorldTeamPlayerInfo Create()
	{
		return new WorldTeamPlayerInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WorldTeamPlayerInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WorldTeamPlayerInfo(WorldTeamPlayerInfo other)
		: this()
	{
		playerId_ = other.playerId_;
		playerName_ = other.playerName_;
		headId_ = other.headId_;
		level_ = other.level_;
		signature_ = other.signature_;
		fightInfo_ = ((other.fightInfo_ != null) ? other.fightInfo_.Clone() : null);
		pingState_ = other.pingState_;
		item_ = ((other.item_ != null) ? other.item_.Clone() : null);
		playerTitleId_ = other.playerTitleId_;
		playerTitleExtraParam_ = other.playerTitleExtraParam_;
		sex_ = other.sex_;
		worldLevel_ = other.worldLevel_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WorldTeamPlayerInfo Clone()
	{
		return new WorldTeamPlayerInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WorldTeamPlayerInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WorldTeamPlayerInfo other)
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
		if (PlayerName != other.PlayerName)
		{
			return false;
		}
		if (HeadId != other.HeadId)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (Signature != other.Signature)
		{
			return false;
		}
		if (!object.Equals(FightInfo, other.FightInfo))
		{
			return false;
		}
		if (PingState != other.PingState)
		{
			return false;
		}
		if (!object.Equals(Item, other.Item))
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
		if (WorldLevel != other.WorldLevel)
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
		if (PlayerName.Length != 0)
		{
			num ^= PlayerName.GetHashCode();
		}
		if (HeadId != 0)
		{
			num ^= HeadId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Signature.Length != 0)
		{
			num ^= Signature.GetHashCode();
		}
		if (fightInfo_ != null)
		{
			num ^= FightInfo.GetHashCode();
		}
		if (PingState != ENetPingState.Unknown)
		{
			num ^= PingState.GetHashCode();
		}
		if (item_ != null)
		{
			num ^= Item.GetHashCode();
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
		if (WorldLevel != 0)
		{
			num ^= WorldLevel.GetHashCode();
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
		if (PlayerName.Length != 0)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(PlayerName);
		}
		if (HeadId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(HeadId);
		}
		if (Level != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Level);
		}
		if (Signature.Length != 0)
		{
			output.WriteRawTag((byte)42);
			output.WriteString(Signature);
		}
		if (fightInfo_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)FightInfo);
		}
		if (PingState != ENetPingState.Unknown)
		{
			output.WriteRawTag((byte)56);
			output.WriteEnum((int)PingState);
		}
		if (item_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)Item);
		}
		if (PlayerTitleId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(PlayerTitleId);
		}
		if (PlayerTitleExtraParam != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(PlayerTitleExtraParam);
		}
		if (Sex != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(Sex);
		}
		if (WorldLevel != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(WorldLevel);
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
		if (PlayerName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PlayerName);
		}
		if (HeadId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeadId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Signature.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Signature);
		}
		if (fightInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FightInfo);
		}
		if (PingState != ENetPingState.Unknown)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PingState);
		}
		if (item_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Item);
		}
		if (PlayerTitleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerTitleId);
		}
		if (PlayerTitleExtraParam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerTitleExtraParam);
		}
		if (Sex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Sex);
		}
		if (WorldLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WorldLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WorldTeamPlayerInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.PlayerId != 0)
		{
			PlayerId = other.PlayerId;
		}
		if (other.PlayerName.Length != 0)
		{
			PlayerName = other.PlayerName;
		}
		if (other.HeadId != 0)
		{
			HeadId = other.HeadId;
		}
		if (other.Level != 0)
		{
			Level = other.Level;
		}
		if (other.Signature.Length != 0)
		{
			Signature = other.Signature;
		}
		if (other.fightInfo_ != null)
		{
			if (fightInfo_ == null)
			{
				FightInfo = new WorldTeamPlayerFightInfo();
			}
			FightInfo.MergeFrom(other.FightInfo);
		}
		if (other.PingState != ENetPingState.Unknown)
		{
			PingState = other.PingState;
		}
		if (other.item_ != null)
		{
			if (item_ == null)
			{
				Item = new PlayerDetails();
			}
			Item.MergeFrom(other.Item);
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
		if (other.WorldLevel != 0)
		{
			WorldLevel = other.WorldLevel;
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
			case 8u:
				PlayerId = input.ReadInt32();
				break;
			case 18u:
				PlayerName = input.ReadString();
				break;
			case 24u:
				HeadId = input.ReadInt32();
				break;
			case 32u:
				Level = input.ReadInt32();
				break;
			case 42u:
				Signature = input.ReadString();
				break;
			case 50u:
				if (fightInfo_ == null)
				{
					FightInfo = new WorldTeamPlayerFightInfo();
				}
				input.ReadMessage((IMessage)(object)FightInfo);
				break;
			case 56u:
				PingState = (ENetPingState)input.ReadEnum();
				break;
			case 66u:
				if (item_ == null)
				{
					Item = new PlayerDetails();
				}
				input.ReadMessage((IMessage)(object)Item);
				break;
			case 72u:
				PlayerTitleId = input.ReadInt32();
				break;
			case 80u:
				PlayerTitleExtraParam = input.ReadInt32();
				break;
			case 88u:
				Sex = input.ReadInt32();
				break;
			case 96u:
				WorldLevel = input.ReadInt32();
				break;
			}
		}
	}
}
