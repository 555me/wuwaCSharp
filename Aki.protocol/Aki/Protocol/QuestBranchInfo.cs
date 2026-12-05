using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class QuestBranchInfo : IMessage<QuestBranchInfo>, IMessage, IEquatable<QuestBranchInfo>, IDeepCloneable<QuestBranchInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int QuestBranchInfosFieldNumber = 1;

	private static readonly FieldCodec<OneQuestBranchPageInfo> _repeated_questBranchInfos_codec = FieldCodec.ForMessage<OneQuestBranchPageInfo>(10u, OneQuestBranchPageInfo.Parser);

	private readonly RepeatedField<OneQuestBranchPageInfo> questBranchInfos_ = new RepeatedField<OneQuestBranchPageInfo>();

	public const int UnlockTimePointsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_unlockTimePoints_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> unlockTimePoints_ = new RepeatedField<int>();

	public const int UnlockBranchComponentsGroupFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_unlockBranchComponentsGroup_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> unlockBranchComponentsGroup_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OneQuestBranchPageInfo> QuestBranchInfos => questBranchInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockTimePoints => unlockTimePoints_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockBranchComponentsGroup => unlockBranchComponentsGroup_;

	public static QuestBranchInfo Create()
	{
		return new QuestBranchInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestBranchInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestBranchInfo(QuestBranchInfo other)
		: this()
	{
		questBranchInfos_ = other.questBranchInfos_.Clone();
		unlockTimePoints_ = other.unlockTimePoints_.Clone();
		unlockBranchComponentsGroup_ = other.unlockBranchComponentsGroup_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestBranchInfo Clone()
	{
		return new QuestBranchInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as QuestBranchInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(QuestBranchInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!questBranchInfos_.Equals(other.questBranchInfos_))
		{
			return false;
		}
		if (!unlockTimePoints_.Equals(other.unlockTimePoints_))
		{
			return false;
		}
		if (!unlockBranchComponentsGroup_.Equals(other.unlockBranchComponentsGroup_))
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
		num ^= ((object)questBranchInfos_).GetHashCode();
		num ^= ((object)unlockTimePoints_).GetHashCode();
		num ^= ((object)unlockBranchComponentsGroup_).GetHashCode();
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
		questBranchInfos_.WriteTo(ref output, _repeated_questBranchInfos_codec);
		unlockTimePoints_.WriteTo(ref output, _repeated_unlockTimePoints_codec);
		unlockBranchComponentsGroup_.WriteTo(ref output, _repeated_unlockBranchComponentsGroup_codec);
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
		num += questBranchInfos_.CalculateSize(_repeated_questBranchInfos_codec);
		num += unlockTimePoints_.CalculateSize(_repeated_unlockTimePoints_codec);
		num += unlockBranchComponentsGroup_.CalculateSize(_repeated_unlockBranchComponentsGroup_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(QuestBranchInfo other)
	{
		if (other != null)
		{
			questBranchInfos_.Add((IEnumerable<OneQuestBranchPageInfo>)other.questBranchInfos_);
			unlockTimePoints_.Add((IEnumerable<int>)other.unlockTimePoints_);
			unlockBranchComponentsGroup_.Add((IEnumerable<int>)other.unlockBranchComponentsGroup_);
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
				questBranchInfos_.AddEntriesFrom(ref input, _repeated_questBranchInfos_codec);
				break;
			case 16u:
			case 18u:
				unlockTimePoints_.AddEntriesFrom(ref input, _repeated_unlockTimePoints_codec);
				break;
			case 24u:
			case 26u:
				unlockBranchComponentsGroup_.AddEntriesFrom(ref input, _repeated_unlockBranchComponentsGroup_codec);
				break;
			}
		}
	}
}
