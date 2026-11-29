using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SceneStepConditionProgress : IMessage<SceneStepConditionProgress>, IMessage, IEquatable<SceneStepConditionProgress>, IDeepCloneable<SceneStepConditionProgress>, IBufferMessage
{
	private static readonly MessageParser<SceneStepConditionProgress> _parser = new MessageParser<SceneStepConditionProgress>((Func<SceneStepConditionProgress>)(() => new SceneStepConditionProgress()));

	private UnknownFieldSet _unknownFields;

	public const int ConditionIdFieldNumber = 1;

	private int conditionId_;

	public const int ProgressNumFieldNumber = 2;

	private int progressNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SceneStepConditionProgress> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConditionId
	{
		get
		{
			return conditionId_;
		}
		set
		{
			conditionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ProgressNum
	{
		get
		{
			return progressNum_;
		}
		set
		{
			progressNum_ = value;
		}
	}

	public static SceneStepConditionProgress Create()
	{
		return new SceneStepConditionProgress();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneStepConditionProgress()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneStepConditionProgress(SceneStepConditionProgress other)
		: this()
	{
		conditionId_ = other.conditionId_;
		progressNum_ = other.progressNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneStepConditionProgress Clone()
	{
		return new SceneStepConditionProgress(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneStepConditionProgress);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneStepConditionProgress other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ConditionId != other.ConditionId)
		{
			return false;
		}
		if (ProgressNum != other.ProgressNum)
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
		if (ConditionId != 0)
		{
			num ^= ConditionId.GetHashCode();
		}
		if (ProgressNum != 0)
		{
			num ^= ProgressNum.GetHashCode();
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
		if (ConditionId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ConditionId);
		}
		if (ProgressNum != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ProgressNum);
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
		if (ConditionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConditionId);
		}
		if (ProgressNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ProgressNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneStepConditionProgress other)
	{
		if (other != null)
		{
			if (other.ConditionId != 0)
			{
				ConditionId = other.ConditionId;
			}
			if (other.ProgressNum != 0)
			{
				ProgressNum = other.ProgressNum;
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
				ConditionId = input.ReadInt32();
				break;
			case 16u:
				ProgressNum = input.ReadInt32();
				break;
			}
		}
	}
}
