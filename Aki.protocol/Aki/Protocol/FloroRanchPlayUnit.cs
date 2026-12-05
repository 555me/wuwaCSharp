using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FloroRanchPlayUnit : IMessage<FloroRanchPlayUnit>, IMessage, IEquatable<FloroRanchPlayUnit>, IDeepCloneable<FloroRanchPlayUnit>, IBufferMessage
{
	private static readonly MessageParser<FloroRanchPlayUnit> _parser = new MessageParser<FloroRanchPlayUnit>((Func<FloroRanchPlayUnit>)(() => new FloroRanchPlayUnit()));

	private UnknownFieldSet _unknownFields;

	public const int PlayIncIdFieldNumber = 1;

	private int playIncId_;

	public const int TypeFieldNumber = 2;

	private FloroRanchActionUnitType type_;

	public const int IdFieldNumber = 3;

	private int id_;

	public const int PointFieldNumber = 4;

	private int point_;

	public const int StartStageFieldNumber = 5;

	private int startStage_;

	public const int StartDayFieldNumber = 6;

	private int startDay_;

	public const int TagIdFieldNumber = 7;

	private int tagId_;

	public const int BuffListFieldNumber = 8;

	private static readonly FieldCodec<FloroRanchPlayBuff> _repeated_buffList_codec = FieldCodec.ForMessage<FloroRanchPlayBuff>(66u, FloroRanchPlayBuff.Parser);

	private readonly RepeatedField<FloroRanchPlayBuff> buffList_ = new RepeatedField<FloroRanchPlayBuff>();

	public const int NumFieldNumber = 9;

	private int num_;

	public const int ExtraSalaryFieldNumber = 10;

	private long extraSalary_;

	public const int RemoveCostFieldNumber = 11;

	private int removeCost_;

	public const int EvolveDataFieldNumber = 12;

	private FREvolveData evolveData_;

	public const int SKillDataFieldNumber = 13;

	private FRSkillData sKillData_;

	public const int SalaryFieldNumber = 14;

	private long salary_;

	public const int ToyLvFieldNumber = 15;

	private long toyLv_;

	public const int SelfDefineValueFieldNumber = 16;

	private FRActionSelfDefineValue selfDefineValue_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FloroRanchPlayUnit> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayIncId
	{
		get
		{
			return playIncId_;
		}
		set
		{
			playIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchActionUnitType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Point
	{
		get
		{
			return point_;
		}
		set
		{
			point_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StartStage
	{
		get
		{
			return startStage_;
		}
		set
		{
			startStage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StartDay
	{
		get
		{
			return startDay_;
		}
		set
		{
			startDay_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TagId
	{
		get
		{
			return tagId_;
		}
		set
		{
			tagId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FloroRanchPlayBuff> BuffList => buffList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Num
	{
		get
		{
			return num_;
		}
		set
		{
			num_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ExtraSalary
	{
		get
		{
			return extraSalary_;
		}
		set
		{
			extraSalary_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RemoveCost
	{
		get
		{
			return removeCost_;
		}
		set
		{
			removeCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FREvolveData EvolveData
	{
		get
		{
			return evolveData_;
		}
		set
		{
			evolveData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRSkillData SKillData
	{
		get
		{
			return sKillData_;
		}
		set
		{
			sKillData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Salary
	{
		get
		{
			return salary_;
		}
		set
		{
			salary_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ToyLv
	{
		get
		{
			return toyLv_;
		}
		set
		{
			toyLv_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRActionSelfDefineValue SelfDefineValue
	{
		get
		{
			return selfDefineValue_;
		}
		set
		{
			selfDefineValue_ = value;
		}
	}

	public static FloroRanchPlayUnit Create()
	{
		return new FloroRanchPlayUnit();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayUnit()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayUnit(FloroRanchPlayUnit other)
		: this()
	{
		playIncId_ = other.playIncId_;
		type_ = other.type_;
		id_ = other.id_;
		point_ = other.point_;
		startStage_ = other.startStage_;
		startDay_ = other.startDay_;
		tagId_ = other.tagId_;
		buffList_ = other.buffList_.Clone();
		num_ = other.num_;
		extraSalary_ = other.extraSalary_;
		removeCost_ = other.removeCost_;
		evolveData_ = ((other.evolveData_ != null) ? other.evolveData_.Clone() : null);
		sKillData_ = ((other.sKillData_ != null) ? other.sKillData_.Clone() : null);
		salary_ = other.salary_;
		toyLv_ = other.toyLv_;
		selfDefineValue_ = ((other.selfDefineValue_ != null) ? other.selfDefineValue_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayUnit Clone()
	{
		return new FloroRanchPlayUnit(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FloroRanchPlayUnit);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroRanchPlayUnit other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayIncId != other.PlayIncId)
		{
			return false;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (Point != other.Point)
		{
			return false;
		}
		if (StartStage != other.StartStage)
		{
			return false;
		}
		if (StartDay != other.StartDay)
		{
			return false;
		}
		if (TagId != other.TagId)
		{
			return false;
		}
		if (!buffList_.Equals(other.buffList_))
		{
			return false;
		}
		if (Num != other.Num)
		{
			return false;
		}
		if (ExtraSalary != other.ExtraSalary)
		{
			return false;
		}
		if (RemoveCost != other.RemoveCost)
		{
			return false;
		}
		if (!object.Equals(EvolveData, other.EvolveData))
		{
			return false;
		}
		if (!object.Equals(SKillData, other.SKillData))
		{
			return false;
		}
		if (Salary != other.Salary)
		{
			return false;
		}
		if (ToyLv != other.ToyLv)
		{
			return false;
		}
		if (!object.Equals(SelfDefineValue, other.SelfDefineValue))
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
		if (PlayIncId != 0)
		{
			num ^= PlayIncId.GetHashCode();
		}
		if (Type != FloroRanchActionUnitType.Terrain)
		{
			num ^= Type.GetHashCode();
		}
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Point != 0)
		{
			num ^= Point.GetHashCode();
		}
		if (StartStage != 0)
		{
			num ^= StartStage.GetHashCode();
		}
		if (StartDay != 0)
		{
			num ^= StartDay.GetHashCode();
		}
		if (TagId != 0)
		{
			num ^= TagId.GetHashCode();
		}
		num ^= ((object)buffList_).GetHashCode();
		if (Num != 0)
		{
			num ^= Num.GetHashCode();
		}
		if (ExtraSalary != 0L)
		{
			num ^= ExtraSalary.GetHashCode();
		}
		if (RemoveCost != 0)
		{
			num ^= RemoveCost.GetHashCode();
		}
		if (evolveData_ != null)
		{
			num ^= EvolveData.GetHashCode();
		}
		if (sKillData_ != null)
		{
			num ^= SKillData.GetHashCode();
		}
		if (Salary != 0L)
		{
			num ^= Salary.GetHashCode();
		}
		if (ToyLv != 0L)
		{
			num ^= ToyLv.GetHashCode();
		}
		if (selfDefineValue_ != null)
		{
			num ^= SelfDefineValue.GetHashCode();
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
		if (PlayIncId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PlayIncId);
		}
		if (Type != FloroRanchActionUnitType.Terrain)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Type);
		}
		if (Id != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Id);
		}
		if (Point != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Point);
		}
		if (StartStage != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(StartStage);
		}
		if (StartDay != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(StartDay);
		}
		if (TagId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(TagId);
		}
		buffList_.WriteTo(ref output, _repeated_buffList_codec);
		if (Num != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(Num);
		}
		if (ExtraSalary != 0L)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt64(ExtraSalary);
		}
		if (RemoveCost != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(RemoveCost);
		}
		if (evolveData_ != null)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)EvolveData);
		}
		if (sKillData_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)SKillData);
		}
		if (Salary != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(Salary);
		}
		if (ToyLv != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(ToyLv);
		}
		if (selfDefineValue_ != null)
		{
			output.WriteRawTag((byte)130, (byte)1);
			output.WriteMessage((IMessage)(object)SelfDefineValue);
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
		if (PlayIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayIncId);
		}
		if (Type != FloroRanchActionUnitType.Terrain)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Point != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Point);
		}
		if (StartStage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartStage);
		}
		if (StartDay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartDay);
		}
		if (TagId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TagId);
		}
		num += buffList_.CalculateSize(_repeated_buffList_codec);
		if (Num != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Num);
		}
		if (ExtraSalary != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ExtraSalary);
		}
		if (RemoveCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RemoveCost);
		}
		if (evolveData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EvolveData);
		}
		if (sKillData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SKillData);
		}
		if (Salary != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Salary);
		}
		if (ToyLv != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ToyLv);
		}
		if (selfDefineValue_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SelfDefineValue);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FloroRanchPlayUnit other)
	{
		if (other == null)
		{
			return;
		}
		if (other.PlayIncId != 0)
		{
			PlayIncId = other.PlayIncId;
		}
		if (other.Type != FloroRanchActionUnitType.Terrain)
		{
			Type = other.Type;
		}
		if (other.Id != 0)
		{
			Id = other.Id;
		}
		if (other.Point != 0)
		{
			Point = other.Point;
		}
		if (other.StartStage != 0)
		{
			StartStage = other.StartStage;
		}
		if (other.StartDay != 0)
		{
			StartDay = other.StartDay;
		}
		if (other.TagId != 0)
		{
			TagId = other.TagId;
		}
		buffList_.Add((IEnumerable<FloroRanchPlayBuff>)other.buffList_);
		if (other.Num != 0)
		{
			Num = other.Num;
		}
		if (other.ExtraSalary != 0L)
		{
			ExtraSalary = other.ExtraSalary;
		}
		if (other.RemoveCost != 0)
		{
			RemoveCost = other.RemoveCost;
		}
		if (other.evolveData_ != null)
		{
			if (evolveData_ == null)
			{
				EvolveData = new FREvolveData();
			}
			EvolveData.MergeFrom(other.EvolveData);
		}
		if (other.sKillData_ != null)
		{
			if (sKillData_ == null)
			{
				SKillData = new FRSkillData();
			}
			SKillData.MergeFrom(other.SKillData);
		}
		if (other.Salary != 0L)
		{
			Salary = other.Salary;
		}
		if (other.ToyLv != 0L)
		{
			ToyLv = other.ToyLv;
		}
		if (other.selfDefineValue_ != null)
		{
			if (selfDefineValue_ == null)
			{
				SelfDefineValue = new FRActionSelfDefineValue();
			}
			SelfDefineValue.MergeFrom(other.SelfDefineValue);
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
				PlayIncId = input.ReadInt32();
				break;
			case 16u:
				Type = (FloroRanchActionUnitType)input.ReadEnum();
				break;
			case 24u:
				Id = input.ReadInt32();
				break;
			case 32u:
				Point = input.ReadInt32();
				break;
			case 40u:
				StartStage = input.ReadInt32();
				break;
			case 48u:
				StartDay = input.ReadInt32();
				break;
			case 56u:
				TagId = input.ReadInt32();
				break;
			case 66u:
				buffList_.AddEntriesFrom(ref input, _repeated_buffList_codec);
				break;
			case 72u:
				Num = input.ReadInt32();
				break;
			case 80u:
				ExtraSalary = input.ReadInt64();
				break;
			case 88u:
				RemoveCost = input.ReadInt32();
				break;
			case 98u:
				if (evolveData_ == null)
				{
					EvolveData = new FREvolveData();
				}
				input.ReadMessage((IMessage)(object)EvolveData);
				break;
			case 106u:
				if (sKillData_ == null)
				{
					SKillData = new FRSkillData();
				}
				input.ReadMessage((IMessage)(object)SKillData);
				break;
			case 112u:
				Salary = input.ReadInt64();
				break;
			case 120u:
				ToyLv = input.ReadInt64();
				break;
			case 130u:
				if (selfDefineValue_ == null)
				{
					SelfDefineValue = new FRActionSelfDefineValue();
				}
				input.ReadMessage((IMessage)(object)SelfDefineValue);
				break;
			}
		}
	}
}
