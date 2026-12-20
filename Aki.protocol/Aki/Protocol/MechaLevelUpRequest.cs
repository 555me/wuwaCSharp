using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MechaLevelUpRequest)]
public sealed class MechaLevelUpRequest : IMessage<MechaLevelUpRequest>, IMessage, IEquatable<MechaLevelUpRequest>, IDeepCloneable<MechaLevelUpRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ModelIdFieldNumber = 12;

	private int modelId_;

	public const int TargetLevelFieldNumber = 1;

	private int targetLevel_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ModelId
	{
		get
		{
			return modelId_;
		}
		set
		{
			modelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetLevel
	{
		get
		{
			return targetLevel_;
		}
		set
		{
			targetLevel_ = value;
		}
	}

	public static MechaLevelUpRequest Create()
	{
		return new MechaLevelUpRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaLevelUpRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaLevelUpRequest(MechaLevelUpRequest other)
		: this()
	{
		modelId_ = other.modelId_;
		targetLevel_ = other.targetLevel_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaLevelUpRequest Clone()
	{
		return new MechaLevelUpRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MechaLevelUpRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MechaLevelUpRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ModelId != other.ModelId)
		{
			return false;
		}
		if (TargetLevel != other.TargetLevel)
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
		if (ModelId != 0)
		{
			num ^= ModelId.GetHashCode();
		}
		if (TargetLevel != 0)
		{
			num ^= TargetLevel.GetHashCode();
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
		if (TargetLevel != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TargetLevel);
		}
		if (ModelId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(ModelId);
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
		if (ModelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModelId);
		}
		if (TargetLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MechaLevelUpRequest other)
	{
		if (other != null)
		{
			if (other.ModelId != 0)
			{
				ModelId = other.ModelId;
			}
			if (other.TargetLevel != 0)
			{
				TargetLevel = other.TargetLevel;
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
				TargetLevel = input.ReadInt32();
				break;
			case 96u:
				ModelId = input.ReadInt32();
				break;
			}
		}
	}
}
