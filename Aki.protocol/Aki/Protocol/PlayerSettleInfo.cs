using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PlayerSettleInfo : IMessage<PlayerSettleInfo>, IMessage, IEquatable<PlayerSettleInfo>, IDeepCloneable<PlayerSettleInfo>, IBufferMessage
{
	private static readonly MessageParser<PlayerSettleInfo> _parser = new MessageParser<PlayerSettleInfo>((Func<PlayerSettleInfo>)(() => new PlayerSettleInfo()));

	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 1;

	private int playerId_;

	public const int NameFieldNumber = 2;

	private string name_ = "";

	public const int HeadIdFieldNumber = 3;

	private int headId_;

	public const int RankingFieldNumber = 4;

	private int ranking_;

	public const int ConsumeTimeFieldNumber = 5;

	private int consumeTime_;

	public const int FinishFieldNumber = 6;

	private bool finish_;

	public const int GoldPointsFieldNumber = 7;

	private int goldPoints_;

	public const int RankPointsFieldNumber = 8;

	private int rankPoints_;

	public const int DistancePointsFieldNumber = 9;

	private int distancePoints_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PlayerSettleInfo> Parser => _parser;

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
	public bool Finish
	{
		get
		{
			return finish_;
		}
		set
		{
			finish_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GoldPoints
	{
		get
		{
			return goldPoints_;
		}
		set
		{
			goldPoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RankPoints
	{
		get
		{
			return rankPoints_;
		}
		set
		{
			rankPoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DistancePoints
	{
		get
		{
			return distancePoints_;
		}
		set
		{
			distancePoints_ = value;
		}
	}

	public static PlayerSettleInfo Create()
	{
		return new PlayerSettleInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerSettleInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerSettleInfo(PlayerSettleInfo other)
		: this()
	{
		playerId_ = other.playerId_;
		name_ = other.name_;
		headId_ = other.headId_;
		ranking_ = other.ranking_;
		consumeTime_ = other.consumeTime_;
		finish_ = other.finish_;
		goldPoints_ = other.goldPoints_;
		rankPoints_ = other.rankPoints_;
		distancePoints_ = other.distancePoints_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerSettleInfo Clone()
	{
		return new PlayerSettleInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerSettleInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerSettleInfo other)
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
		if (HeadId != other.HeadId)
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
		if (Finish != other.Finish)
		{
			return false;
		}
		if (GoldPoints != other.GoldPoints)
		{
			return false;
		}
		if (RankPoints != other.RankPoints)
		{
			return false;
		}
		if (DistancePoints != other.DistancePoints)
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
		if (HeadId != 0)
		{
			num ^= HeadId.GetHashCode();
		}
		if (Ranking != 0)
		{
			num ^= Ranking.GetHashCode();
		}
		if (ConsumeTime != 0)
		{
			num ^= ConsumeTime.GetHashCode();
		}
		if (Finish)
		{
			num ^= Finish.GetHashCode();
		}
		if (GoldPoints != 0)
		{
			num ^= GoldPoints.GetHashCode();
		}
		if (RankPoints != 0)
		{
			num ^= RankPoints.GetHashCode();
		}
		if (DistancePoints != 0)
		{
			num ^= DistancePoints.GetHashCode();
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
		if (HeadId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(HeadId);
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
		if (Finish)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(Finish);
		}
		if (GoldPoints != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(GoldPoints);
		}
		if (RankPoints != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(RankPoints);
		}
		if (DistancePoints != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(DistancePoints);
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
		if (HeadId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeadId);
		}
		if (Ranking != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Ranking);
		}
		if (ConsumeTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConsumeTime);
		}
		if (Finish)
		{
			num += 2;
		}
		if (GoldPoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GoldPoints);
		}
		if (RankPoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankPoints);
		}
		if (DistancePoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DistancePoints);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlayerSettleInfo other)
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
			if (other.HeadId != 0)
			{
				HeadId = other.HeadId;
			}
			if (other.Ranking != 0)
			{
				Ranking = other.Ranking;
			}
			if (other.ConsumeTime != 0)
			{
				ConsumeTime = other.ConsumeTime;
			}
			if (other.Finish)
			{
				Finish = other.Finish;
			}
			if (other.GoldPoints != 0)
			{
				GoldPoints = other.GoldPoints;
			}
			if (other.RankPoints != 0)
			{
				RankPoints = other.RankPoints;
			}
			if (other.DistancePoints != 0)
			{
				DistancePoints = other.DistancePoints;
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
				HeadId = input.ReadInt32();
				break;
			case 32u:
				Ranking = input.ReadInt32();
				break;
			case 40u:
				ConsumeTime = input.ReadInt32();
				break;
			case 48u:
				Finish = input.ReadBool();
				break;
			case 56u:
				GoldPoints = input.ReadInt32();
				break;
			case 64u:
				RankPoints = input.ReadInt32();
				break;
			case 72u:
				DistancePoints = input.ReadInt32();
				break;
			}
		}
	}
}
