using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class QuestReviewEntryInfo : IMessage<QuestReviewEntryInfo>, IMessage, IEquatable<QuestReviewEntryInfo>, IDeepCloneable<QuestReviewEntryInfo>, IBufferMessage
{
	private static readonly MessageParser<QuestReviewEntryInfo> _parser = new MessageParser<QuestReviewEntryInfo>((Func<QuestReviewEntryInfo>)(() => new QuestReviewEntryInfo()));

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int entryId_;

	public const int ShowConditionFieldNumber = 2;

	private bool showCondition_;

	public const int HideConditionFieldNumber = 3;

	private bool hideCondition_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<QuestReviewEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EntryId
	{
		get
		{
			return entryId_;
		}
		set
		{
			entryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ShowCondition
	{
		get
		{
			return showCondition_;
		}
		set
		{
			showCondition_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HideCondition
	{
		get
		{
			return hideCondition_;
		}
		set
		{
			hideCondition_ = value;
		}
	}

	public static QuestReviewEntryInfo Create()
	{
		return new QuestReviewEntryInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestReviewEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestReviewEntryInfo(QuestReviewEntryInfo other)
		: this()
	{
		entryId_ = other.entryId_;
		showCondition_ = other.showCondition_;
		hideCondition_ = other.hideCondition_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestReviewEntryInfo Clone()
	{
		return new QuestReviewEntryInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as QuestReviewEntryInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(QuestReviewEntryInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntryId != other.EntryId)
		{
			return false;
		}
		if (ShowCondition != other.ShowCondition)
		{
			return false;
		}
		if (HideCondition != other.HideCondition)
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
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (ShowCondition)
		{
			num ^= ShowCondition.GetHashCode();
		}
		if (HideCondition)
		{
			num ^= HideCondition.GetHashCode();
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
		if (EntryId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(EntryId);
		}
		if (ShowCondition)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(ShowCondition);
		}
		if (HideCondition)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(HideCondition);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (ShowCondition)
		{
			num += 2;
		}
		if (HideCondition)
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
	public void MergeFrom(QuestReviewEntryInfo other)
	{
		if (other != null)
		{
			if (other.EntryId != 0)
			{
				EntryId = other.EntryId;
			}
			if (other.ShowCondition)
			{
				ShowCondition = other.ShowCondition;
			}
			if (other.HideCondition)
			{
				HideCondition = other.HideCondition;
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
				EntryId = input.ReadInt32();
				break;
			case 16u:
				ShowCondition = input.ReadBool();
				break;
			case 24u:
				HideCondition = input.ReadBool();
				break;
			}
		}
	}
}
