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

	public const int InstIdFieldNumber = 197;

	private int instId_;

	public const int RandomSeedIdFieldNumber = 123;

	private int randomSeedId_;

	public const int RogueResGridDatasFieldNumber = 53;

	private static readonly FieldCodec<RogueResGridData> _repeated_rogueResGridDatas_codec = FieldCodec.ForMessage<RogueResGridData>(426u, RogueResGridData.Parser);

	private readonly RepeatedField<RogueResGridData> rogueResGridDatas_ = new RepeatedField<RogueResGridData>();

	public const int IndexFieldNumber = 95;

	private int index_;

	public const int InBattleFieldNumber = 56;

	private bool inBattle_;

	public const int FovFieldNumber = 2;

	private int fov_;

	public const int MoodFieldNumber = 126;

	private int mood_;

	public const int MoodRuleIdFieldNumber = 149;

	private int moodRuleId_;

	public const int RoleMaxStarFieldNumber = 168;

	private int roleMaxStar_;

	public const int RoleLevelFieldNumber = 96;

	private int roleLevel_;

	public const int GoldItemFieldNumber = 59;

	private int goldItem_;

	public const int ColumnsFieldNumber = 108;

	private int columns_;

	public const int RowsFieldNumber = 51;

	private int rows_;

	public const int ShowTypeFieldNumber = 93;

	private int showType_;

	public const int MaxMoodFieldNumber = 90;

	private int maxMood_;

	public const int MinMoodFieldNumber = 10;

	private int minMood_;

	public const int TeamLevelFieldNumber = 185;

	private int teamLevel_;

	public const int RogueResFormationsFieldNumber = 236;

	private static readonly FieldCodec<RogueResFormation> _repeated_rogueResFormations_codec = FieldCodec.ForMessage<RogueResFormation>(1890u, RogueResFormation.Parser);

	private readonly RepeatedField<RogueResFormation> rogueResFormations_ = new RepeatedField<RogueResFormation>();

	public const int RogueResOpDataNotifyFieldNumber = 209;

	private RogueResOpDataNotify rogueResOpDataNotify_;

	public const int RogueResInstOptionsNotifyFieldNumber = 204;

	private RogueResInstOptionsNotify rogueResInstOptionsNotify_;

	public const int RogueResGainDataTotalNotifyFieldNumber = 129;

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
		if (Fov != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Fov);
		}
		if (MinMood != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(MinMood);
		}
		if (Rows != 0)
		{
			output.WriteRawTag((byte)152, (byte)3);
			output.WriteInt32(Rows);
		}
		rogueResGridDatas_.WriteTo(ref output, _repeated_rogueResGridDatas_codec);
		if (InBattle)
		{
			output.WriteRawTag((byte)192, (byte)3);
			output.WriteBool(InBattle);
		}
		if (GoldItem != 0)
		{
			output.WriteRawTag((byte)216, (byte)3);
			output.WriteInt32(GoldItem);
		}
		if (MaxMood != 0)
		{
			output.WriteRawTag((byte)208, (byte)5);
			output.WriteInt32(MaxMood);
		}
		if (ShowType != 0)
		{
			output.WriteRawTag((byte)232, (byte)5);
			output.WriteInt32(ShowType);
		}
		if (Index != 0)
		{
			output.WriteRawTag((byte)248, (byte)5);
			output.WriteInt32(Index);
		}
		if (RoleLevel != 0)
		{
			output.WriteRawTag((byte)128, (byte)6);
			output.WriteInt32(RoleLevel);
		}
		if (Columns != 0)
		{
			output.WriteRawTag((byte)224, (byte)6);
			output.WriteInt32(Columns);
		}
		if (RandomSeedId != 0)
		{
			output.WriteRawTag((byte)216, (byte)7);
			output.WriteInt32(RandomSeedId);
		}
		if (Mood != 0)
		{
			output.WriteRawTag((byte)240, (byte)7);
			output.WriteInt32(Mood);
		}
		if (rogueResGainDataTotalNotify_ != null)
		{
			output.WriteRawTag((byte)138, (byte)8);
			output.WriteMessage((IMessage)(object)RogueResGainDataTotalNotify);
		}
		if (MoodRuleId != 0)
		{
			output.WriteRawTag((byte)168, (byte)9);
			output.WriteInt32(MoodRuleId);
		}
		if (RoleMaxStar != 0)
		{
			output.WriteRawTag((byte)192, (byte)10);
			output.WriteInt32(RoleMaxStar);
		}
		if (TeamLevel != 0)
		{
			output.WriteRawTag((byte)200, (byte)11);
			output.WriteInt32(TeamLevel);
		}
		if (InstId != 0)
		{
			output.WriteRawTag((byte)168, (byte)12);
			output.WriteInt32(InstId);
		}
		if (rogueResInstOptionsNotify_ != null)
		{
			output.WriteRawTag((byte)226, (byte)12);
			output.WriteMessage((IMessage)(object)RogueResInstOptionsNotify);
		}
		if (rogueResOpDataNotify_ != null)
		{
			output.WriteRawTag((byte)138, (byte)13);
			output.WriteMessage((IMessage)(object)RogueResOpDataNotify);
		}
		rogueResFormations_.WriteTo(ref output, _repeated_rogueResFormations_codec);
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
			num += 2 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (InBattle)
		{
			num += 3;
		}
		if (Fov != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Fov);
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
			num += 1 + CodedOutputStream.ComputeInt32Size(MinMood);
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
			case 16u:
				Fov = input.ReadInt32();
				break;
			case 80u:
				MinMood = input.ReadInt32();
				break;
			case 408u:
				Rows = input.ReadInt32();
				break;
			case 426u:
				rogueResGridDatas_.AddEntriesFrom(ref input, _repeated_rogueResGridDatas_codec);
				break;
			case 448u:
				InBattle = input.ReadBool();
				break;
			case 472u:
				GoldItem = input.ReadInt32();
				break;
			case 720u:
				MaxMood = input.ReadInt32();
				break;
			case 744u:
				ShowType = input.ReadInt32();
				break;
			case 760u:
				Index = input.ReadInt32();
				break;
			case 768u:
				RoleLevel = input.ReadInt32();
				break;
			case 864u:
				Columns = input.ReadInt32();
				break;
			case 984u:
				RandomSeedId = input.ReadInt32();
				break;
			case 1008u:
				Mood = input.ReadInt32();
				break;
			case 1034u:
				if (rogueResGainDataTotalNotify_ == null)
				{
					RogueResGainDataTotalNotify = new RogueResGainDataTotalNotify();
				}
				input.ReadMessage((IMessage)(object)RogueResGainDataTotalNotify);
				break;
			case 1192u:
				MoodRuleId = input.ReadInt32();
				break;
			case 1344u:
				RoleMaxStar = input.ReadInt32();
				break;
			case 1480u:
				TeamLevel = input.ReadInt32();
				break;
			case 1576u:
				InstId = input.ReadInt32();
				break;
			case 1634u:
				if (rogueResInstOptionsNotify_ == null)
				{
					RogueResInstOptionsNotify = new RogueResInstOptionsNotify();
				}
				input.ReadMessage((IMessage)(object)RogueResInstOptionsNotify);
				break;
			case 1674u:
				if (rogueResOpDataNotify_ == null)
				{
					RogueResOpDataNotify = new RogueResOpDataNotify();
				}
				input.ReadMessage((IMessage)(object)RogueResOpDataNotify);
				break;
			case 1890u:
				rogueResFormations_.AddEntriesFrom(ref input, _repeated_rogueResFormations_codec);
				break;
			}
		}
	}
}
