using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class QuestReviewTabInfo : IMessage<QuestReviewTabInfo>, IMessage, IEquatable<QuestReviewTabInfo>, IDeepCloneable<QuestReviewTabInfo>, IBufferMessage
{
	private static readonly MessageParser<QuestReviewTabInfo> _parser = new MessageParser<QuestReviewTabInfo>((Func<QuestReviewTabInfo>)(() => new QuestReviewTabInfo()));

	private UnknownFieldSet _unknownFields;

	public const int TabIdFieldNumber = 1;

	private int tabId_;

	public const int UnlockConditionFieldNumber = 2;

	private bool unlockCondition_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<QuestReviewTabInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TabId
	{
		get
		{
			return tabId_;
		}
		set
		{
			tabId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UnlockCondition
	{
		get
		{
			return unlockCondition_;
		}
		set
		{
			unlockCondition_ = value;
		}
	}

	public static QuestReviewTabInfo Create()
	{
		return new QuestReviewTabInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestReviewTabInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestReviewTabInfo(QuestReviewTabInfo other)
		: this()
	{
		tabId_ = other.tabId_;
		unlockCondition_ = other.unlockCondition_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestReviewTabInfo Clone()
	{
		return new QuestReviewTabInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as QuestReviewTabInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(QuestReviewTabInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TabId != other.TabId)
		{
			return false;
		}
		if (UnlockCondition != other.UnlockCondition)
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
		if (TabId != 0)
		{
			num ^= TabId.GetHashCode();
		}
		if (UnlockCondition)
		{
			num ^= UnlockCondition.GetHashCode();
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
		if (TabId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TabId);
		}
		if (UnlockCondition)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(UnlockCondition);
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
		if (TabId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TabId);
		}
		if (UnlockCondition)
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
	public void MergeFrom(QuestReviewTabInfo other)
	{
		if (other != null)
		{
			if (other.TabId != 0)
			{
				TabId = other.TabId;
			}
			if (other.UnlockCondition)
			{
				UnlockCondition = other.UnlockCondition;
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
				TabId = input.ReadInt32();
				break;
			case 16u:
				UnlockCondition = input.ReadBool();
				break;
			}
		}
	}
}
