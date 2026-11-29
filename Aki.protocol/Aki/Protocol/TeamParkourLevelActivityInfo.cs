using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TeamParkourLevelActivityInfo : IMessage<TeamParkourLevelActivityInfo>, IMessage, IEquatable<TeamParkourLevelActivityInfo>, IDeepCloneable<TeamParkourLevelActivityInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TeamParkourLevelPlayInfosFieldNumber = 1;

	private static readonly FieldCodec<TeamParkourLevelPlayInfo> _repeated_teamParkourLevelPlayInfos_codec = FieldCodec.ForMessage<TeamParkourLevelPlayInfo>(10u, TeamParkourLevelPlayInfo.Parser);

	private readonly RepeatedField<TeamParkourLevelPlayInfo> teamParkourLevelPlayInfos_ = new RepeatedField<TeamParkourLevelPlayInfo>();

	public const int ActivityTaskDatasFieldNumber = 2;

	private ActivityTaskData activityTaskDatas_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TeamParkourLevelPlayInfo> TeamParkourLevelPlayInfos => teamParkourLevelPlayInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityTaskData ActivityTaskDatas
	{
		get
		{
			return activityTaskDatas_;
		}
		set
		{
			activityTaskDatas_ = value;
		}
	}

	public static TeamParkourLevelActivityInfo Create()
	{
		return new TeamParkourLevelActivityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamParkourLevelActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamParkourLevelActivityInfo(TeamParkourLevelActivityInfo other)
		: this()
	{
		teamParkourLevelPlayInfos_ = other.teamParkourLevelPlayInfos_.Clone();
		activityTaskDatas_ = ((other.activityTaskDatas_ != null) ? other.activityTaskDatas_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamParkourLevelActivityInfo Clone()
	{
		return new TeamParkourLevelActivityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TeamParkourLevelActivityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TeamParkourLevelActivityInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!teamParkourLevelPlayInfos_.Equals(other.teamParkourLevelPlayInfos_))
		{
			return false;
		}
		if (!object.Equals(ActivityTaskDatas, other.ActivityTaskDatas))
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
		num ^= ((object)teamParkourLevelPlayInfos_).GetHashCode();
		if (activityTaskDatas_ != null)
		{
			num ^= ActivityTaskDatas.GetHashCode();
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
		teamParkourLevelPlayInfos_.WriteTo(ref output, _repeated_teamParkourLevelPlayInfos_codec);
		if (activityTaskDatas_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)ActivityTaskDatas);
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
		num += teamParkourLevelPlayInfos_.CalculateSize(_repeated_teamParkourLevelPlayInfos_codec);
		if (activityTaskDatas_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActivityTaskDatas);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TeamParkourLevelActivityInfo other)
	{
		if (other == null)
		{
			return;
		}
		teamParkourLevelPlayInfos_.Add((IEnumerable<TeamParkourLevelPlayInfo>)other.teamParkourLevelPlayInfos_);
		if (other.activityTaskDatas_ != null)
		{
			if (activityTaskDatas_ == null)
			{
				ActivityTaskDatas = new ActivityTaskData();
			}
			ActivityTaskDatas.MergeFrom(other.ActivityTaskDatas);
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
				teamParkourLevelPlayInfos_.AddEntriesFrom(ref input, _repeated_teamParkourLevelPlayInfos_codec);
				break;
			case 18u:
				if (activityTaskDatas_ == null)
				{
					ActivityTaskDatas = new ActivityTaskData();
				}
				input.ReadMessage((IMessage)(object)ActivityTaskDatas);
				break;
			}
		}
	}
}
