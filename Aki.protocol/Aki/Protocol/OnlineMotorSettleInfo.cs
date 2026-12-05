using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class OnlineMotorSettleInfo : IMessage<OnlineMotorSettleInfo>, IMessage, IEquatable<OnlineMotorSettleInfo>, IDeepCloneable<OnlineMotorSettleInfo>, IBufferMessage
{
	private static readonly MessageParser<OnlineMotorSettleInfo> _parser = new MessageParser<OnlineMotorSettleInfo>((Func<OnlineMotorSettleInfo>)(() => new OnlineMotorSettleInfo()));

	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 1;

	private int playerId_;

	public const int NameFieldNumber = 2;

	private string name_ = "";

	public const int RoleFieldNumber = 3;

	private int role_;

	public const int RankingFieldNumber = 4;

	private int ranking_;

	public const int ConsumeTimeFieldNumber = 5;

	private int consumeTime_;

	public const int IsFinishedFieldNumber = 6;

	private bool isFinished_;

	public const int ChampionExtraFieldNumber = 7;

	private ChampionExtra championExtra_;

	public const int SkinIdFieldNumber = 8;

	private int skinId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OnlineMotorSettleInfo> Parser => _parser;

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
	public int Role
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
	public int Ranking
	{
		get
		{
			return ranking_;
		}
		set
		{
			ranking_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConsumeTime
	{
		get
		{
			return consumeTime_;
		}
		set
		{
			consumeTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsFinished
	{
		get
		{
			return isFinished_;
		}
		set
		{
			isFinished_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChampionExtra ChampionExtra
	{
		get
		{
			return championExtra_;
		}
		set
		{
			championExtra_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkinId
	{
		get
		{
			return skinId_;
		}
		set
		{
			skinId_ = value;
		}
	}

	public static OnlineMotorSettleInfo Create()
	{
		return new OnlineMotorSettleInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnlineMotorSettleInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnlineMotorSettleInfo(OnlineMotorSettleInfo other)
		: this()
	{
		playerId_ = other.playerId_;
		name_ = other.name_;
		role_ = other.role_;
		ranking_ = other.ranking_;
		consumeTime_ = other.consumeTime_;
		isFinished_ = other.isFinished_;
		championExtra_ = ((other.championExtra_ != null) ? other.championExtra_.Clone() : null);
		skinId_ = other.skinId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnlineMotorSettleInfo Clone()
	{
		return new OnlineMotorSettleInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OnlineMotorSettleInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OnlineMotorSettleInfo other)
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
		if (Role != other.Role)
		{
			return false;
		}
		if (Ranking != other.Ranking)
		{
			return false;
		}
		if (ConsumeTime != other.ConsumeTime)
		{
			return false;
		}
		if (IsFinished != other.IsFinished)
		{
			return false;
		}
		if (!object.Equals(ChampionExtra, other.ChampionExtra))
		{
			return false;
		}
		if (SkinId != other.SkinId)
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
		if (Role != 0)
		{
			num ^= Role.GetHashCode();
		}
		if (Ranking != 0)
		{
			num ^= Ranking.GetHashCode();
		}
		if (ConsumeTime != 0)
		{
			num ^= ConsumeTime.GetHashCode();
		}
		if (IsFinished)
		{
			num ^= IsFinished.GetHashCode();
		}
		if (championExtra_ != null)
		{
			num ^= ChampionExtra.GetHashCode();
		}
		if (SkinId != 0)
		{
			num ^= SkinId.GetHashCode();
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
		if (Role != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Role);
		}
		if (Ranking != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Ranking);
		}
		if (ConsumeTime != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(ConsumeTime);
		}
		if (IsFinished)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(IsFinished);
		}
		if (championExtra_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)ChampionExtra);
		}
		if (SkinId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(SkinId);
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
		if (Role != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Role);
		}
		if (Ranking != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Ranking);
		}
		if (ConsumeTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConsumeTime);
		}
		if (IsFinished)
		{
			num += 2;
		}
		if (championExtra_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ChampionExtra);
		}
		if (SkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkinId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OnlineMotorSettleInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.PlayerId != 0)
		{
			PlayerId = other.PlayerId;
		}
		if (other.Name.Length != 0)
		{
			Name = other.Name;
		}
		if (other.Role != 0)
		{
			Role = other.Role;
		}
		if (other.Ranking != 0)
		{
			Ranking = other.Ranking;
		}
		if (other.ConsumeTime != 0)
		{
			ConsumeTime = other.ConsumeTime;
		}
		if (other.IsFinished)
		{
			IsFinished = other.IsFinished;
		}
		if (other.championExtra_ != null)
		{
			if (championExtra_ == null)
			{
				ChampionExtra = new ChampionExtra();
			}
			ChampionExtra.MergeFrom(other.ChampionExtra);
		}
		if (other.SkinId != 0)
		{
			SkinId = other.SkinId;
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
				Name = input.ReadString();
				break;
			case 24u:
				Role = input.ReadInt32();
				break;
			case 32u:
				Ranking = input.ReadInt32();
				break;
			case 40u:
				ConsumeTime = input.ReadInt32();
				break;
			case 48u:
				IsFinished = input.ReadBool();
				break;
			case 58u:
				if (championExtra_ == null)
				{
					ChampionExtra = new ChampionExtra();
				}
				input.ReadMessage((IMessage)(object)ChampionExtra);
				break;
			case 64u:
				SkinId = input.ReadInt32();
				break;
			}
		}
	}
}
