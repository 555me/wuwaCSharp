using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SceneStepInfoNotify)]
public sealed class SceneStepInfoNotify : IMessage<SceneStepInfoNotify>, IMessage, IEquatable<SceneStepInfoNotify>, IDeepCloneable<SceneStepInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int StepGroupIdFieldNumber = 2;

	private int stepGroupId_;

	public const int StepInfoFieldNumber = 4;

	private SceneStepInfo stepInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StepGroupId
	{
		get
		{
			return stepGroupId_;
		}
		set
		{
			stepGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneStepInfo StepInfo
	{
		get
		{
			return stepInfo_;
		}
		set
		{
			stepInfo_ = value;
		}
	}

	public static SceneStepInfoNotify Create()
	{
		return new SceneStepInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneStepInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneStepInfoNotify(SceneStepInfoNotify other)
		: this()
	{
		stepGroupId_ = other.stepGroupId_;
		stepInfo_ = ((other.stepInfo_ != null) ? other.stepInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneStepInfoNotify Clone()
	{
		return new SceneStepInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneStepInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneStepInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (StepGroupId != other.StepGroupId)
		{
			return false;
		}
		if (!object.Equals(StepInfo, other.StepInfo))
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
		if (StepGroupId != 0)
		{
			num ^= StepGroupId.GetHashCode();
		}
		if (stepInfo_ != null)
		{
			num ^= StepInfo.GetHashCode();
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
		if (StepGroupId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(StepGroupId);
		}
		if (stepInfo_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)StepInfo);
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
		if (StepGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StepGroupId);
		}
		if (stepInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)StepInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneStepInfoNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.StepGroupId != 0)
		{
			StepGroupId = other.StepGroupId;
		}
		if (other.stepInfo_ != null)
		{
			if (stepInfo_ == null)
			{
				StepInfo = new SceneStepInfo();
			}
			StepInfo.MergeFrom(other.StepInfo);
		}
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
			case 16u:
				StepGroupId = input.ReadInt32();
				break;
			case 34u:
				if (stepInfo_ == null)
				{
					StepInfo = new SceneStepInfo();
				}
				input.ReadMessage((IMessage)(object)StepInfo);
				break;
			}
		}
	}
}
