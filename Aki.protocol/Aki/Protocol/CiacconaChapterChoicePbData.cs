using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CiacconaChapterChoicePbData : IMessage<CiacconaChapterChoicePbData>, IMessage, IEquatable<CiacconaChapterChoicePbData>, IDeepCloneable<CiacconaChapterChoicePbData>, IBufferMessage
{
	private static readonly MessageParser<CiacconaChapterChoicePbData> _parser = new MessageParser<CiacconaChapterChoicePbData>((Func<CiacconaChapterChoicePbData>)(() => new CiacconaChapterChoicePbData()));

	private UnknownFieldSet _unknownFields;

	public const int ChoiceIdFieldNumber = 1;

	private int choiceId_;

	public const int InspirationUnlockFieldNumber = 2;

	private bool inspirationUnlock_;

	public const int ConditionUnlockFieldNumber = 3;

	private bool conditionUnlock_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CiacconaChapterChoicePbData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChoiceId
	{
		get
		{
			return choiceId_;
		}
		set
		{
			choiceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool InspirationUnlock
	{
		get
		{
			return inspirationUnlock_;
		}
		set
		{
			inspirationUnlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ConditionUnlock
	{
		get
		{
			return conditionUnlock_;
		}
		set
		{
			conditionUnlock_ = value;
		}
	}

	public static CiacconaChapterChoicePbData Create()
	{
		return new CiacconaChapterChoicePbData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CiacconaChapterChoicePbData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CiacconaChapterChoicePbData(CiacconaChapterChoicePbData other)
		: this()
	{
		choiceId_ = other.choiceId_;
		inspirationUnlock_ = other.inspirationUnlock_;
		conditionUnlock_ = other.conditionUnlock_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CiacconaChapterChoicePbData Clone()
	{
		return new CiacconaChapterChoicePbData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CiacconaChapterChoicePbData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CiacconaChapterChoicePbData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ChoiceId != other.ChoiceId)
		{
			return false;
		}
		if (InspirationUnlock != other.InspirationUnlock)
		{
			return false;
		}
		if (ConditionUnlock != other.ConditionUnlock)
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
		if (ChoiceId != 0)
		{
			num ^= ChoiceId.GetHashCode();
		}
		if (InspirationUnlock)
		{
			num ^= InspirationUnlock.GetHashCode();
		}
		if (ConditionUnlock)
		{
			num ^= ConditionUnlock.GetHashCode();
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
		if (ChoiceId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ChoiceId);
		}
		if (InspirationUnlock)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(InspirationUnlock);
		}
		if (ConditionUnlock)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(ConditionUnlock);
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
		if (ChoiceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChoiceId);
		}
		if (InspirationUnlock)
		{
			num += 2;
		}
		if (ConditionUnlock)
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
	public void MergeFrom(CiacconaChapterChoicePbData other)
	{
		if (other != null)
		{
			if (other.ChoiceId != 0)
			{
				ChoiceId = other.ChoiceId;
			}
			if (other.InspirationUnlock)
			{
				InspirationUnlock = other.InspirationUnlock;
			}
			if (other.ConditionUnlock)
			{
				ConditionUnlock = other.ConditionUnlock;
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
				ChoiceId = input.ReadInt32();
				break;
			case 16u:
				InspirationUnlock = input.ReadBool();
				break;
			case 24u:
				ConditionUnlock = input.ReadBool();
				break;
			}
		}
	}
}
