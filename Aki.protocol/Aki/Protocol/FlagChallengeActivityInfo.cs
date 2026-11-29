using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FlagChallengeActivityInfo : IMessage<FlagChallengeActivityInfo>, IMessage, IEquatable<FlagChallengeActivityInfo>, IDeepCloneable<FlagChallengeActivityInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ConditionTasksFieldNumber = 1;

	private static readonly FieldCodec<ConditionTask> _repeated_conditionTasks_codec = FieldCodec.ForMessage<ConditionTask>(10u, ConditionTask.Parser);

	private readonly RepeatedField<ConditionTask> conditionTasks_ = new RepeatedField<ConditionTask>();

	public const int FlagChallengeLevelInfosFieldNumber = 2;

	private static readonly FieldCodec<FlagChallengeLevelInfo> _repeated_flagChallengeLevelInfos_codec = FieldCodec.ForMessage<FlagChallengeLevelInfo>(18u, FlagChallengeLevelInfo.Parser);

	private readonly RepeatedField<FlagChallengeLevelInfo> flagChallengeLevelInfos_ = new RepeatedField<FlagChallengeLevelInfo>();

	public const int FlagStrongholdInfosFieldNumber = 3;

	private static readonly FieldCodec<FlagStrongholdInfo> _repeated_flagStrongholdInfos_codec = FieldCodec.ForMessage<FlagStrongholdInfo>(26u, FlagStrongholdInfo.Parser);

	private readonly RepeatedField<FlagStrongholdInfo> flagStrongholdInfos_ = new RepeatedField<FlagStrongholdInfo>();

	public const int FlagChallengeRoleLevelInfoFieldNumber = 4;

	private FlagChallengeRoleLevelInfo flagChallengeRoleLevelInfo_;

	public const int UnlockTeleporterIdFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_unlockTeleporterId_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> unlockTeleporterId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConditionTask> ConditionTasks => conditionTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FlagChallengeLevelInfo> FlagChallengeLevelInfos => flagChallengeLevelInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FlagStrongholdInfo> FlagStrongholdInfos => flagStrongholdInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagChallengeRoleLevelInfo FlagChallengeRoleLevelInfo
	{
		get
		{
			return flagChallengeRoleLevelInfo_;
		}
		set
		{
			flagChallengeRoleLevelInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockTeleporterId => unlockTeleporterId_;

	public static FlagChallengeActivityInfo Create()
	{
		return new FlagChallengeActivityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagChallengeActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagChallengeActivityInfo(FlagChallengeActivityInfo other)
		: this()
	{
		conditionTasks_ = other.conditionTasks_.Clone();
		flagChallengeLevelInfos_ = other.flagChallengeLevelInfos_.Clone();
		flagStrongholdInfos_ = other.flagStrongholdInfos_.Clone();
		flagChallengeRoleLevelInfo_ = ((other.flagChallengeRoleLevelInfo_ != null) ? other.flagChallengeRoleLevelInfo_.Clone() : null);
		unlockTeleporterId_ = other.unlockTeleporterId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagChallengeActivityInfo Clone()
	{
		return new FlagChallengeActivityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FlagChallengeActivityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FlagChallengeActivityInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!conditionTasks_.Equals(other.conditionTasks_))
		{
			return false;
		}
		if (!flagChallengeLevelInfos_.Equals(other.flagChallengeLevelInfos_))
		{
			return false;
		}
		if (!flagStrongholdInfos_.Equals(other.flagStrongholdInfos_))
		{
			return false;
		}
		if (!object.Equals(FlagChallengeRoleLevelInfo, other.FlagChallengeRoleLevelInfo))
		{
			return false;
		}
		if (!unlockTeleporterId_.Equals(other.unlockTeleporterId_))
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
		num ^= ((object)conditionTasks_).GetHashCode();
		num ^= ((object)flagChallengeLevelInfos_).GetHashCode();
		num ^= ((object)flagStrongholdInfos_).GetHashCode();
		if (flagChallengeRoleLevelInfo_ != null)
		{
			num ^= FlagChallengeRoleLevelInfo.GetHashCode();
		}
		num ^= ((object)unlockTeleporterId_).GetHashCode();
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
		conditionTasks_.WriteTo(ref output, _repeated_conditionTasks_codec);
		flagChallengeLevelInfos_.WriteTo(ref output, _repeated_flagChallengeLevelInfos_codec);
		flagStrongholdInfos_.WriteTo(ref output, _repeated_flagStrongholdInfos_codec);
		if (flagChallengeRoleLevelInfo_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)FlagChallengeRoleLevelInfo);
		}
		unlockTeleporterId_.WriteTo(ref output, _repeated_unlockTeleporterId_codec);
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
		num += conditionTasks_.CalculateSize(_repeated_conditionTasks_codec);
		num += flagChallengeLevelInfos_.CalculateSize(_repeated_flagChallengeLevelInfos_codec);
		num += flagStrongholdInfos_.CalculateSize(_repeated_flagStrongholdInfos_codec);
		if (flagChallengeRoleLevelInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FlagChallengeRoleLevelInfo);
		}
		num += unlockTeleporterId_.CalculateSize(_repeated_unlockTeleporterId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FlagChallengeActivityInfo other)
	{
		if (other == null)
		{
			return;
		}
		conditionTasks_.Add((IEnumerable<ConditionTask>)other.conditionTasks_);
		flagChallengeLevelInfos_.Add((IEnumerable<FlagChallengeLevelInfo>)other.flagChallengeLevelInfos_);
		flagStrongholdInfos_.Add((IEnumerable<FlagStrongholdInfo>)other.flagStrongholdInfos_);
		if (other.flagChallengeRoleLevelInfo_ != null)
		{
			if (flagChallengeRoleLevelInfo_ == null)
			{
				FlagChallengeRoleLevelInfo = new FlagChallengeRoleLevelInfo();
			}
			FlagChallengeRoleLevelInfo.MergeFrom(other.FlagChallengeRoleLevelInfo);
		}
		unlockTeleporterId_.Add((IEnumerable<int>)other.unlockTeleporterId_);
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
				conditionTasks_.AddEntriesFrom(ref input, _repeated_conditionTasks_codec);
				break;
			case 18u:
				flagChallengeLevelInfos_.AddEntriesFrom(ref input, _repeated_flagChallengeLevelInfos_codec);
				break;
			case 26u:
				flagStrongholdInfos_.AddEntriesFrom(ref input, _repeated_flagStrongholdInfos_codec);
				break;
			case 34u:
				if (flagChallengeRoleLevelInfo_ == null)
				{
					FlagChallengeRoleLevelInfo = new FlagChallengeRoleLevelInfo();
				}
				input.ReadMessage((IMessage)(object)FlagChallengeRoleLevelInfo);
				break;
			case 40u:
			case 42u:
				unlockTeleporterId_.AddEntriesFrom(ref input, _repeated_unlockTeleporterId_codec);
				break;
			}
		}
	}
}
