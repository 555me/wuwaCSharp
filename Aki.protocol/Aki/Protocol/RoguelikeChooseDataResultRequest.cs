using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoguelikeChooseDataResultRequest)]
public sealed class RoguelikeChooseDataResultRequest : IMessage<RoguelikeChooseDataResultRequest>, IMessage, IEquatable<RoguelikeChooseDataResultRequest>, IDeepCloneable<RoguelikeChooseDataResultRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BindIdFieldNumber = 11;

	private int bindId_;

	public const int IndexFieldNumber = 15;

	private int index_;

	public const int LayerFieldNumber = 8;

	private int layer_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BindId
	{
		get
		{
			return bindId_;
		}
		set
		{
			bindId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Layer
	{
		get
		{
			return layer_;
		}
		set
		{
			layer_ = value;
		}
	}

	public static RoguelikeChooseDataResultRequest Create()
	{
		return new RoguelikeChooseDataResultRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeChooseDataResultRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeChooseDataResultRequest(RoguelikeChooseDataResultRequest other)
		: this()
	{
		bindId_ = other.bindId_;
		index_ = other.index_;
		layer_ = other.layer_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeChooseDataResultRequest Clone()
	{
		return new RoguelikeChooseDataResultRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoguelikeChooseDataResultRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoguelikeChooseDataResultRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BindId != other.BindId)
		{
			return false;
		}
		if (Index != other.Index)
		{
			return false;
		}
		if (Layer != other.Layer)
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
		if (BindId != 0)
		{
			num ^= BindId.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (Layer != 0)
		{
			num ^= Layer.GetHashCode();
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
		if (Layer != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(Layer);
		}
		if (BindId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(BindId);
		}
		if (Index != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(Index);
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
		if (BindId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BindId);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (Layer != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Layer);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoguelikeChooseDataResultRequest other)
	{
		if (other != null)
		{
			if (other.BindId != 0)
			{
				BindId = other.BindId;
			}
			if (other.Index != 0)
			{
				Index = other.Index;
			}
			if (other.Layer != 0)
			{
				Layer = other.Layer;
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
			case 64u:
				Layer = input.ReadInt32();
				break;
			case 88u:
				BindId = input.ReadInt32();
				break;
			case 120u:
				Index = input.ReadInt32();
				break;
			}
		}
	}
}
