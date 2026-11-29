using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class KurotatoActivityData : IMessage<KurotatoActivityData>, IMessage, IEquatable<KurotatoActivityData>, IDeepCloneable<KurotatoActivityData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int KurotatoLevelInfosFieldNumber = 1;

	private static readonly FieldCodec<KurotatoLevelInfo> _repeated_kurotatoLevelInfos_codec = FieldCodec.ForMessage<KurotatoLevelInfo>(10u, KurotatoLevelInfo.Parser);

	private readonly RepeatedField<KurotatoLevelInfo> kurotatoLevelInfos_ = new RepeatedField<KurotatoLevelInfo>();

	public const int KurotatoRoleInfosFieldNumber = 2;

	private static readonly FieldCodec<KurotatoRoleInfo> _repeated_kurotatoRoleInfos_codec = FieldCodec.ForMessage<KurotatoRoleInfo>(18u, KurotatoRoleInfo.Parser);

	private readonly RepeatedField<KurotatoRoleInfo> kurotatoRoleInfos_ = new RepeatedField<KurotatoRoleInfo>();

	public const int UnlockWeaponsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_unlockWeapons_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> unlockWeapons_ = new RepeatedField<int>();

	public const int UnlockItemsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_unlockItems_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> unlockItems_ = new RepeatedField<int>();

	public const int ScoreTasksFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_scoreTasks_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> scoreTasks_ = new RepeatedField<int>();

	public const int ResTasksFieldNumber = 6;

	private static readonly FieldCodec<ConditionTask> _repeated_resTasks_codec = FieldCodec.ForMessage<ConditionTask>(50u, ConditionTask.Parser);

	private readonly RepeatedField<ConditionTask> resTasks_ = new RepeatedField<ConditionTask>();

	public const int LimitTasksFieldNumber = 7;

	private static readonly FieldCodec<ConditionTask> _repeated_limitTasks_codec = FieldCodec.ForMessage<ConditionTask>(58u, ConditionTask.Parser);

	private readonly RepeatedField<ConditionTask> limitTasks_ = new RepeatedField<ConditionTask>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<KurotatoLevelInfo> KurotatoLevelInfos => kurotatoLevelInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<KurotatoRoleInfo> KurotatoRoleInfos => kurotatoRoleInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockWeapons => unlockWeapons_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockItems => unlockItems_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ScoreTasks => scoreTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConditionTask> ResTasks => resTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConditionTask> LimitTasks => limitTasks_;

	public static KurotatoActivityData Create()
	{
		return new KurotatoActivityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoActivityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoActivityData(KurotatoActivityData other)
		: this()
	{
		kurotatoLevelInfos_ = other.kurotatoLevelInfos_.Clone();
		kurotatoRoleInfos_ = other.kurotatoRoleInfos_.Clone();
		unlockWeapons_ = other.unlockWeapons_.Clone();
		unlockItems_ = other.unlockItems_.Clone();
		scoreTasks_ = other.scoreTasks_.Clone();
		resTasks_ = other.resTasks_.Clone();
		limitTasks_ = other.limitTasks_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoActivityData Clone()
	{
		return new KurotatoActivityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KurotatoActivityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KurotatoActivityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!kurotatoLevelInfos_.Equals(other.kurotatoLevelInfos_))
		{
			return false;
		}
		if (!kurotatoRoleInfos_.Equals(other.kurotatoRoleInfos_))
		{
			return false;
		}
		if (!unlockWeapons_.Equals(other.unlockWeapons_))
		{
			return false;
		}
		if (!unlockItems_.Equals(other.unlockItems_))
		{
			return false;
		}
		if (!scoreTasks_.Equals(other.scoreTasks_))
		{
			return false;
		}
		if (!resTasks_.Equals(other.resTasks_))
		{
			return false;
		}
		if (!limitTasks_.Equals(other.limitTasks_))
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
		num ^= ((object)kurotatoLevelInfos_).GetHashCode();
		num ^= ((object)kurotatoRoleInfos_).GetHashCode();
		num ^= ((object)unlockWeapons_).GetHashCode();
		num ^= ((object)unlockItems_).GetHashCode();
		num ^= ((object)scoreTasks_).GetHashCode();
		num ^= ((object)resTasks_).GetHashCode();
		num ^= ((object)limitTasks_).GetHashCode();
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
		kurotatoLevelInfos_.WriteTo(ref output, _repeated_kurotatoLevelInfos_codec);
		kurotatoRoleInfos_.WriteTo(ref output, _repeated_kurotatoRoleInfos_codec);
		unlockWeapons_.WriteTo(ref output, _repeated_unlockWeapons_codec);
		unlockItems_.WriteTo(ref output, _repeated_unlockItems_codec);
		scoreTasks_.WriteTo(ref output, _repeated_scoreTasks_codec);
		resTasks_.WriteTo(ref output, _repeated_resTasks_codec);
		limitTasks_.WriteTo(ref output, _repeated_limitTasks_codec);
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
		num += kurotatoLevelInfos_.CalculateSize(_repeated_kurotatoLevelInfos_codec);
		num += kurotatoRoleInfos_.CalculateSize(_repeated_kurotatoRoleInfos_codec);
		num += unlockWeapons_.CalculateSize(_repeated_unlockWeapons_codec);
		num += unlockItems_.CalculateSize(_repeated_unlockItems_codec);
		num += scoreTasks_.CalculateSize(_repeated_scoreTasks_codec);
		num += resTasks_.CalculateSize(_repeated_resTasks_codec);
		num += limitTasks_.CalculateSize(_repeated_limitTasks_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KurotatoActivityData other)
	{
		if (other != null)
		{
			kurotatoLevelInfos_.Add((IEnumerable<KurotatoLevelInfo>)other.kurotatoLevelInfos_);
			kurotatoRoleInfos_.Add((IEnumerable<KurotatoRoleInfo>)other.kurotatoRoleInfos_);
			unlockWeapons_.Add((IEnumerable<int>)other.unlockWeapons_);
			unlockItems_.Add((IEnumerable<int>)other.unlockItems_);
			scoreTasks_.Add((IEnumerable<int>)other.scoreTasks_);
			resTasks_.Add((IEnumerable<ConditionTask>)other.resTasks_);
			limitTasks_.Add((IEnumerable<ConditionTask>)other.limitTasks_);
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
				kurotatoLevelInfos_.AddEntriesFrom(ref input, _repeated_kurotatoLevelInfos_codec);
				break;
			case 18u:
				kurotatoRoleInfos_.AddEntriesFrom(ref input, _repeated_kurotatoRoleInfos_codec);
				break;
			case 24u:
			case 26u:
				unlockWeapons_.AddEntriesFrom(ref input, _repeated_unlockWeapons_codec);
				break;
			case 32u:
			case 34u:
				unlockItems_.AddEntriesFrom(ref input, _repeated_unlockItems_codec);
				break;
			case 40u:
			case 42u:
				scoreTasks_.AddEntriesFrom(ref input, _repeated_scoreTasks_codec);
				break;
			case 50u:
				resTasks_.AddEntriesFrom(ref input, _repeated_resTasks_codec);
				break;
			case 58u:
				limitTasks_.AddEntriesFrom(ref input, _repeated_limitTasks_codec);
				break;
			}
		}
	}
}
