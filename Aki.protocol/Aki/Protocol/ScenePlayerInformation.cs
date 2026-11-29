using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ScenePlayerInformation : IMessage<ScenePlayerInformation>, IMessage, IEquatable<ScenePlayerInformation>, IDeepCloneable<ScenePlayerInformation>, IBufferMessage
{
	private static readonly MessageParser<ScenePlayerInformation> _parser = new MessageParser<ScenePlayerInformation>((Func<ScenePlayerInformation>)(() => new ScenePlayerInformation()));

	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 1;

	private int playerId_;

	public const int PlayerNameFieldNumber = 2;

	private string playerName_ = "";

	public const int PlayerIconFieldNumber = 3;

	private int playerIcon_;

	public const int LevelFieldNumber = 4;

	private int level_;

	public const int GuildNameFieldNumber = 5;

	private string guildName_ = "";

	public const int GuildIntroFieldNumber = 6;

	private string guildIntro_ = "";

	public const int LocationFieldNumber = 7;

	private Vector location_;

	public const int IsOfflineFieldNumber = 8;

	private bool isOffline_;

	public const int PlayerPrefixFieldNumber = 9;

	private int playerPrefix_;

	public const int PlayerGEIncHandleFieldNumber = 10;

	private int playerGEIncHandle_;

	public const int PlayerSceneGroupDataFieldNumber = 11;

	private static readonly FieldCodec<PlayerSceneGroupData> _repeated_playerSceneGroupData_codec = FieldCodec.ForMessage<PlayerSceneGroupData>(90u, Aki.Protocol.PlayerSceneGroupData.Parser);

	private readonly RepeatedField<PlayerSceneGroupData> playerSceneGroupData_ = new RepeatedField<PlayerSceneGroupData>();

	public const int RotationFieldNumber = 13;

	private Rotator rotation_;

	public const int GroupFieldNumber = 14;

	private int group_;

	public const int CurRoleFieldNumber = 15;

	private int curRole_;

	public const int VehicleInfoPbFieldNumber = 16;

	private VehicleInfoPb vehicleInfoPb_;

	public const int GravityDirectionFieldNumber = 17;

	private Vector gravityDirection_;

	public const int AreaIdFieldNumber = 18;

	private int areaId_;

	public const int LoadingProgressFieldNumber = 19;

	private int loadingProgress_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ScenePlayerInformation> Parser => _parser;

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
	public int PlayerIcon
	{
		get
		{
			return playerIcon_;
		}
		set
		{
			playerIcon_ = value;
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
	public string GuildName
	{
		get
		{
			return guildName_;
		}
		set
		{
			guildName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string GuildIntro
	{
		get
		{
			return guildIntro_;
		}
		set
		{
			guildIntro_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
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
	public bool IsOffline
	{
		get
		{
			return isOffline_;
		}
		set
		{
			isOffline_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerPrefix
	{
		get
		{
			return playerPrefix_;
		}
		set
		{
			playerPrefix_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerGEIncHandle
	{
		get
		{
			return playerGEIncHandle_;
		}
		set
		{
			playerGEIncHandle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PlayerSceneGroupData> PlayerSceneGroupData => playerSceneGroupData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rotator Rotation
	{
		get
		{
			return rotation_;
		}
		set
		{
			rotation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Group
	{
		get
		{
			return group_;
		}
		set
		{
			group_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurRole
	{
		get
		{
			return curRole_;
		}
		set
		{
			curRole_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VehicleInfoPb VehicleInfoPb
	{
		get
		{
			return vehicleInfoPb_;
		}
		set
		{
			vehicleInfoPb_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector GravityDirection
	{
		get
		{
			return gravityDirection_;
		}
		set
		{
			gravityDirection_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AreaId
	{
		get
		{
			return areaId_;
		}
		set
		{
			areaId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LoadingProgress
	{
		get
		{
			return loadingProgress_;
		}
		set
		{
			loadingProgress_ = value;
		}
	}

	public static ScenePlayerInformation Create()
	{
		return new ScenePlayerInformation();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ScenePlayerInformation()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ScenePlayerInformation(ScenePlayerInformation other)
		: this()
	{
		playerId_ = other.playerId_;
		playerName_ = other.playerName_;
		playerIcon_ = other.playerIcon_;
		level_ = other.level_;
		guildName_ = other.guildName_;
		guildIntro_ = other.guildIntro_;
		location_ = ((other.location_ != null) ? other.location_.Clone() : null);
		isOffline_ = other.isOffline_;
		playerPrefix_ = other.playerPrefix_;
		playerGEIncHandle_ = other.playerGEIncHandle_;
		playerSceneGroupData_ = other.playerSceneGroupData_.Clone();
		rotation_ = ((other.rotation_ != null) ? other.rotation_.Clone() : null);
		group_ = other.group_;
		curRole_ = other.curRole_;
		vehicleInfoPb_ = ((other.vehicleInfoPb_ != null) ? other.vehicleInfoPb_.Clone() : null);
		gravityDirection_ = ((other.gravityDirection_ != null) ? other.gravityDirection_.Clone() : null);
		areaId_ = other.areaId_;
		loadingProgress_ = other.loadingProgress_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ScenePlayerInformation Clone()
	{
		return new ScenePlayerInformation(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ScenePlayerInformation);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ScenePlayerInformation other)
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
		if (PlayerIcon != other.PlayerIcon)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (GuildName != other.GuildName)
		{
			return false;
		}
		if (GuildIntro != other.GuildIntro)
		{
			return false;
		}
		if (!object.Equals(Location, other.Location))
		{
			return false;
		}
		if (IsOffline != other.IsOffline)
		{
			return false;
		}
		if (PlayerPrefix != other.PlayerPrefix)
		{
			return false;
		}
		if (PlayerGEIncHandle != other.PlayerGEIncHandle)
		{
			return false;
		}
		if (!playerSceneGroupData_.Equals(other.playerSceneGroupData_))
		{
			return false;
		}
		if (!object.Equals(Rotation, other.Rotation))
		{
			return false;
		}
		if (Group != other.Group)
		{
			return false;
		}
		if (CurRole != other.CurRole)
		{
			return false;
		}
		if (!object.Equals(VehicleInfoPb, other.VehicleInfoPb))
		{
			return false;
		}
		if (!object.Equals(GravityDirection, other.GravityDirection))
		{
			return false;
		}
		if (AreaId != other.AreaId)
		{
			return false;
		}
		if (LoadingProgress != other.LoadingProgress)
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
		if (PlayerIcon != 0)
		{
			num ^= PlayerIcon.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (GuildName.Length != 0)
		{
			num ^= GuildName.GetHashCode();
		}
		if (GuildIntro.Length != 0)
		{
			num ^= GuildIntro.GetHashCode();
		}
		if (location_ != null)
		{
			num ^= Location.GetHashCode();
		}
		if (IsOffline)
		{
			num ^= IsOffline.GetHashCode();
		}
		if (PlayerPrefix != 0)
		{
			num ^= PlayerPrefix.GetHashCode();
		}
		if (PlayerGEIncHandle != 0)
		{
			num ^= PlayerGEIncHandle.GetHashCode();
		}
		num ^= ((object)playerSceneGroupData_).GetHashCode();
		if (rotation_ != null)
		{
			num ^= Rotation.GetHashCode();
		}
		if (Group != 0)
		{
			num ^= Group.GetHashCode();
		}
		if (CurRole != 0)
		{
			num ^= CurRole.GetHashCode();
		}
		if (vehicleInfoPb_ != null)
		{
			num ^= VehicleInfoPb.GetHashCode();
		}
		if (gravityDirection_ != null)
		{
			num ^= GravityDirection.GetHashCode();
		}
		if (AreaId != 0)
		{
			num ^= AreaId.GetHashCode();
		}
		if (LoadingProgress != 0)
		{
			num ^= LoadingProgress.GetHashCode();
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
		if (PlayerIcon != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(PlayerIcon);
		}
		if (Level != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Level);
		}
		if (GuildName.Length != 0)
		{
			output.WriteRawTag((byte)42);
			output.WriteString(GuildName);
		}
		if (GuildIntro.Length != 0)
		{
			output.WriteRawTag((byte)50);
			output.WriteString(GuildIntro);
		}
		if (location_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)Location);
		}
		if (IsOffline)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(IsOffline);
		}
		if (PlayerPrefix != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(PlayerPrefix);
		}
		if (PlayerGEIncHandle != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(PlayerGEIncHandle);
		}
		playerSceneGroupData_.WriteTo(ref output, _repeated_playerSceneGroupData_codec);
		if (rotation_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)Rotation);
		}
		if (Group != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(Group);
		}
		if (CurRole != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(CurRole);
		}
		if (vehicleInfoPb_ != null)
		{
			output.WriteRawTag((byte)130, (byte)1);
			output.WriteMessage((IMessage)(object)VehicleInfoPb);
		}
		if (gravityDirection_ != null)
		{
			output.WriteRawTag((byte)138, (byte)1);
			output.WriteMessage((IMessage)(object)GravityDirection);
		}
		if (AreaId != 0)
		{
			output.WriteRawTag((byte)144, (byte)1);
			output.WriteInt32(AreaId);
		}
		if (LoadingProgress != 0)
		{
			output.WriteRawTag((byte)152, (byte)1);
			output.WriteInt32(LoadingProgress);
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
		if (PlayerIcon != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerIcon);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (GuildName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GuildName);
		}
		if (GuildIntro.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GuildIntro);
		}
		if (location_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Location);
		}
		if (IsOffline)
		{
			num += 2;
		}
		if (PlayerPrefix != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerPrefix);
		}
		if (PlayerGEIncHandle != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerGEIncHandle);
		}
		num += playerSceneGroupData_.CalculateSize(_repeated_playerSceneGroupData_codec);
		if (rotation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rotation);
		}
		if (Group != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Group);
		}
		if (CurRole != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurRole);
		}
		if (vehicleInfoPb_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)VehicleInfoPb);
		}
		if (gravityDirection_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GravityDirection);
		}
		if (AreaId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AreaId);
		}
		if (LoadingProgress != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LoadingProgress);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ScenePlayerInformation other)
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
		if (other.PlayerIcon != 0)
		{
			PlayerIcon = other.PlayerIcon;
		}
		if (other.Level != 0)
		{
			Level = other.Level;
		}
		if (other.GuildName.Length != 0)
		{
			GuildName = other.GuildName;
		}
		if (other.GuildIntro.Length != 0)
		{
			GuildIntro = other.GuildIntro;
		}
		if (other.location_ != null)
		{
			if (location_ == null)
			{
				Location = new Vector();
			}
			Location.MergeFrom(other.Location);
		}
		if (other.IsOffline)
		{
			IsOffline = other.IsOffline;
		}
		if (other.PlayerPrefix != 0)
		{
			PlayerPrefix = other.PlayerPrefix;
		}
		if (other.PlayerGEIncHandle != 0)
		{
			PlayerGEIncHandle = other.PlayerGEIncHandle;
		}
		playerSceneGroupData_.Add((IEnumerable<PlayerSceneGroupData>)other.playerSceneGroupData_);
		if (other.rotation_ != null)
		{
			if (rotation_ == null)
			{
				Rotation = new Rotator();
			}
			Rotation.MergeFrom(other.Rotation);
		}
		if (other.Group != 0)
		{
			Group = other.Group;
		}
		if (other.CurRole != 0)
		{
			CurRole = other.CurRole;
		}
		if (other.vehicleInfoPb_ != null)
		{
			if (vehicleInfoPb_ == null)
			{
				VehicleInfoPb = new VehicleInfoPb();
			}
			VehicleInfoPb.MergeFrom(other.VehicleInfoPb);
		}
		if (other.gravityDirection_ != null)
		{
			if (gravityDirection_ == null)
			{
				GravityDirection = new Vector();
			}
			GravityDirection.MergeFrom(other.GravityDirection);
		}
		if (other.AreaId != 0)
		{
			AreaId = other.AreaId;
		}
		if (other.LoadingProgress != 0)
		{
			LoadingProgress = other.LoadingProgress;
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
				PlayerIcon = input.ReadInt32();
				break;
			case 32u:
				Level = input.ReadInt32();
				break;
			case 42u:
				GuildName = input.ReadString();
				break;
			case 50u:
				GuildIntro = input.ReadString();
				break;
			case 58u:
				if (location_ == null)
				{
					Location = new Vector();
				}
				input.ReadMessage((IMessage)(object)Location);
				break;
			case 64u:
				IsOffline = input.ReadBool();
				break;
			case 72u:
				PlayerPrefix = input.ReadInt32();
				break;
			case 80u:
				PlayerGEIncHandle = input.ReadInt32();
				break;
			case 90u:
				playerSceneGroupData_.AddEntriesFrom(ref input, _repeated_playerSceneGroupData_codec);
				break;
			case 106u:
				if (rotation_ == null)
				{
					Rotation = new Rotator();
				}
				input.ReadMessage((IMessage)(object)Rotation);
				break;
			case 112u:
				Group = input.ReadInt32();
				break;
			case 120u:
				CurRole = input.ReadInt32();
				break;
			case 130u:
				if (vehicleInfoPb_ == null)
				{
					VehicleInfoPb = new VehicleInfoPb();
				}
				input.ReadMessage((IMessage)(object)VehicleInfoPb);
				break;
			case 138u:
				if (gravityDirection_ == null)
				{
					GravityDirection = new Vector();
				}
				input.ReadMessage((IMessage)(object)GravityDirection);
				break;
			case 144u:
				AreaId = input.ReadInt32();
				break;
			case 152u:
				LoadingProgress = input.ReadInt32();
				break;
			}
		}
	}
}
