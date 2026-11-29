using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class QuestReviewLineInfo : IMessage<QuestReviewLineInfo>, IMessage, IEquatable<QuestReviewLineInfo>, IDeepCloneable<QuestReviewLineInfo>, IBufferMessage
{
	private static readonly MessageParser<QuestReviewLineInfo> _parser = new MessageParser<QuestReviewLineInfo>((Func<QuestReviewLineInfo>)(() => new QuestReviewLineInfo()));

	private UnknownFieldSet _unknownFields;

	public const int LineIdFieldNumber = 1;

	private int lineId_;

	public const int ShowConditionFieldNumber = 2;

	private bool showCondition_;

	public const int DestroyConditionFieldNumber = 3;

	private bool destroyCondition_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<QuestReviewLineInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LineId
	{
		get
		{
			return lineId_;
		}
		set
		{
			lineId_ = value;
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
	public bool DestroyCondition
	{
		get
		{
			return destroyCondition_;
		}
		set
		{
			destroyCondition_ = value;
		}
	}

	public static QuestReviewLineInfo Create()
	{
		return new QuestReviewLineInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestReviewLineInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestReviewLineInfo(QuestReviewLineInfo other)
		: this()
	{
		lineId_ = other.lineId_;
		showCondition_ = other.showCondition_;
		destroyCondition_ = other.destroyCondition_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestReviewLineInfo Clone()
	{
		return new QuestReviewLineInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as QuestReviewLineInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(QuestReviewLineInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LineId != other.LineId)
		{
			return false;
		}
		if (ShowCondition != other.ShowCondition)
		{
			return false;
		}
		if (DestroyCondition != other.DestroyCondition)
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
		if (LineId != 0)
		{
			num ^= LineId.GetHashCode();
		}
		if (ShowCondition)
		{
			num ^= ShowCondition.GetHashCode();
		}
		if (DestroyCondition)
		{
			num ^= DestroyCondition.GetHashCode();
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
		if (LineId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LineId);
		}
		if (ShowCondition)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(ShowCondition);
		}
		if (DestroyCondition)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(DestroyCondition);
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
		if (LineId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LineId);
		}
		if (ShowCondition)
		{
			num += 2;
		}
		if (DestroyCondition)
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
	public void MergeFrom(QuestReviewLineInfo other)
	{
		if (other != null)
		{
			if (other.LineId != 0)
			{
				LineId = other.LineId;
			}
			if (other.ShowCondition)
			{
				ShowCondition = other.ShowCondition;
			}
			if (other.DestroyCondition)
			{
				DestroyCondition = other.DestroyCondition;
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
				LineId = input.ReadInt32();
				break;
			case 16u:
				ShowCondition = input.ReadBool();
				break;
			case 24u:
				DestroyCondition = input.ReadBool();
				break;
			}
		}
	}
}
