using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerRankEntry : IMessage<RoleTowerRankEntry>, IMessage, IEquatable<RoleTowerRankEntry>, IDeepCloneable<RoleTowerRankEntry>, IBufferMessage
{
	private static readonly MessageParser<RoleTowerRankEntry> _parser = new MessageParser<RoleTowerRankEntry>((Func<RoleTowerRankEntry>)(() => new RoleTowerRankEntry()));

	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 1;

	private int playerId_;

	public const int NameFieldNumber = 2;

	private string name_ = "";

	public const int RankFieldNumber = 3;

	private int rank_;

	public const int RankPercentFieldNumber = 4;

	private int rankPercent_;

	public const int RecordFieldNumber = 5;

	private RoleTowerBestRecord record_;

	public const int RemarkFieldNumber = 6;

	private string remark_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleTowerRankEntry> Parser => _parser;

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
	public int RankPercent
	{
		get
		{
			return rankPercent_;
		}
		set
		{
			rankPercent_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerBestRecord Record
	{
		get
		{
			return record_;
		}
		set
		{
			record_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Remark
	{
		get
		{
			return remark_;
		}
		set
		{
			remark_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static RoleTowerRankEntry Create()
	{
		return new RoleTowerRankEntry();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRankEntry()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRankEntry(RoleTowerRankEntry other)
		: this()
	{
		playerId_ = other.playerId_;
		name_ = other.name_;
		rank_ = other.rank_;
		rankPercent_ = other.rankPercent_;
		record_ = ((other.record_ != null) ? other.record_.Clone() : null);
		remark_ = other.remark_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRankEntry Clone()
	{
		return new RoleTowerRankEntry(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerRankEntry);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerRankEntry other)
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
		if (Rank != other.Rank)
		{
			return false;
		}
		if (RankPercent != other.RankPercent)
		{
			return false;
		}
		if (!object.Equals(Record, other.Record))
		{
			return false;
		}
		if (Remark != other.Remark)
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
		if (Rank != 0)
		{
			num ^= Rank.GetHashCode();
		}
		if (RankPercent != 0)
		{
			num ^= RankPercent.GetHashCode();
		}
		if (record_ != null)
		{
			num ^= Record.GetHashCode();
		}
		if (Remark.Length != 0)
		{
			num ^= Remark.GetHashCode();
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
		if (Rank != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Rank);
		}
		if (RankPercent != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(RankPercent);
		}
		if (record_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)Record);
		}
		if (Remark.Length != 0)
		{
			output.WriteRawTag((byte)50);
			output.WriteString(Remark);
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
		if (Rank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rank);
		}
		if (RankPercent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankPercent);
		}
		if (record_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Record);
		}
		if (Remark.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Remark);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerRankEntry other)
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
		if (other.Rank != 0)
		{
			Rank = other.Rank;
		}
		if (other.RankPercent != 0)
		{
			RankPercent = other.RankPercent;
		}
		if (other.record_ != null)
		{
			if (record_ == null)
			{
				Record = new RoleTowerBestRecord();
			}
			Record.MergeFrom(other.Record);
		}
		if (other.Remark.Length != 0)
		{
			Remark = other.Remark;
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
				Rank = input.ReadInt32();
				break;
			case 32u:
				RankPercent = input.ReadInt32();
				break;
			case 42u:
				if (record_ == null)
				{
					Record = new RoleTowerBestRecord();
				}
				input.ReadMessage((IMessage)(object)Record);
				break;
			case 50u:
				Remark = input.ReadString();
				break;
			}
		}
	}
}
