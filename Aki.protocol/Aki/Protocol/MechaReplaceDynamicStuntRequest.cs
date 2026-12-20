using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MechaReplaceDynamicStuntRequest)]
public sealed class MechaReplaceDynamicStuntRequest : IMessage<MechaReplaceDynamicStuntRequest>, IMessage, IEquatable<MechaReplaceDynamicStuntRequest>, IDeepCloneable<MechaReplaceDynamicStuntRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ModelIdFieldNumber = 3;

	private int modelId_;

	public const int TypeIdFieldNumber = 4;

	private int typeId_;

	public const int StuntIdFieldNumber = 8;

	private int stuntId_;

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
	public int TypeId
	{
		get
		{
			return typeId_;
		}
		set
		{
			typeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StuntId
	{
		get
		{
			return stuntId_;
		}
		set
		{
			stuntId_ = value;
		}
	}

	public static MechaReplaceDynamicStuntRequest Create()
	{
		return new MechaReplaceDynamicStuntRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaReplaceDynamicStuntRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaReplaceDynamicStuntRequest(MechaReplaceDynamicStuntRequest other)
		: this()
	{
		modelId_ = other.modelId_;
		typeId_ = other.typeId_;
		stuntId_ = other.stuntId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaReplaceDynamicStuntRequest Clone()
	{
		return new MechaReplaceDynamicStuntRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MechaReplaceDynamicStuntRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MechaReplaceDynamicStuntRequest other)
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
		if (TypeId != other.TypeId)
		{
			return false;
		}
		if (StuntId != other.StuntId)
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
		if (TypeId != 0)
		{
			num ^= TypeId.GetHashCode();
		}
		if (StuntId != 0)
		{
			num ^= StuntId.GetHashCode();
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
		if (ModelId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ModelId);
		}
		if (TypeId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(TypeId);
		}
		if (StuntId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(StuntId);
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
		if (TypeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TypeId);
		}
		if (StuntId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StuntId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MechaReplaceDynamicStuntRequest other)
	{
		if (other != null)
		{
			if (other.ModelId != 0)
			{
				ModelId = other.ModelId;
			}
			if (other.TypeId != 0)
			{
				TypeId = other.TypeId;
			}
			if (other.StuntId != 0)
			{
				StuntId = other.StuntId;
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
			case 24u:
				ModelId = input.ReadInt32();
				break;
			case 32u:
				TypeId = input.ReadInt32();
				break;
			case 64u:
				StuntId = input.ReadInt32();
				break;
			}
		}
	}
}
