using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FloroRanchPlayInfo : IMessage<FloroRanchPlayInfo>, IMessage, IEquatable<FloroRanchPlayInfo>, IDeepCloneable<FloroRanchPlayInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SubInsIdFieldNumber = 1;

	private int subInsId_;

	public const int TerrainsFieldNumber = 2;

	private static readonly FieldCodec<FloroRanchPlayUnit> _repeated_terrains_codec = FieldCodec.ForMessage<FloroRanchPlayUnit>(18u, FloroRanchPlayUnit.Parser);

	private readonly RepeatedField<FloroRanchPlayUnit> terrains_ = new RepeatedField<FloroRanchPlayUnit>();

	public const int PhantomListFieldNumber = 3;

	private static readonly FieldCodec<FloroRanchPlayUnit> _repeated_phantomList_codec = FieldCodec.ForMessage<FloroRanchPlayUnit>(26u, FloroRanchPlayUnit.Parser);

	private readonly RepeatedField<FloroRanchPlayUnit> phantomList_ = new RepeatedField<FloroRanchPlayUnit>();

	public const int ToyListFieldNumber = 4;

	private static readonly FieldCodec<FloroRanchPlayUnit> _repeated_toyList_codec = FieldCodec.ForMessage<FloroRanchPlayUnit>(34u, FloroRanchPlayUnit.Parser);

	private readonly RepeatedField<FloroRanchPlayUnit> toyList_ = new RepeatedField<FloroRanchPlayUnit>();

	public const int TotalCoinFieldNumber = 5;

	private long totalCoin_;

	public const int TotalDiamondFieldNumber = 6;

	private long totalDiamond_;

	public const int CurCoinFieldNumber = 7;

	private long curCoin_;

	public const int CurDiamondFieldNumber = 8;

	private long curDiamond_;

	public const int SkillIdFieldNumber = 9;

	private int skillId_;

	public const int StageFieldNumber = 10;

	private int stage_;

	public const int DayFieldNumber = 11;

	private int day_;

	public const int StageTributeCountFieldNumber = 12;

	private long stageTributeCount_;

	public const int EnableToyFieldNumber = 13;

	private int enableToy_;

	public const int DungeonFieldNumber = 14;

	private FloroRanchPlayUnit dungeon_;

	public const int RoleFieldNumber = 15;

	private FloroRanchPlayUnit role_;

	public const int IsUnLimitedFieldNumber = 16;

	private bool isUnLimited_;

	public const int CurStageDayNumFieldNumber = 17;

	private int curStageDayNum_;

	public const int TotalDayFieldNumber = 18;

	private int totalDay_;

	public const int RemainDayFieldNumber = 19;

	private int remainDay_;

	public const int RacesFieldNumber = 20;

	private static readonly FieldCodec<int> _repeated_races_codec = FieldCodec.ForInt32(162u);

	private readonly RepeatedField<int> races_ = new RepeatedField<int>();

	public const int IsOverFieldNumber = 21;

	private bool isOver_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SubInsId
	{
		get
		{
			return subInsId_;
		}
		set
		{
			subInsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FloroRanchPlayUnit> Terrains => terrains_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FloroRanchPlayUnit> PhantomList => phantomList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FloroRanchPlayUnit> ToyList => toyList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TotalCoin
	{
		get
		{
			return totalCoin_;
		}
		set
		{
			totalCoin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TotalDiamond
	{
		get
		{
			return totalDiamond_;
		}
		set
		{
			totalDiamond_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CurCoin
	{
		get
		{
			return curCoin_;
		}
		set
		{
			curCoin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CurDiamond
	{
		get
		{
			return curDiamond_;
		}
		set
		{
			curDiamond_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkillId
	{
		get
		{
			return skillId_;
		}
		set
		{
			skillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Stage
	{
		get
		{
			return stage_;
		}
		set
		{
			stage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Day
	{
		get
		{
			return day_;
		}
		set
		{
			day_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long StageTributeCount
	{
		get
		{
			return stageTributeCount_;
		}
		set
		{
			stageTributeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EnableToy
	{
		get
		{
			return enableToy_;
		}
		set
		{
			enableToy_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayUnit Dungeon
	{
		get
		{
			return dungeon_;
		}
		set
		{
			dungeon_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayUnit Role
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
	public bool IsUnLimited
	{
		get
		{
			return isUnLimited_;
		}
		set
		{
			isUnLimited_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurStageDayNum
	{
		get
		{
			return curStageDayNum_;
		}
		set
		{
			curStageDayNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalDay
	{
		get
		{
			return totalDay_;
		}
		set
		{
			totalDay_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RemainDay
	{
		get
		{
			return remainDay_;
		}
		set
		{
			remainDay_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Races => races_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsOver
	{
		get
		{
			return isOver_;
		}
		set
		{
			isOver_ = value;
		}
	}

	public static FloroRanchPlayInfo Create()
	{
		return new FloroRanchPlayInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayInfo(FloroRanchPlayInfo other)
		: this()
	{
		subInsId_ = other.subInsId_;
		terrains_ = other.terrains_.Clone();
		phantomList_ = other.phantomList_.Clone();
		toyList_ = other.toyList_.Clone();
		totalCoin_ = other.totalCoin_;
		totalDiamond_ = other.totalDiamond_;
		curCoin_ = other.curCoin_;
		curDiamond_ = other.curDiamond_;
		skillId_ = other.skillId_;
		stage_ = other.stage_;
		day_ = other.day_;
		stageTributeCount_ = other.stageTributeCount_;
		enableToy_ = other.enableToy_;
		dungeon_ = ((other.dungeon_ != null) ? other.dungeon_.Clone() : null);
		role_ = ((other.role_ != null) ? other.role_.Clone() : null);
		isUnLimited_ = other.isUnLimited_;
		curStageDayNum_ = other.curStageDayNum_;
		totalDay_ = other.totalDay_;
		remainDay_ = other.remainDay_;
		races_ = other.races_.Clone();
		isOver_ = other.isOver_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayInfo Clone()
	{
		return new FloroRanchPlayInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FloroRanchPlayInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroRanchPlayInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SubInsId != other.SubInsId)
		{
			return false;
		}
		if (!terrains_.Equals(other.terrains_))
		{
			return false;
		}
		if (!phantomList_.Equals(other.phantomList_))
		{
			return false;
		}
		if (!toyList_.Equals(other.toyList_))
		{
			return false;
		}
		if (TotalCoin != other.TotalCoin)
		{
			return false;
		}
		if (TotalDiamond != other.TotalDiamond)
		{
			return false;
		}
		if (CurCoin != other.CurCoin)
		{
			return false;
		}
		if (CurDiamond != other.CurDiamond)
		{
			return false;
		}
		if (SkillId != other.SkillId)
		{
			return false;
		}
		if (Stage != other.Stage)
		{
			return false;
		}
		if (Day != other.Day)
		{
			return false;
		}
		if (StageTributeCount != other.StageTributeCount)
		{
			return false;
		}
		if (EnableToy != other.EnableToy)
		{
			return false;
		}
		if (!object.Equals(Dungeon, other.Dungeon))
		{
			return false;
		}
		if (!object.Equals(Role, other.Role))
		{
			return false;
		}
		if (IsUnLimited != other.IsUnLimited)
		{
			return false;
		}
		if (CurStageDayNum != other.CurStageDayNum)
		{
			return false;
		}
		if (TotalDay != other.TotalDay)
		{
			return false;
		}
		if (RemainDay != other.RemainDay)
		{
			return false;
		}
		if (!races_.Equals(other.races_))
		{
			return false;
		}
		if (IsOver != other.IsOver)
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
		if (SubInsId != 0)
		{
			num ^= SubInsId.GetHashCode();
		}
		num ^= ((object)terrains_).GetHashCode();
		num ^= ((object)phantomList_).GetHashCode();
		num ^= ((object)toyList_).GetHashCode();
		if (TotalCoin != 0L)
		{
			num ^= TotalCoin.GetHashCode();
		}
		if (TotalDiamond != 0L)
		{
			num ^= TotalDiamond.GetHashCode();
		}
		if (CurCoin != 0L)
		{
			num ^= CurCoin.GetHashCode();
		}
		if (CurDiamond != 0L)
		{
			num ^= CurDiamond.GetHashCode();
		}
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
		}
		if (Stage != 0)
		{
			num ^= Stage.GetHashCode();
		}
		if (Day != 0)
		{
			num ^= Day.GetHashCode();
		}
		if (StageTributeCount != 0L)
		{
			num ^= StageTributeCount.GetHashCode();
		}
		if (EnableToy != 0)
		{
			num ^= EnableToy.GetHashCode();
		}
		if (dungeon_ != null)
		{
			num ^= Dungeon.GetHashCode();
		}
		if (role_ != null)
		{
			num ^= Role.GetHashCode();
		}
		if (IsUnLimited)
		{
			num ^= IsUnLimited.GetHashCode();
		}
		if (CurStageDayNum != 0)
		{
			num ^= CurStageDayNum.GetHashCode();
		}
		if (TotalDay != 0)
		{
			num ^= TotalDay.GetHashCode();
		}
		if (RemainDay != 0)
		{
			num ^= RemainDay.GetHashCode();
		}
		num ^= ((object)races_).GetHashCode();
		if (IsOver)
		{
			num ^= IsOver.GetHashCode();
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
		if (SubInsId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SubInsId);
		}
		terrains_.WriteTo(ref output, _repeated_terrains_codec);
		phantomList_.WriteTo(ref output, _repeated_phantomList_codec);
		toyList_.WriteTo(ref output, _repeated_toyList_codec);
		if (TotalCoin != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(TotalCoin);
		}
		if (TotalDiamond != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(TotalDiamond);
		}
		if (CurCoin != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(CurCoin);
		}
		if (CurDiamond != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(CurDiamond);
		}
		if (SkillId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(SkillId);
		}
		if (Stage != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(Stage);
		}
		if (Day != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(Day);
		}
		if (StageTributeCount != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(StageTributeCount);
		}
		if (EnableToy != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(EnableToy);
		}
		if (dungeon_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)Dungeon);
		}
		if (role_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)Role);
		}
		if (IsUnLimited)
		{
			output.WriteRawTag((byte)128, (byte)1);
			output.WriteBool(IsUnLimited);
		}
		if (CurStageDayNum != 0)
		{
			output.WriteRawTag((byte)136, (byte)1);
			output.WriteInt32(CurStageDayNum);
		}
		if (TotalDay != 0)
		{
			output.WriteRawTag((byte)144, (byte)1);
			output.WriteInt32(TotalDay);
		}
		if (RemainDay != 0)
		{
			output.WriteRawTag((byte)152, (byte)1);
			output.WriteInt32(RemainDay);
		}
		races_.WriteTo(ref output, _repeated_races_codec);
		if (IsOver)
		{
			output.WriteRawTag((byte)168, (byte)1);
			output.WriteBool(IsOver);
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
		if (SubInsId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubInsId);
		}
		num += terrains_.CalculateSize(_repeated_terrains_codec);
		num += phantomList_.CalculateSize(_repeated_phantomList_codec);
		num += toyList_.CalculateSize(_repeated_toyList_codec);
		if (TotalCoin != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TotalCoin);
		}
		if (TotalDiamond != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TotalDiamond);
		}
		if (CurCoin != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CurCoin);
		}
		if (CurDiamond != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CurDiamond);
		}
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (Stage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Stage);
		}
		if (Day != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Day);
		}
		if (StageTributeCount != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StageTributeCount);
		}
		if (EnableToy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnableToy);
		}
		if (dungeon_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Dungeon);
		}
		if (role_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Role);
		}
		if (IsUnLimited)
		{
			num += 3;
		}
		if (CurStageDayNum != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CurStageDayNum);
		}
		if (TotalDay != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TotalDay);
		}
		if (RemainDay != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RemainDay);
		}
		num += races_.CalculateSize(_repeated_races_codec);
		if (IsOver)
		{
			num += 3;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FloroRanchPlayInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SubInsId != 0)
		{
			SubInsId = other.SubInsId;
		}
		terrains_.Add((IEnumerable<FloroRanchPlayUnit>)other.terrains_);
		phantomList_.Add((IEnumerable<FloroRanchPlayUnit>)other.phantomList_);
		toyList_.Add((IEnumerable<FloroRanchPlayUnit>)other.toyList_);
		if (other.TotalCoin != 0L)
		{
			TotalCoin = other.TotalCoin;
		}
		if (other.TotalDiamond != 0L)
		{
			TotalDiamond = other.TotalDiamond;
		}
		if (other.CurCoin != 0L)
		{
			CurCoin = other.CurCoin;
		}
		if (other.CurDiamond != 0L)
		{
			CurDiamond = other.CurDiamond;
		}
		if (other.SkillId != 0)
		{
			SkillId = other.SkillId;
		}
		if (other.Stage != 0)
		{
			Stage = other.Stage;
		}
		if (other.Day != 0)
		{
			Day = other.Day;
		}
		if (other.StageTributeCount != 0L)
		{
			StageTributeCount = other.StageTributeCount;
		}
		if (other.EnableToy != 0)
		{
			EnableToy = other.EnableToy;
		}
		if (other.dungeon_ != null)
		{
			if (dungeon_ == null)
			{
				Dungeon = new FloroRanchPlayUnit();
			}
			Dungeon.MergeFrom(other.Dungeon);
		}
		if (other.role_ != null)
		{
			if (role_ == null)
			{
				Role = new FloroRanchPlayUnit();
			}
			Role.MergeFrom(other.Role);
		}
		if (other.IsUnLimited)
		{
			IsUnLimited = other.IsUnLimited;
		}
		if (other.CurStageDayNum != 0)
		{
			CurStageDayNum = other.CurStageDayNum;
		}
		if (other.TotalDay != 0)
		{
			TotalDay = other.TotalDay;
		}
		if (other.RemainDay != 0)
		{
			RemainDay = other.RemainDay;
		}
		races_.Add((IEnumerable<int>)other.races_);
		if (other.IsOver)
		{
			IsOver = other.IsOver;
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
				SubInsId = input.ReadInt32();
				break;
			case 18u:
				terrains_.AddEntriesFrom(ref input, _repeated_terrains_codec);
				break;
			case 26u:
				phantomList_.AddEntriesFrom(ref input, _repeated_phantomList_codec);
				break;
			case 34u:
				toyList_.AddEntriesFrom(ref input, _repeated_toyList_codec);
				break;
			case 40u:
				TotalCoin = input.ReadInt64();
				break;
			case 48u:
				TotalDiamond = input.ReadInt64();
				break;
			case 56u:
				CurCoin = input.ReadInt64();
				break;
			case 64u:
				CurDiamond = input.ReadInt64();
				break;
			case 72u:
				SkillId = input.ReadInt32();
				break;
			case 80u:
				Stage = input.ReadInt32();
				break;
			case 88u:
				Day = input.ReadInt32();
				break;
			case 96u:
				StageTributeCount = input.ReadInt64();
				break;
			case 104u:
				EnableToy = input.ReadInt32();
				break;
			case 114u:
				if (dungeon_ == null)
				{
					Dungeon = new FloroRanchPlayUnit();
				}
				input.ReadMessage((IMessage)(object)Dungeon);
				break;
			case 122u:
				if (role_ == null)
				{
					Role = new FloroRanchPlayUnit();
				}
				input.ReadMessage((IMessage)(object)Role);
				break;
			case 128u:
				IsUnLimited = input.ReadBool();
				break;
			case 136u:
				CurStageDayNum = input.ReadInt32();
				break;
			case 144u:
				TotalDay = input.ReadInt32();
				break;
			case 152u:
				RemainDay = input.ReadInt32();
				break;
			case 160u:
			case 162u:
				races_.AddEntriesFrom(ref input, _repeated_races_codec);
				break;
			case 168u:
				IsOver = input.ReadBool();
				break;
			}
		}
	}
}
