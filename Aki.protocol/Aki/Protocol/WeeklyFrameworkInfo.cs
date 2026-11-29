using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class WeeklyFrameworkInfo : IMessage<WeeklyFrameworkInfo>, IMessage, IEquatable<WeeklyFrameworkInfo>, IDeepCloneable<WeeklyFrameworkInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ConfigIdFieldNumber = 1;

	private int configId_;

	public const int BeginTimeFieldNumber = 3;

	private long beginTime_;

	public const int EndTimeFieldNumber = 4;

	private long endTime_;

	public const int ScoreTasksFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_scoreTasks_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> scoreTasks_ = new RepeatedField<int>();

	public const int WeeklyPlayDatasFieldNumber = 6;

	private static readonly FieldCodec<WeeklyPlayData> _repeated_weeklyPlayDatas_codec = FieldCodec.ForMessage<WeeklyPlayData>(50u, WeeklyPlayData.Parser);

	private readonly RepeatedField<WeeklyPlayData> weeklyPlayDatas_ = new RepeatedField<WeeklyPlayData>();

	public const int WorldLevelFieldNumber = 7;

	private int worldLevel_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConfigId
	{
		get
		{
			return configId_;
		}
		set
		{
			configId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BeginTime
	{
		get
		{
			return beginTime_;
		}
		set
		{
			beginTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EndTime
	{
		get
		{
			return endTime_;
		}
		set
		{
			endTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ScoreTasks => scoreTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<WeeklyPlayData> WeeklyPlayDatas => weeklyPlayDatas_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WorldLevel
	{
		get
		{
			return worldLevel_;
		}
		set
		{
			worldLevel_ = value;
		}
	}

	public static WeeklyFrameworkInfo Create()
	{
		return new WeeklyFrameworkInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeeklyFrameworkInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeeklyFrameworkInfo(WeeklyFrameworkInfo other)
		: this()
	{
		configId_ = other.configId_;
		beginTime_ = other.beginTime_;
		endTime_ = other.endTime_;
		scoreTasks_ = other.scoreTasks_.Clone();
		weeklyPlayDatas_ = other.weeklyPlayDatas_.Clone();
		worldLevel_ = other.worldLevel_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeeklyFrameworkInfo Clone()
	{
		return new WeeklyFrameworkInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WeeklyFrameworkInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WeeklyFrameworkInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ConfigId != other.ConfigId)
		{
			return false;
		}
		if (BeginTime != other.BeginTime)
		{
			return false;
		}
		if (EndTime != other.EndTime)
		{
			return false;
		}
		if (!scoreTasks_.Equals(other.scoreTasks_))
		{
			return false;
		}
		if (!weeklyPlayDatas_.Equals(other.weeklyPlayDatas_))
		{
			return false;
		}
		if (WorldLevel != other.WorldLevel)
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
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		if (BeginTime != 0L)
		{
			num ^= BeginTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		num ^= ((object)scoreTasks_).GetHashCode();
		num ^= ((object)weeklyPlayDatas_).GetHashCode();
		if (WorldLevel != 0)
		{
			num ^= WorldLevel.GetHashCode();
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
		if (ConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ConfigId);
		}
		if (BeginTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(BeginTime);
		}
		if (EndTime != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(EndTime);
		}
		scoreTasks_.WriteTo(ref output, _repeated_scoreTasks_codec);
		weeklyPlayDatas_.WriteTo(ref output, _repeated_weeklyPlayDatas_codec);
		if (WorldLevel != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(WorldLevel);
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
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (BeginTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BeginTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		num += scoreTasks_.CalculateSize(_repeated_scoreTasks_codec);
		num += weeklyPlayDatas_.CalculateSize(_repeated_weeklyPlayDatas_codec);
		if (WorldLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WorldLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WeeklyFrameworkInfo other)
	{
		if (other != null)
		{
			if (other.ConfigId != 0)
			{
				ConfigId = other.ConfigId;
			}
			if (other.BeginTime != 0L)
			{
				BeginTime = other.BeginTime;
			}
			if (other.EndTime != 0L)
			{
				EndTime = other.EndTime;
			}
			scoreTasks_.Add((IEnumerable<int>)other.scoreTasks_);
			weeklyPlayDatas_.Add((IEnumerable<WeeklyPlayData>)other.weeklyPlayDatas_);
			if (other.WorldLevel != 0)
			{
				WorldLevel = other.WorldLevel;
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
				ConfigId = input.ReadInt32();
				break;
			case 24u:
				BeginTime = input.ReadInt64();
				break;
			case 32u:
				EndTime = input.ReadInt64();
				break;
			case 40u:
			case 42u:
				scoreTasks_.AddEntriesFrom(ref input, _repeated_scoreTasks_codec);
				break;
			case 50u:
				weeklyPlayDatas_.AddEntriesFrom(ref input, _repeated_weeklyPlayDatas_codec);
				break;
			case 56u:
				WorldLevel = input.ReadInt32();
				break;
			}
		}
	}
}
