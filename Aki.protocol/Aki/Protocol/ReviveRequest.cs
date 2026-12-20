using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ReviveRequest)]
public sealed class ReviveRequest : IMessage<ReviveRequest>, IMessage, IEquatable<ReviveRequest>, IDeepCloneable<ReviveRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UseItemFieldNumber = 5;

	private bool useItem_;

	public const int CustomParamFieldNumber = 3;

	private int customParam_;

	public const int QuestIdFieldNumber = 1;

	private int questId_;

	public const int StepIdFieldNumber = 2;

	private int stepId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UseItem
	{
		get
		{
			return useItem_;
		}
		set
		{
			useItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CustomParam
	{
		get
		{
			return customParam_;
		}
		set
		{
			customParam_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int QuestId
	{
		get
		{
			return questId_;
		}
		set
		{
			questId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StepId
	{
		get
		{
			return stepId_;
		}
		set
		{
			stepId_ = value;
		}
	}

	public static ReviveRequest Create()
	{
		return new ReviveRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ReviveRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ReviveRequest(ReviveRequest other)
		: this()
	{
		useItem_ = other.useItem_;
		customParam_ = other.customParam_;
		questId_ = other.questId_;
		stepId_ = other.stepId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ReviveRequest Clone()
	{
		return new ReviveRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ReviveRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ReviveRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UseItem != other.UseItem)
		{
			return false;
		}
		if (CustomParam != other.CustomParam)
		{
			return false;
		}
		if (QuestId != other.QuestId)
		{
			return false;
		}
		if (StepId != other.StepId)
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
		if (UseItem)
		{
			num ^= UseItem.GetHashCode();
		}
		if (CustomParam != 0)
		{
			num ^= CustomParam.GetHashCode();
		}
		if (QuestId != 0)
		{
			num ^= QuestId.GetHashCode();
		}
		if (StepId != 0)
		{
			num ^= StepId.GetHashCode();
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
		if (QuestId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(QuestId);
		}
		if (StepId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(StepId);
		}
		if (CustomParam != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(CustomParam);
		}
		if (UseItem)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(UseItem);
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
		if (UseItem)
		{
			num += 2;
		}
		if (CustomParam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CustomParam);
		}
		if (QuestId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(QuestId);
		}
		if (StepId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StepId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ReviveRequest other)
	{
		if (other != null)
		{
			if (other.UseItem)
			{
				UseItem = other.UseItem;
			}
			if (other.CustomParam != 0)
			{
				CustomParam = other.CustomParam;
			}
			if (other.QuestId != 0)
			{
				QuestId = other.QuestId;
			}
			if (other.StepId != 0)
			{
				StepId = other.StepId;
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
				QuestId = input.ReadInt32();
				break;
			case 16u:
				StepId = input.ReadInt32();
				break;
			case 24u:
				CustomParam = input.ReadInt32();
				break;
			case 40u:
				UseItem = input.ReadBool();
				break;
			}
		}
	}
}
