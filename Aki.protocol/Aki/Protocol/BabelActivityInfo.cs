using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BabelActivityInfo : IMessage<BabelActivityInfo>, IMessage, IEquatable<BabelActivityInfo>, IDeepCloneable<BabelActivityInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BabelActivityLevelInfosFieldNumber = 1;

	private static readonly FieldCodec<BabelActivityLevelInfo> _repeated_babelActivityLevelInfos_codec = FieldCodec.ForMessage<BabelActivityLevelInfo>(10u, BabelActivityLevelInfo.Parser);

	private readonly RepeatedField<BabelActivityLevelInfo> babelActivityLevelInfos_ = new RepeatedField<BabelActivityLevelInfo>();

	public const int BabelActivityDeTermInfosFieldNumber = 2;

	private static readonly FieldCodec<BabelActivityDeTermInfo> _repeated_babelActivityDeTermInfos_codec = FieldCodec.ForMessage<BabelActivityDeTermInfo>(18u, BabelActivityDeTermInfo.Parser);

	private readonly RepeatedField<BabelActivityDeTermInfo> babelActivityDeTermInfos_ = new RepeatedField<BabelActivityDeTermInfo>();

	public const int BabelActivityBuffInfosFieldNumber = 3;

	private static readonly FieldCodec<BabelActivityBuffInfo> _repeated_babelActivityBuffInfos_codec = FieldCodec.ForMessage<BabelActivityBuffInfo>(26u, BabelActivityBuffInfo.Parser);

	private readonly RepeatedField<BabelActivityBuffInfo> babelActivityBuffInfos_ = new RepeatedField<BabelActivityBuffInfo>();

	public const int ActivityTasksFieldNumber = 4;

	private static readonly FieldCodec<ActivityTask> _repeated_activityTasks_codec = FieldCodec.ForMessage<ActivityTask>(34u, ActivityTask.Parser);

	private readonly RepeatedField<ActivityTask> activityTasks_ = new RepeatedField<ActivityTask>();

	public const int DailyActivityTaskFieldNumber = 5;

	private static readonly FieldCodec<ActivityTask> _repeated_dailyActivityTask_codec = FieldCodec.ForMessage<ActivityTask>(42u, ActivityTask.Parser);

	private readonly RepeatedField<ActivityTask> dailyActivityTask_ = new RepeatedField<ActivityTask>();

	public const int ActivityItemNumFieldNumber = 6;

	private int activityItemNum_;

	public const int ShowNameFieldNumber = 7;

	private bool showName_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BabelActivityLevelInfo> BabelActivityLevelInfos => babelActivityLevelInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BabelActivityDeTermInfo> BabelActivityDeTermInfos => babelActivityDeTermInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BabelActivityBuffInfo> BabelActivityBuffInfos => babelActivityBuffInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ActivityTask> ActivityTasks => activityTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ActivityTask> DailyActivityTask => dailyActivityTask_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityItemNum
	{
		get
		{
			return activityItemNum_;
		}
		set
		{
			activityItemNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ShowName
	{
		get
		{
			return showName_;
		}
		set
		{
			showName_ = value;
		}
	}

	public static BabelActivityInfo Create()
	{
		return new BabelActivityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelActivityInfo(BabelActivityInfo other)
		: this()
	{
		babelActivityLevelInfos_ = other.babelActivityLevelInfos_.Clone();
		babelActivityDeTermInfos_ = other.babelActivityDeTermInfos_.Clone();
		babelActivityBuffInfos_ = other.babelActivityBuffInfos_.Clone();
		activityTasks_ = other.activityTasks_.Clone();
		dailyActivityTask_ = other.dailyActivityTask_.Clone();
		activityItemNum_ = other.activityItemNum_;
		showName_ = other.showName_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelActivityInfo Clone()
	{
		return new BabelActivityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BabelActivityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BabelActivityInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!babelActivityLevelInfos_.Equals(other.babelActivityLevelInfos_))
		{
			return false;
		}
		if (!babelActivityDeTermInfos_.Equals(other.babelActivityDeTermInfos_))
		{
			return false;
		}
		if (!babelActivityBuffInfos_.Equals(other.babelActivityBuffInfos_))
		{
			return false;
		}
		if (!activityTasks_.Equals(other.activityTasks_))
		{
			return false;
		}
		if (!dailyActivityTask_.Equals(other.dailyActivityTask_))
		{
			return false;
		}
		if (ActivityItemNum != other.ActivityItemNum)
		{
			return false;
		}
		if (ShowName != other.ShowName)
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
		num ^= ((object)babelActivityLevelInfos_).GetHashCode();
		num ^= ((object)babelActivityDeTermInfos_).GetHashCode();
		num ^= ((object)babelActivityBuffInfos_).GetHashCode();
		num ^= ((object)activityTasks_).GetHashCode();
		num ^= ((object)dailyActivityTask_).GetHashCode();
		if (ActivityItemNum != 0)
		{
			num ^= ActivityItemNum.GetHashCode();
		}
		if (ShowName)
		{
			num ^= ShowName.GetHashCode();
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
		babelActivityLevelInfos_.WriteTo(ref output, _repeated_babelActivityLevelInfos_codec);
		babelActivityDeTermInfos_.WriteTo(ref output, _repeated_babelActivityDeTermInfos_codec);
		babelActivityBuffInfos_.WriteTo(ref output, _repeated_babelActivityBuffInfos_codec);
		activityTasks_.WriteTo(ref output, _repeated_activityTasks_codec);
		dailyActivityTask_.WriteTo(ref output, _repeated_dailyActivityTask_codec);
		if (ActivityItemNum != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(ActivityItemNum);
		}
		if (ShowName)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(ShowName);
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
		num += babelActivityLevelInfos_.CalculateSize(_repeated_babelActivityLevelInfos_codec);
		num += babelActivityDeTermInfos_.CalculateSize(_repeated_babelActivityDeTermInfos_codec);
		num += babelActivityBuffInfos_.CalculateSize(_repeated_babelActivityBuffInfos_codec);
		num += activityTasks_.CalculateSize(_repeated_activityTasks_codec);
		num += dailyActivityTask_.CalculateSize(_repeated_dailyActivityTask_codec);
		if (ActivityItemNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityItemNum);
		}
		if (ShowName)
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
	public void MergeFrom(BabelActivityInfo other)
	{
		if (other != null)
		{
			babelActivityLevelInfos_.Add((IEnumerable<BabelActivityLevelInfo>)other.babelActivityLevelInfos_);
			babelActivityDeTermInfos_.Add((IEnumerable<BabelActivityDeTermInfo>)other.babelActivityDeTermInfos_);
			babelActivityBuffInfos_.Add((IEnumerable<BabelActivityBuffInfo>)other.babelActivityBuffInfos_);
			activityTasks_.Add((IEnumerable<ActivityTask>)other.activityTasks_);
			dailyActivityTask_.Add((IEnumerable<ActivityTask>)other.dailyActivityTask_);
			if (other.ActivityItemNum != 0)
			{
				ActivityItemNum = other.ActivityItemNum;
			}
			if (other.ShowName)
			{
				ShowName = other.ShowName;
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
			case 10u:
				babelActivityLevelInfos_.AddEntriesFrom(ref input, _repeated_babelActivityLevelInfos_codec);
				break;
			case 18u:
				babelActivityDeTermInfos_.AddEntriesFrom(ref input, _repeated_babelActivityDeTermInfos_codec);
				break;
			case 26u:
				babelActivityBuffInfos_.AddEntriesFrom(ref input, _repeated_babelActivityBuffInfos_codec);
				break;
			case 34u:
				activityTasks_.AddEntriesFrom(ref input, _repeated_activityTasks_codec);
				break;
			case 42u:
				dailyActivityTask_.AddEntriesFrom(ref input, _repeated_dailyActivityTask_codec);
				break;
			case 48u:
				ActivityItemNum = input.ReadInt32();
				break;
			case 56u:
				ShowName = input.ReadBool();
				break;
			}
		}
	}
}
