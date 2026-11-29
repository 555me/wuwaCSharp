using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SolarSchoolSaveGamePb : IMessage<SolarSchoolSaveGamePb>, IMessage, IEquatable<SolarSchoolSaveGamePb>, IDeepCloneable<SolarSchoolSaveGamePb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerFieldNumber = 1;

	private SolarSchoolPlayerDataPb player_;

	public const int TimeFieldNumber = 2;

	private SolarSchoolTimeDataPb time_;

	public const int CharacterFieldNumber = 3;

	private SolarSchoolCharacterDataPb character_;

	public const int QuestFieldNumber = 4;

	private SolarSchoolQuestDataPb quest_;

	public const int InventoryFieldNumber = 5;

	private SolarSchoolInventoryDataPb inventory_;

	public const int ScheduleFieldNumber = 6;

	private SolarSchoolScheduleDataPb schedule_;

	public const int ExamFieldNumber = 7;

	private SolarSchoolExamDataPb exam_;

	public const int ShopFieldNumber = 8;

	private SolarSchoolShopDataPb shop_;

	public const int AvgFieldNumber = 9;

	private SolarSchoolAvgDataPb avg_;

	public const int SummaryFieldNumber = 10;

	private SolarSchoolSummaryRecordDataPb summary_;

	public const int LocationFieldNumber = 11;

	private SolarSchoolLocationDataPb location_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolPlayerDataPb Player
	{
		get
		{
			return player_;
		}
		set
		{
			player_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolTimeDataPb Time
	{
		get
		{
			return time_;
		}
		set
		{
			time_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolCharacterDataPb Character
	{
		get
		{
			return character_;
		}
		set
		{
			character_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolQuestDataPb Quest
	{
		get
		{
			return quest_;
		}
		set
		{
			quest_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolInventoryDataPb Inventory
	{
		get
		{
			return inventory_;
		}
		set
		{
			inventory_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolScheduleDataPb Schedule
	{
		get
		{
			return schedule_;
		}
		set
		{
			schedule_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolExamDataPb Exam
	{
		get
		{
			return exam_;
		}
		set
		{
			exam_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolShopDataPb Shop
	{
		get
		{
			return shop_;
		}
		set
		{
			shop_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolAvgDataPb Avg
	{
		get
		{
			return avg_;
		}
		set
		{
			avg_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSummaryRecordDataPb Summary
	{
		get
		{
			return summary_;
		}
		set
		{
			summary_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolLocationDataPb Location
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

	public static SolarSchoolSaveGamePb Create()
	{
		return new SolarSchoolSaveGamePb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSaveGamePb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSaveGamePb(SolarSchoolSaveGamePb other)
		: this()
	{
		player_ = ((other.player_ != null) ? other.player_.Clone() : null);
		time_ = ((other.time_ != null) ? other.time_.Clone() : null);
		character_ = ((other.character_ != null) ? other.character_.Clone() : null);
		quest_ = ((other.quest_ != null) ? other.quest_.Clone() : null);
		inventory_ = ((other.inventory_ != null) ? other.inventory_.Clone() : null);
		schedule_ = ((other.schedule_ != null) ? other.schedule_.Clone() : null);
		exam_ = ((other.exam_ != null) ? other.exam_.Clone() : null);
		shop_ = ((other.shop_ != null) ? other.shop_.Clone() : null);
		avg_ = ((other.avg_ != null) ? other.avg_.Clone() : null);
		summary_ = ((other.summary_ != null) ? other.summary_.Clone() : null);
		location_ = ((other.location_ != null) ? other.location_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSaveGamePb Clone()
	{
		return new SolarSchoolSaveGamePb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SolarSchoolSaveGamePb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SolarSchoolSaveGamePb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Player, other.Player))
		{
			return false;
		}
		if (!object.Equals(Time, other.Time))
		{
			return false;
		}
		if (!object.Equals(Character, other.Character))
		{
			return false;
		}
		if (!object.Equals(Quest, other.Quest))
		{
			return false;
		}
		if (!object.Equals(Inventory, other.Inventory))
		{
			return false;
		}
		if (!object.Equals(Schedule, other.Schedule))
		{
			return false;
		}
		if (!object.Equals(Exam, other.Exam))
		{
			return false;
		}
		if (!object.Equals(Shop, other.Shop))
		{
			return false;
		}
		if (!object.Equals(Avg, other.Avg))
		{
			return false;
		}
		if (!object.Equals(Summary, other.Summary))
		{
			return false;
		}
		if (!object.Equals(Location, other.Location))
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
		if (player_ != null)
		{
			num ^= Player.GetHashCode();
		}
		if (time_ != null)
		{
			num ^= Time.GetHashCode();
		}
		if (character_ != null)
		{
			num ^= Character.GetHashCode();
		}
		if (quest_ != null)
		{
			num ^= Quest.GetHashCode();
		}
		if (inventory_ != null)
		{
			num ^= Inventory.GetHashCode();
		}
		if (schedule_ != null)
		{
			num ^= Schedule.GetHashCode();
		}
		if (exam_ != null)
		{
			num ^= Exam.GetHashCode();
		}
		if (shop_ != null)
		{
			num ^= Shop.GetHashCode();
		}
		if (avg_ != null)
		{
			num ^= Avg.GetHashCode();
		}
		if (summary_ != null)
		{
			num ^= Summary.GetHashCode();
		}
		if (location_ != null)
		{
			num ^= Location.GetHashCode();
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
		if (player_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)Player);
		}
		if (time_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)Time);
		}
		if (character_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)Character);
		}
		if (quest_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)Quest);
		}
		if (inventory_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)Inventory);
		}
		if (schedule_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)Schedule);
		}
		if (exam_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)Exam);
		}
		if (shop_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)Shop);
		}
		if (avg_ != null)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)Avg);
		}
		if (summary_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)Summary);
		}
		if (location_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)Location);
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
		if (player_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Player);
		}
		if (time_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Time);
		}
		if (character_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Character);
		}
		if (quest_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Quest);
		}
		if (inventory_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Inventory);
		}
		if (schedule_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Schedule);
		}
		if (exam_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Exam);
		}
		if (shop_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Shop);
		}
		if (avg_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Avg);
		}
		if (summary_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Summary);
		}
		if (location_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Location);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SolarSchoolSaveGamePb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.player_ != null)
		{
			if (player_ == null)
			{
				Player = new SolarSchoolPlayerDataPb();
			}
			Player.MergeFrom(other.Player);
		}
		if (other.time_ != null)
		{
			if (time_ == null)
			{
				Time = new SolarSchoolTimeDataPb();
			}
			Time.MergeFrom(other.Time);
		}
		if (other.character_ != null)
		{
			if (character_ == null)
			{
				Character = new SolarSchoolCharacterDataPb();
			}
			Character.MergeFrom(other.Character);
		}
		if (other.quest_ != null)
		{
			if (quest_ == null)
			{
				Quest = new SolarSchoolQuestDataPb();
			}
			Quest.MergeFrom(other.Quest);
		}
		if (other.inventory_ != null)
		{
			if (inventory_ == null)
			{
				Inventory = new SolarSchoolInventoryDataPb();
			}
			Inventory.MergeFrom(other.Inventory);
		}
		if (other.schedule_ != null)
		{
			if (schedule_ == null)
			{
				Schedule = new SolarSchoolScheduleDataPb();
			}
			Schedule.MergeFrom(other.Schedule);
		}
		if (other.exam_ != null)
		{
			if (exam_ == null)
			{
				Exam = new SolarSchoolExamDataPb();
			}
			Exam.MergeFrom(other.Exam);
		}
		if (other.shop_ != null)
		{
			if (shop_ == null)
			{
				Shop = new SolarSchoolShopDataPb();
			}
			Shop.MergeFrom(other.Shop);
		}
		if (other.avg_ != null)
		{
			if (avg_ == null)
			{
				Avg = new SolarSchoolAvgDataPb();
			}
			Avg.MergeFrom(other.Avg);
		}
		if (other.summary_ != null)
		{
			if (summary_ == null)
			{
				Summary = new SolarSchoolSummaryRecordDataPb();
			}
			Summary.MergeFrom(other.Summary);
		}
		if (other.location_ != null)
		{
			if (location_ == null)
			{
				Location = new SolarSchoolLocationDataPb();
			}
			Location.MergeFrom(other.Location);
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
			case 10u:
				if (player_ == null)
				{
					Player = new SolarSchoolPlayerDataPb();
				}
				input.ReadMessage((IMessage)(object)Player);
				break;
			case 18u:
				if (time_ == null)
				{
					Time = new SolarSchoolTimeDataPb();
				}
				input.ReadMessage((IMessage)(object)Time);
				break;
			case 26u:
				if (character_ == null)
				{
					Character = new SolarSchoolCharacterDataPb();
				}
				input.ReadMessage((IMessage)(object)Character);
				break;
			case 34u:
				if (quest_ == null)
				{
					Quest = new SolarSchoolQuestDataPb();
				}
				input.ReadMessage((IMessage)(object)Quest);
				break;
			case 42u:
				if (inventory_ == null)
				{
					Inventory = new SolarSchoolInventoryDataPb();
				}
				input.ReadMessage((IMessage)(object)Inventory);
				break;
			case 50u:
				if (schedule_ == null)
				{
					Schedule = new SolarSchoolScheduleDataPb();
				}
				input.ReadMessage((IMessage)(object)Schedule);
				break;
			case 58u:
				if (exam_ == null)
				{
					Exam = new SolarSchoolExamDataPb();
				}
				input.ReadMessage((IMessage)(object)Exam);
				break;
			case 66u:
				if (shop_ == null)
				{
					Shop = new SolarSchoolShopDataPb();
				}
				input.ReadMessage((IMessage)(object)Shop);
				break;
			case 74u:
				if (avg_ == null)
				{
					Avg = new SolarSchoolAvgDataPb();
				}
				input.ReadMessage((IMessage)(object)Avg);
				break;
			case 82u:
				if (summary_ == null)
				{
					Summary = new SolarSchoolSummaryRecordDataPb();
				}
				input.ReadMessage((IMessage)(object)Summary);
				break;
			case 90u:
				if (location_ == null)
				{
					Location = new SolarSchoolLocationDataPb();
				}
				input.ReadMessage((IMessage)(object)Location);
				break;
			}
		}
	}
}
