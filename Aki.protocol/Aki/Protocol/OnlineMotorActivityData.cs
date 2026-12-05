using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class OnlineMotorActivityData : IMessage<OnlineMotorActivityData>, IMessage, IEquatable<OnlineMotorActivityData>, IDeepCloneable<OnlineMotorActivityData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int OnlineMotorLevelInfosFieldNumber = 1;

	private static readonly FieldCodec<OnlineMotorLevelInfo> _repeated_onlineMotorLevelInfos_codec = FieldCodec.ForMessage<OnlineMotorLevelInfo>(10u, OnlineMotorLevelInfo.Parser);

	private readonly RepeatedField<OnlineMotorLevelInfo> onlineMotorLevelInfos_ = new RepeatedField<OnlineMotorLevelInfo>();

	public const int LevelTasksFieldNumber = 2;

	private static readonly FieldCodec<OnlineMotorTask> _repeated_levelTasks_codec = FieldCodec.ForMessage<OnlineMotorTask>(18u, OnlineMotorTask.Parser);

	private readonly RepeatedField<OnlineMotorTask> levelTasks_ = new RepeatedField<OnlineMotorTask>();

	public const int GlobalTasksFieldNumber = 3;

	private static readonly FieldCodec<OnlineMotorTask> _repeated_globalTasks_codec = FieldCodec.ForMessage<OnlineMotorTask>(26u, OnlineMotorTask.Parser);

	private readonly RepeatedField<OnlineMotorTask> globalTasks_ = new RepeatedField<OnlineMotorTask>();

	public const int UnLocksFieldNumber = 4;

	private static readonly FieldCodec<OnlineMotorLevelUnLockTime> _repeated_unLocks_codec = FieldCodec.ForMessage<OnlineMotorLevelUnLockTime>(34u, OnlineMotorLevelUnLockTime.Parser);

	private readonly RepeatedField<OnlineMotorLevelUnLockTime> unLocks_ = new RepeatedField<OnlineMotorLevelUnLockTime>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OnlineMotorLevelInfo> OnlineMotorLevelInfos => onlineMotorLevelInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OnlineMotorTask> LevelTasks => levelTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OnlineMotorTask> GlobalTasks => globalTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OnlineMotorLevelUnLockTime> UnLocks => unLocks_;

	public static OnlineMotorActivityData Create()
	{
		return new OnlineMotorActivityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnlineMotorActivityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnlineMotorActivityData(OnlineMotorActivityData other)
		: this()
	{
		onlineMotorLevelInfos_ = other.onlineMotorLevelInfos_.Clone();
		levelTasks_ = other.levelTasks_.Clone();
		globalTasks_ = other.globalTasks_.Clone();
		unLocks_ = other.unLocks_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnlineMotorActivityData Clone()
	{
		return new OnlineMotorActivityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OnlineMotorActivityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OnlineMotorActivityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!onlineMotorLevelInfos_.Equals(other.onlineMotorLevelInfos_))
		{
			return false;
		}
		if (!levelTasks_.Equals(other.levelTasks_))
		{
			return false;
		}
		if (!globalTasks_.Equals(other.globalTasks_))
		{
			return false;
		}
		if (!unLocks_.Equals(other.unLocks_))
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
		num ^= ((object)onlineMotorLevelInfos_).GetHashCode();
		num ^= ((object)levelTasks_).GetHashCode();
		num ^= ((object)globalTasks_).GetHashCode();
		num ^= ((object)unLocks_).GetHashCode();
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
		onlineMotorLevelInfos_.WriteTo(ref output, _repeated_onlineMotorLevelInfos_codec);
		levelTasks_.WriteTo(ref output, _repeated_levelTasks_codec);
		globalTasks_.WriteTo(ref output, _repeated_globalTasks_codec);
		unLocks_.WriteTo(ref output, _repeated_unLocks_codec);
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
		num += onlineMotorLevelInfos_.CalculateSize(_repeated_onlineMotorLevelInfos_codec);
		num += levelTasks_.CalculateSize(_repeated_levelTasks_codec);
		num += globalTasks_.CalculateSize(_repeated_globalTasks_codec);
		num += unLocks_.CalculateSize(_repeated_unLocks_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OnlineMotorActivityData other)
	{
		if (other != null)
		{
			onlineMotorLevelInfos_.Add((IEnumerable<OnlineMotorLevelInfo>)other.onlineMotorLevelInfos_);
			levelTasks_.Add((IEnumerable<OnlineMotorTask>)other.levelTasks_);
			globalTasks_.Add((IEnumerable<OnlineMotorTask>)other.globalTasks_);
			unLocks_.Add((IEnumerable<OnlineMotorLevelUnLockTime>)other.unLocks_);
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
				onlineMotorLevelInfos_.AddEntriesFrom(ref input, _repeated_onlineMotorLevelInfos_codec);
				break;
			case 18u:
				levelTasks_.AddEntriesFrom(ref input, _repeated_levelTasks_codec);
				break;
			case 26u:
				globalTasks_.AddEntriesFrom(ref input, _repeated_globalTasks_codec);
				break;
			case 34u:
				unLocks_.AddEntriesFrom(ref input, _repeated_unLocks_codec);
				break;
			}
		}
	}
}
