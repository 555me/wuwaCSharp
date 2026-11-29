using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueResInstGlobalDataNotify)]
public sealed class RogueResInstGlobalDataNotify : IMessage<RogueResInstGlobalDataNotify>, IMessage, IEquatable<RogueResInstGlobalDataNotify>, IDeepCloneable<RogueResInstGlobalDataNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InstIdFieldNumber = 52;

	private int instId_;

	public const int RandomSeedIdFieldNumber = 199;

	private int randomSeedId_;

	public const int RogueResGridDatasFieldNumber = 246;

	private static readonly FieldCodec<RogueResGridData> _repeated_rogueResGridDatas_codec = FieldCodec.ForMessage<RogueResGridData>(1970u, RogueResGridData.Parser);

	private readonly RepeatedField<RogueResGridData> rogueResGridDatas_ = new RepeatedField<RogueResGridData>();

	public const int IndexFieldNumber = 8;

	private int index_;

	public const int InBattleFieldNumber = 13;

	private bool inBattle_;

	public const int FovFieldNumber = 250;

	private int fov_;

	public const int MoodFieldNumber = 113;

	private int mood_;

	public const int MoodRuleIdFieldNumber = 235;

	private int moodRuleId_;

	public const int RoleMaxStarFieldNumber = 169;

	private int roleMaxStar_;

	public const int RoleLevelFieldNumber = 132;

	private int roleLevel_;

	public const int GoldItemFieldNumber = 177;

	private int goldItem_;

	public const int ColumnsFieldNumber = 221;

	private int columns_;

	public const int RowsFieldNumber = 32;

	private int rows_;

	public const int ShowTypeFieldNumber = 150;

	private int showType_;

	public const int MaxMoodFieldNumber = 117;

	private int maxMood_;

	public const int MinMoodFieldNumber = 186;

	private int minMood_;

	public const int TeamLevelFieldNumber = 128;

	private int teamLevel_;

	public const int RogueResFormationsFieldNumber = 77;

	private static readonly FieldCodec<RogueResFormation> _repeated_rogueResFormations_codec = FieldCodec.ForMessage<RogueResFormation>(618u, RogueResFormation.Parser);

	private readonly RepeatedField<RogueResFormation> rogueResFormations_ = new RepeatedField<RogueResFormation>();

	public const int RogueResOpDataNotifyFieldNumber = 115;

	private RogueResOpDataNotify rogueResOpDataNotify_;

	public const int RogueResInstOptionsNotifyFieldNumber = 220;

	private RogueResInstOptionsNotify rogueResInstOptionsNotify_;

	public const int RogueResGainDataTotalNotifyFieldNumber = 202;

	private RogueResGainDataTotalNotify rogueResGainDataTotalNotify_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstId
	{
		get
		{
			return instId_;
		}
		set
		{
			instId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RandomSeedId
	{
		get
		{
			return randomSeedId_;
		}
		set
		{
			randomSeedId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RogueResGridData> RogueResGridDatas => rogueResGridDatas_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool InBattle
	{
		get
		{
			return inBattle_;
		}
		set
		{
			inBattle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Fov
	{
		get
		{
			return fov_;
		}
		set
		{
			fov_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Mood
	{
		get
		{
			return mood_;
		}
		set
		{
			mood_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MoodRuleId
	{
		get
		{
			return moodRuleId_;
		}
		set
		{
			moodRuleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleMaxStar
	{
		get
		{
			return roleMaxStar_;
		}
		set
		{
			roleMaxStar_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleLevel
	{
		get
		{
			return roleLevel_;
		}
		set
		{
			roleLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GoldItem
	{
		get
		{
			return goldItem_;
		}
		set
		{
			goldItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Columns
	{
		get
		{
			return columns_;
		}
		set
		{
			columns_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Rows
	{
		get
		{
			return rows_;
		}
		set
		{
			rows_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ShowType
	{
		get
		{
			return showType_;
		}
		set
		{
			showType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxMood
	{
		get
		{
			return maxMood_;
		}
		set
		{
			maxMood_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MinMood
	{
		get
		{
			return minMood_;
		}
		set
		{
			minMood_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TeamLevel
	{
		get
		{
			return teamLevel_;
		}
		set
		{
			teamLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RogueResFormation> RogueResFormations => rogueResFormations_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResOpDataNotify RogueResOpDataNotify
	{
		get
		{
			return rogueResOpDataNotify_;
		}
		set
		{
			rogueResOpDataNotify_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResInstOptionsNotify RogueResInstOptionsNotify
	{
		get
		{
			return rogueResInstOptionsNotify_;
		}
		set
		{
			rogueResInstOptionsNotify_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResGainDataTotalNotify RogueResGainDataTotalNotify
	{
		get
		{
			return rogueResGainDataTotalNotify_;
		}
		set
		{
			rogueResGainDataTotalNotify_ = value;
		}
	}

	public static RogueResInstGlobalDataNotify Create()
	{
		return new RogueResInstGlobalDataNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResInstGlobalDataNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResInstGlobalDataNotify(RogueResInstGlobalDataNotify other)
		: this()
	{
		instId_ = other.instId_;
		randomSeedId_ = other.randomSeedId_;
		rogueResGridDatas_ = other.rogueResGridDatas_.Clone();
		index_ = other.index_;
		inBattle_ = other.inBattle_;
		fov_ = other.fov_;
		mood_ = other.mood_;
		moodRuleId_ = other.moodRuleId_;
		roleMaxStar_ = other.roleMaxStar_;
		roleLevel_ = other.roleLevel_;
		goldItem_ = other.goldItem_;
		columns_ = other.columns_;
		rows_ = other.rows_;
		showType_ = other.showType_;
		maxMood_ = other.maxMood_;
		minMood_ = other.minMood_;
		teamLevel_ = other.teamLevel_;
		rogueResFormations_ = other.rogueResFormations_.Clone();
		rogueResOpDataNotify_ = ((other.rogueResOpDataNotify_ != null) ? other.rogueResOpDataNotify_.Clone() : null);
		rogueResInstOptionsNotify_ = ((other.rogueResInstOptionsNotify_ != null) ? other.rogueResInstOptionsNotify_.Clone() : null);
		rogueResGainDataTotalNotify_ = ((other.rogueResGainDataTotalNotify_ != null) ? other.rogueResGainDataTotalNotify_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResInstGlobalDataNotify Clone()
	{
		return new RogueResInstGlobalDataNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueResInstGlobalDataNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResInstGlobalDataNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (RandomSeedId != other.RandomSeedId)
		{
			return false;
		}
		if (!rogueResGridDatas_.Equals(other.rogueResGridDatas_))
		{
			return false;
		}
		if (Index != other.Index)
		{
			return false;
		}
		if (InBattle != other.InBattle)
		{
			return false;
		}
		if (Fov != other.Fov)
		{
			return false;
		}
		if (Mood != other.Mood)
		{
			return false;
		}
		if (MoodRuleId != other.MoodRuleId)
		{
			return false;
		}
		if (RoleMaxStar != other.RoleMaxStar)
		{
			return false;
		}
		if (RoleLevel != other.RoleLevel)
		{
			return false;
		}
		if (GoldItem != other.GoldItem)
		{
			return false;
		}
		if (Columns != other.Columns)
		{
			return false;
		}
		if (Rows != other.Rows)
		{
			return false;
		}
		if (ShowType != other.ShowType)
		{
			return false;
		}
		if (MaxMood != other.MaxMood)
		{
			return false;
		}
		if (MinMood != other.MinMood)
		{
			return false;
		}
		if (TeamLevel != other.TeamLevel)
		{
			return false;
		}
		if (!rogueResFormations_.Equals(other.rogueResFormations_))
		{
			return false;
		}
		if (!object.Equals(RogueResOpDataNotify, other.RogueResOpDataNotify))
		{
			return false;
		}
		if (!object.Equals(RogueResInstOptionsNotify, other.RogueResInstOptionsNotify))
		{
			return false;
		}
		if (!object.Equals(RogueResGainDataTotalNotify, other.RogueResGainDataTotalNotify))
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
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		if (RandomSeedId != 0)
		{
			num ^= RandomSeedId.GetHashCode();
		}
		num ^= ((object)rogueResGridDatas_).GetHashCode();
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (InBattle)
		{
			num ^= InBattle.GetHashCode();
		}
		if (Fov != 0)
		{
			num ^= Fov.GetHashCode();
		}
		if (Mood != 0)
		{
			num ^= Mood.GetHashCode();
		}
		if (MoodRuleId != 0)
		{
			num ^= MoodRuleId.GetHashCode();
		}
		if (RoleMaxStar != 0)
		{
			num ^= RoleMaxStar.GetHashCode();
		}
		if (RoleLevel != 0)
		{
			num ^= RoleLevel.GetHashCode();
		}
		if (GoldItem != 0)
		{
			num ^= GoldItem.GetHashCode();
		}
		if (Columns != 0)
		{
			num ^= Columns.GetHashCode();
		}
		if (Rows != 0)
		{
			num ^= Rows.GetHashCode();
		}
		if (ShowType != 0)
		{
			num ^= ShowType.GetHashCode();
		}
		if (MaxMood != 0)
		{
			num ^= MaxMood.GetHashCode();
		}
		if (MinMood != 0)
		{
			num ^= MinMood.GetHashCode();
		}
		if (TeamLevel != 0)
		{
			num ^= TeamLevel.GetHashCode();
		}
		num ^= ((object)rogueResFormations_).GetHashCode();
		if (rogueResOpDataNotify_ != null)
		{
			num ^= RogueResOpDataNotify.GetHashCode();
		}
		if (rogueResInstOptionsNotify_ != null)
		{
			num ^= RogueResInstOptionsNotify.GetHashCode();
		}
		if (rogueResGainDataTotalNotify_ != null)
		{
			num ^= RogueResGainDataTotalNotify.GetHashCode();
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
		if (Index != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(Index);
		}
		if (InBattle)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(InBattle);
		}
		if (Rows != 0)
		{
			output.WriteRawTag((byte)128, (byte)2);
			output.WriteInt32(Rows);
		}
		if (InstId != 0)
		{
			output.WriteRawTag((byte)160, (byte)3);
			output.WriteInt32(InstId);
		}
		rogueResFormations_.WriteTo(ref output, _repeated_rogueResFormations_codec);
		if (Mood != 0)
		{
			output.WriteRawTag((byte)136, (byte)7);
			output.WriteInt32(Mood);
		}
		if (rogueResOpDataNotify_ != null)
		{
			output.WriteRawTag((byte)154, (byte)7);
			output.WriteMessage((IMessage)(object)RogueResOpDataNotify);
		}
		if (MaxMood != 0)
		{
			output.WriteRawTag((byte)168, (byte)7);
			output.WriteInt32(MaxMood);
		}
		if (TeamLevel != 0)
		{
			output.WriteRawTag((byte)128, (byte)8);
			output.WriteInt32(TeamLevel);
		}
		if (RoleLevel != 0)
		{
			output.WriteRawTag((byte)160, (byte)8);
			output.WriteInt32(RoleLevel);
		}
		if (ShowType != 0)
		{
			output.WriteRawTag((byte)176, (byte)9);
			output.WriteInt32(ShowType);
		}
		if (RoleMaxStar != 0)
		{
			output.WriteRawTag((byte)200, (byte)10);
			output.WriteInt32(RoleMaxStar);
		}
		if (GoldItem != 0)
		{
			output.WriteRawTag((byte)136, (byte)11);
			output.WriteInt32(GoldItem);
		}
		if (MinMood != 0)
		{
			output.WriteRawTag((byte)208, (byte)11);
			output.WriteInt32(MinMood);
		}
		if (RandomSeedId != 0)
		{
			output.WriteRawTag((byte)184, (byte)12);
			output.WriteInt32(RandomSeedId);
		}
		if (rogueResGainDataTotalNotify_ != null)
		{
			output.WriteRawTag((byte)210, (byte)12);
			output.WriteMessage((IMessage)(object)RogueResGainDataTotalNotify);
		}
		if (rogueResInstOptionsNotify_ != null)
		{
			output.WriteRawTag((byte)226, (byte)13);
			output.WriteMessage((IMessage)(object)RogueResInstOptionsNotify);
		}
		if (Columns != 0)
		{
			output.WriteRawTag((byte)232, (byte)13);
			output.WriteInt32(Columns);
		}
		if (MoodRuleId != 0)
		{
			output.WriteRawTag((byte)216, (byte)14);
			output.WriteInt32(MoodRuleId);
		}
		rogueResGridDatas_.WriteTo(ref output, _repeated_rogueResGridDatas_codec);
		if (Fov != 0)
		{
			output.WriteRawTag((byte)208, (byte)15);
			output.WriteInt32(Fov);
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
		if (InstId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (RandomSeedId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RandomSeedId);
		}
		num += rogueResGridDatas_.CalculateSize(_repeated_rogueResGridDatas_codec);
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (InBattle)
		{
			num += 2;
		}
		if (Fov != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Fov);
		}
		if (Mood != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Mood);
		}
		if (MoodRuleId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MoodRuleId);
		}
		if (RoleMaxStar != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RoleMaxStar);
		}
		if (RoleLevel != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RoleLevel);
		}
		if (GoldItem != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GoldItem);
		}
		if (Columns != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Columns);
		}
		if (Rows != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Rows);
		}
		if (ShowType != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ShowType);
		}
		if (MaxMood != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MaxMood);
		}
		if (MinMood != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MinMood);
		}
		if (TeamLevel != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TeamLevel);
		}
		num += rogueResFormations_.CalculateSize(_repeated_rogueResFormations_codec);
		if (rogueResOpDataNotify_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueResOpDataNotify);
		}
		if (rogueResInstOptionsNotify_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueResInstOptionsNotify);
		}
		if (rogueResGainDataTotalNotify_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueResGainDataTotalNotify);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResInstGlobalDataNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.InstId != 0)
		{
			InstId = other.InstId;
		}
		if (other.RandomSeedId != 0)
		{
			RandomSeedId = other.RandomSeedId;
		}
		rogueResGridDatas_.Add((IEnumerable<RogueResGridData>)other.rogueResGridDatas_);
		if (other.Index != 0)
		{
			Index = other.Index;
		}
		if (other.InBattle)
		{
			InBattle = other.InBattle;
		}
		if (other.Fov != 0)
		{
			Fov = other.Fov;
		}
		if (other.Mood != 0)
		{
			Mood = other.Mood;
		}
		if (other.MoodRuleId != 0)
		{
			MoodRuleId = other.MoodRuleId;
		}
		if (other.RoleMaxStar != 0)
		{
			RoleMaxStar = other.RoleMaxStar;
		}
		if (other.RoleLevel != 0)
		{
			RoleLevel = other.RoleLevel;
		}
		if (other.GoldItem != 0)
		{
			GoldItem = other.GoldItem;
		}
		if (other.Columns != 0)
		{
			Columns = other.Columns;
		}
		if (other.Rows != 0)
		{
			Rows = other.Rows;
		}
		if (other.ShowType != 0)
		{
			ShowType = other.ShowType;
		}
		if (other.MaxMood != 0)
		{
			MaxMood = other.MaxMood;
		}
		if (other.MinMood != 0)
		{
			MinMood = other.MinMood;
		}
		if (other.TeamLevel != 0)
		{
			TeamLevel = other.TeamLevel;
		}
		rogueResFormations_.Add((IEnumerable<RogueResFormation>)other.rogueResFormations_);
		if (other.rogueResOpDataNotify_ != null)
		{
			if (rogueResOpDataNotify_ == null)
			{
				RogueResOpDataNotify = new RogueResOpDataNotify();
			}
			RogueResOpDataNotify.MergeFrom(other.RogueResOpDataNotify);
		}
		if (other.rogueResInstOptionsNotify_ != null)
		{
			if (rogueResInstOptionsNotify_ == null)
			{
				RogueResInstOptionsNotify = new RogueResInstOptionsNotify();
			}
			RogueResInstOptionsNotify.MergeFrom(other.RogueResInstOptionsNotify);
		}
		if (other.rogueResGainDataTotalNotify_ != null)
		{
			if (rogueResGainDataTotalNotify_ == null)
			{
				RogueResGainDataTotalNotify = new RogueResGainDataTotalNotify();
			}
			RogueResGainDataTotalNotify.MergeFrom(other.RogueResGainDataTotalNotify);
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
			case 64u:
				Index = input.ReadInt32();
				break;
			case 104u:
				InBattle = input.ReadBool();
				break;
			case 256u:
				Rows = input.ReadInt32();
				break;
			case 416u:
				InstId = input.ReadInt32();
				break;
			case 618u:
				rogueResFormations_.AddEntriesFrom(ref input, _repeated_rogueResFormations_codec);
				break;
			case 904u:
				Mood = input.ReadInt32();
				break;
			case 922u:
				if (rogueResOpDataNotify_ == null)
				{
					RogueResOpDataNotify = new RogueResOpDataNotify();
				}
				input.ReadMessage((IMessage)(object)RogueResOpDataNotify);
				break;
			case 936u:
				MaxMood = input.ReadInt32();
				break;
			case 1024u:
				TeamLevel = input.ReadInt32();
				break;
			case 1056u:
				RoleLevel = input.ReadInt32();
				break;
			case 1200u:
				ShowType = input.ReadInt32();
				break;
			case 1352u:
				RoleMaxStar = input.ReadInt32();
				break;
			case 1416u:
				GoldItem = input.ReadInt32();
				break;
			case 1488u:
				MinMood = input.ReadInt32();
				break;
			case 1592u:
				RandomSeedId = input.ReadInt32();
				break;
			case 1618u:
				if (rogueResGainDataTotalNotify_ == null)
				{
					RogueResGainDataTotalNotify = new RogueResGainDataTotalNotify();
				}
				input.ReadMessage((IMessage)(object)RogueResGainDataTotalNotify);
				break;
			case 1762u:
				if (rogueResInstOptionsNotify_ == null)
				{
					RogueResInstOptionsNotify = new RogueResInstOptionsNotify();
				}
				input.ReadMessage((IMessage)(object)RogueResInstOptionsNotify);
				break;
			case 1768u:
				Columns = input.ReadInt32();
				break;
			case 1880u:
				MoodRuleId = input.ReadInt32();
				break;
			case 1970u:
				rogueResGridDatas_.AddEntriesFrom(ref input, _repeated_rogueResGridDatas_codec);
				break;
			case 2000u:
				Fov = input.ReadInt32();
				break;
			}
		}
	}
}
