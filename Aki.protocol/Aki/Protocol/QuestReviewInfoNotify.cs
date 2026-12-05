using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.QuestReviewInfoNotify)]
public sealed class QuestReviewInfoNotify : IMessage<QuestReviewInfoNotify>, IMessage, IEquatable<QuestReviewInfoNotify>, IDeepCloneable<QuestReviewInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int NodeInfosFieldNumber = 14;

	private static readonly FieldCodec<QuestReviewNodeInfo> _repeated_nodeInfos_codec = FieldCodec.ForMessage<QuestReviewNodeInfo>(114u, QuestReviewNodeInfo.Parser);

	private readonly RepeatedField<QuestReviewNodeInfo> nodeInfos_ = new RepeatedField<QuestReviewNodeInfo>();

	public const int LineInfosFieldNumber = 15;

	private static readonly FieldCodec<QuestReviewLineInfo> _repeated_lineInfos_codec = FieldCodec.ForMessage<QuestReviewLineInfo>(122u, QuestReviewLineInfo.Parser);

	private readonly RepeatedField<QuestReviewLineInfo> lineInfos_ = new RepeatedField<QuestReviewLineInfo>();

	public const int TabInfosFieldNumber = 2;

	private static readonly FieldCodec<QuestReviewTabInfo> _repeated_tabInfos_codec = FieldCodec.ForMessage<QuestReviewTabInfo>(18u, QuestReviewTabInfo.Parser);

	private readonly RepeatedField<QuestReviewTabInfo> tabInfos_ = new RepeatedField<QuestReviewTabInfo>();

	public const int EntryInfosFieldNumber = 1;

	private static readonly FieldCodec<QuestReviewEntryInfo> _repeated_entryInfos_codec = FieldCodec.ForMessage<QuestReviewEntryInfo>(10u, QuestReviewEntryInfo.Parser);

	private readonly RepeatedField<QuestReviewEntryInfo> entryInfos_ = new RepeatedField<QuestReviewEntryInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<QuestReviewNodeInfo> NodeInfos => nodeInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<QuestReviewLineInfo> LineInfos => lineInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<QuestReviewTabInfo> TabInfos => tabInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<QuestReviewEntryInfo> EntryInfos => entryInfos_;

	public static QuestReviewInfoNotify Create()
	{
		return new QuestReviewInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestReviewInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestReviewInfoNotify(QuestReviewInfoNotify other)
		: this()
	{
		nodeInfos_ = other.nodeInfos_.Clone();
		lineInfos_ = other.lineInfos_.Clone();
		tabInfos_ = other.tabInfos_.Clone();
		entryInfos_ = other.entryInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestReviewInfoNotify Clone()
	{
		return new QuestReviewInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as QuestReviewInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(QuestReviewInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!nodeInfos_.Equals(other.nodeInfos_))
		{
			return false;
		}
		if (!lineInfos_.Equals(other.lineInfos_))
		{
			return false;
		}
		if (!tabInfos_.Equals(other.tabInfos_))
		{
			return false;
		}
		if (!entryInfos_.Equals(other.entryInfos_))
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
		num ^= ((object)nodeInfos_).GetHashCode();
		num ^= ((object)lineInfos_).GetHashCode();
		num ^= ((object)tabInfos_).GetHashCode();
		num ^= ((object)entryInfos_).GetHashCode();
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
		entryInfos_.WriteTo(ref output, _repeated_entryInfos_codec);
		tabInfos_.WriteTo(ref output, _repeated_tabInfos_codec);
		nodeInfos_.WriteTo(ref output, _repeated_nodeInfos_codec);
		lineInfos_.WriteTo(ref output, _repeated_lineInfos_codec);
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
		num += nodeInfos_.CalculateSize(_repeated_nodeInfos_codec);
		num += lineInfos_.CalculateSize(_repeated_lineInfos_codec);
		num += tabInfos_.CalculateSize(_repeated_tabInfos_codec);
		num += entryInfos_.CalculateSize(_repeated_entryInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(QuestReviewInfoNotify other)
	{
		if (other != null)
		{
			nodeInfos_.Add((IEnumerable<QuestReviewNodeInfo>)other.nodeInfos_);
			lineInfos_.Add((IEnumerable<QuestReviewLineInfo>)other.lineInfos_);
			tabInfos_.Add((IEnumerable<QuestReviewTabInfo>)other.tabInfos_);
			entryInfos_.Add((IEnumerable<QuestReviewEntryInfo>)other.entryInfos_);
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
				entryInfos_.AddEntriesFrom(ref input, _repeated_entryInfos_codec);
				break;
			case 18u:
				tabInfos_.AddEntriesFrom(ref input, _repeated_tabInfos_codec);
				break;
			case 114u:
				nodeInfos_.AddEntriesFrom(ref input, _repeated_nodeInfos_codec);
				break;
			case 122u:
				lineInfos_.AddEntriesFrom(ref input, _repeated_lineInfos_codec);
				break;
			}
		}
	}
}
