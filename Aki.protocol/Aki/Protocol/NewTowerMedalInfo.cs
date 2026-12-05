using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NewTowerMedalInfo : IMessage<NewTowerMedalInfo>, IMessage, IEquatable<NewTowerMedalInfo>, IDeepCloneable<NewTowerMedalInfo>, IBufferMessage
{
	private static readonly MessageParser<NewTowerMedalInfo> _parser = new MessageParser<NewTowerMedalInfo>((Func<NewTowerMedalInfo>)(() => new NewTowerMedalInfo()));

	private UnknownFieldSet _unknownFields;

	public const int MedalGroupIdFieldNumber = 1;

	private int medalGroupId_;

	public const int SeasonIdFieldNumber = 2;

	private int seasonId_;

	public const int CycleIdFieldNumber = 3;

	private int cycleId_;

	public const int ProgressFieldNumber = 4;

	private int progress_;

	public const int CompleteTimeFieldNumber = 5;

	private long completeTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NewTowerMedalInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MedalGroupId
	{
		get
		{
			return medalGroupId_;
		}
		set
		{
			medalGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SeasonId
	{
		get
		{
			return seasonId_;
		}
		set
		{
			seasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CycleId
	{
		get
		{
			return cycleId_;
		}
		set
		{
			cycleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Progress
	{
		get
		{
			return progress_;
		}
		set
		{
			progress_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CompleteTime
	{
		get
		{
			return completeTime_;
		}
		set
		{
			completeTime_ = value;
		}
	}

	public static NewTowerMedalInfo Create()
	{
		return new NewTowerMedalInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerMedalInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerMedalInfo(NewTowerMedalInfo other)
		: this()
	{
		medalGroupId_ = other.medalGroupId_;
		seasonId_ = other.seasonId_;
		cycleId_ = other.cycleId_;
		progress_ = other.progress_;
		completeTime_ = other.completeTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerMedalInfo Clone()
	{
		return new NewTowerMedalInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewTowerMedalInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewTowerMedalInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MedalGroupId != other.MedalGroupId)
		{
			return false;
		}
		if (SeasonId != other.SeasonId)
		{
			return false;
		}
		if (CycleId != other.CycleId)
		{
			return false;
		}
		if (Progress != other.Progress)
		{
			return false;
		}
		if (CompleteTime != other.CompleteTime)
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
		if (MedalGroupId != 0)
		{
			num ^= MedalGroupId.GetHashCode();
		}
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (CycleId != 0)
		{
			num ^= CycleId.GetHashCode();
		}
		if (Progress != 0)
		{
			num ^= Progress.GetHashCode();
		}
		if (CompleteTime != 0L)
		{
			num ^= CompleteTime.GetHashCode();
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
		if (MedalGroupId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(MedalGroupId);
		}
		if (SeasonId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SeasonId);
		}
		if (CycleId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(CycleId);
		}
		if (Progress != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Progress);
		}
		if (CompleteTime != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(CompleteTime);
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
		if (MedalGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MedalGroupId);
		}
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (CycleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CycleId);
		}
		if (Progress != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Progress);
		}
		if (CompleteTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CompleteTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewTowerMedalInfo other)
	{
		if (other != null)
		{
			if (other.MedalGroupId != 0)
			{
				MedalGroupId = other.MedalGroupId;
			}
			if (other.SeasonId != 0)
			{
				SeasonId = other.SeasonId;
			}
			if (other.CycleId != 0)
			{
				CycleId = other.CycleId;
			}
			if (other.Progress != 0)
			{
				Progress = other.Progress;
			}
			if (other.CompleteTime != 0L)
			{
				CompleteTime = other.CompleteTime;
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
				MedalGroupId = input.ReadInt32();
				break;
			case 16u:
				SeasonId = input.ReadInt32();
				break;
			case 24u:
				CycleId = input.ReadInt32();
				break;
			case 32u:
				Progress = input.ReadInt32();
				break;
			case 40u:
				CompleteTime = input.ReadInt64();
				break;
			}
		}
	}
}
