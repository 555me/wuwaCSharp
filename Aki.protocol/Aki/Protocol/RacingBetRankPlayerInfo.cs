using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RacingBetRankPlayerInfo : IMessage<RacingBetRankPlayerInfo>, IMessage, IEquatable<RacingBetRankPlayerInfo>, IDeepCloneable<RacingBetRankPlayerInfo>, IBufferMessage
{
	private static readonly MessageParser<RacingBetRankPlayerInfo> _parser = new MessageParser<RacingBetRankPlayerInfo>((Func<RacingBetRankPlayerInfo>)(() => new RacingBetRankPlayerInfo()));

	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 1;

	private int playerId_;

	public const int HeadIconFieldNumber = 2;

	private int headIcon_;

	public const int NameFieldNumber = 3;

	private string name_ = "";

	public const int CashFieldNumber = 4;

	private int cash_;

	public const int HitNumFieldNumber = 6;

	private int hitNum_;

	public const int RankFieldNumber = 7;

	private int rank_;

	public const int RankNamelessFieldNumber = 8;

	private bool rankNameless_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RacingBetRankPlayerInfo> Parser => _parser;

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
	public int HeadIcon
	{
		get
		{
			return headIcon_;
		}
		set
		{
			headIcon_ = value;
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
	public int Cash
	{
		get
		{
			return cash_;
		}
		set
		{
			cash_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HitNum
	{
		get
		{
			return hitNum_;
		}
		set
		{
			hitNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Rank
	{
		get
		{
			return rank_;
		}
		set
		{
			rank_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool RankNameless
	{
		get
		{
			return rankNameless_;
		}
		set
		{
			rankNameless_ = value;
		}
	}

	public static RacingBetRankPlayerInfo Create()
	{
		return new RacingBetRankPlayerInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetRankPlayerInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetRankPlayerInfo(RacingBetRankPlayerInfo other)
		: this()
	{
		playerId_ = other.playerId_;
		headIcon_ = other.headIcon_;
		name_ = other.name_;
		cash_ = other.cash_;
		hitNum_ = other.hitNum_;
		rank_ = other.rank_;
		rankNameless_ = other.rankNameless_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetRankPlayerInfo Clone()
	{
		return new RacingBetRankPlayerInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetRankPlayerInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetRankPlayerInfo other)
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
		if (HeadIcon != other.HeadIcon)
		{
			return false;
		}
		if (Name != other.Name)
		{
			return false;
		}
		if (Cash != other.Cash)
		{
			return false;
		}
		if (HitNum != other.HitNum)
		{
			return false;
		}
		if (Rank != other.Rank)
		{
			return false;
		}
		if (RankNameless != other.RankNameless)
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
		if (HeadIcon != 0)
		{
			num ^= HeadIcon.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (Cash != 0)
		{
			num ^= Cash.GetHashCode();
		}
		if (HitNum != 0)
		{
			num ^= HitNum.GetHashCode();
		}
		if (Rank != 0)
		{
			num ^= Rank.GetHashCode();
		}
		if (RankNameless)
		{
			num ^= RankNameless.GetHashCode();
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
		if (HeadIcon != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(HeadIcon);
		}
		if (Name.Length != 0)
		{
			output.WriteRawTag((byte)26);
			output.WriteString(Name);
		}
		if (Cash != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Cash);
		}
		if (HitNum != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(HitNum);
		}
		if (Rank != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(Rank);
		}
		if (RankNameless)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(RankNameless);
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
		if (HeadIcon != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeadIcon);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (Cash != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Cash);
		}
		if (HitNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HitNum);
		}
		if (Rank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rank);
		}
		if (RankNameless)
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
	public void MergeFrom(RacingBetRankPlayerInfo other)
	{
		if (other != null)
		{
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			if (other.HeadIcon != 0)
			{
				HeadIcon = other.HeadIcon;
			}
			if (other.Name.Length != 0)
			{
				Name = other.Name;
			}
			if (other.Cash != 0)
			{
				Cash = other.Cash;
			}
			if (other.HitNum != 0)
			{
				HitNum = other.HitNum;
			}
			if (other.Rank != 0)
			{
				Rank = other.Rank;
			}
			if (other.RankNameless)
			{
				RankNameless = other.RankNameless;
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
			case 16u:
				HeadIcon = input.ReadInt32();
				break;
			case 26u:
				Name = input.ReadString();
				break;
			case 32u:
				Cash = input.ReadInt32();
				break;
			case 48u:
				HitNum = input.ReadInt32();
				break;
			case 56u:
				Rank = input.ReadInt32();
				break;
			case 64u:
				RankNameless = input.ReadBool();
				break;
			}
		}
	}
}
