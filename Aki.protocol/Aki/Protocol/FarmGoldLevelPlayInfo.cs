using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FarmGoldLevelPlayInfo : IMessage<FarmGoldLevelPlayInfo>, IMessage, IEquatable<FarmGoldLevelPlayInfo>, IDeepCloneable<FarmGoldLevelPlayInfo>, IBufferMessage
{
	private static readonly MessageParser<FarmGoldLevelPlayInfo> _parser = new MessageParser<FarmGoldLevelPlayInfo>((Func<FarmGoldLevelPlayInfo>)(() => new FarmGoldLevelPlayInfo()));

	private UnknownFieldSet _unknownFields;

	public const int InstIdFieldNumber = 1;

	private int instId_;

	public const int StartTimeFieldNumber = 2;

	private int startTime_;

	public const int IsOpenFieldNumber = 3;

	private bool isOpen_;

	public const int PointFieldNumber = 4;

	private int point_;

	public const int LevelRewardGetFieldNumber = 5;

	private bool levelRewardGet_;

	public const int DifficultyFieldNumber = 6;

	private int difficulty_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FarmGoldLevelPlayInfo> Parser => _parser;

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
	public int StartTime
	{
		get
		{
			return startTime_;
		}
		set
		{
			startTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsOpen
	{
		get
		{
			return isOpen_;
		}
		set
		{
			isOpen_ = value;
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
	public bool LevelRewardGet
	{
		get
		{
			return levelRewardGet_;
		}
		set
		{
			levelRewardGet_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Difficulty
	{
		get
		{
			return difficulty_;
		}
		set
		{
			difficulty_ = value;
		}
	}

	public static FarmGoldLevelPlayInfo Create()
	{
		return new FarmGoldLevelPlayInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FarmGoldLevelPlayInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FarmGoldLevelPlayInfo(FarmGoldLevelPlayInfo other)
		: this()
	{
		instId_ = other.instId_;
		startTime_ = other.startTime_;
		isOpen_ = other.isOpen_;
		point_ = other.point_;
		levelRewardGet_ = other.levelRewardGet_;
		difficulty_ = other.difficulty_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FarmGoldLevelPlayInfo Clone()
	{
		return new FarmGoldLevelPlayInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FarmGoldLevelPlayInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FarmGoldLevelPlayInfo other)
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
		if (StartTime != other.StartTime)
		{
			return false;
		}
		if (IsOpen != other.IsOpen)
		{
			return false;
		}
		if (Point != other.Point)
		{
			return false;
		}
		if (LevelRewardGet != other.LevelRewardGet)
		{
			return false;
		}
		if (Difficulty != other.Difficulty)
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
		if (StartTime != 0)
		{
			num ^= StartTime.GetHashCode();
		}
		if (IsOpen)
		{
			num ^= IsOpen.GetHashCode();
		}
		if (Point != 0)
		{
			num ^= Point.GetHashCode();
		}
		if (LevelRewardGet)
		{
			num ^= LevelRewardGet.GetHashCode();
		}
		if (Difficulty != 0)
		{
			num ^= Difficulty.GetHashCode();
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
		if (InstId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(InstId);
		}
		if (StartTime != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(StartTime);
		}
		if (IsOpen)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsOpen);
		}
		if (Point != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Point);
		}
		if (LevelRewardGet)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(LevelRewardGet);
		}
		if (Difficulty != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(Difficulty);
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
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (StartTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartTime);
		}
		if (IsOpen)
		{
			num += 2;
		}
		if (Point != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Point);
		}
		if (LevelRewardGet)
		{
			num += 2;
		}
		if (Difficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Difficulty);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FarmGoldLevelPlayInfo other)
	{
		if (other != null)
		{
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			if (other.StartTime != 0)
			{
				StartTime = other.StartTime;
			}
			if (other.IsOpen)
			{
				IsOpen = other.IsOpen;
			}
			if (other.Point != 0)
			{
				Point = other.Point;
			}
			if (other.LevelRewardGet)
			{
				LevelRewardGet = other.LevelRewardGet;
			}
			if (other.Difficulty != 0)
			{
				Difficulty = other.Difficulty;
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
				InstId = input.ReadInt32();
				break;
			case 16u:
				StartTime = input.ReadInt32();
				break;
			case 24u:
				IsOpen = input.ReadBool();
				break;
			case 32u:
				Point = input.ReadInt32();
				break;
			case 40u:
				LevelRewardGet = input.ReadBool();
				break;
			case 48u:
				Difficulty = input.ReadInt32();
				break;
			}
		}
	}
}
