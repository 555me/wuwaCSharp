using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PreheatSignSurveyInfoRequest)]
public sealed class PreheatSignSurveyInfoRequest : IMessage<PreheatSignSurveyInfoRequest>, IMessage, IEquatable<PreheatSignSurveyInfoRequest>, IDeepCloneable<PreheatSignSurveyInfoRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PreheatNodeIdFieldNumber = 8;

	private int preheatNodeId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PreheatNodeId
	{
		get
		{
			return preheatNodeId_;
		}
		set
		{
			preheatNodeId_ = value;
		}
	}

	public static PreheatSignSurveyInfoRequest Create()
	{
		return new PreheatSignSurveyInfoRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PreheatSignSurveyInfoRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PreheatSignSurveyInfoRequest(PreheatSignSurveyInfoRequest other)
		: this()
	{
		preheatNodeId_ = other.preheatNodeId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PreheatSignSurveyInfoRequest Clone()
	{
		return new PreheatSignSurveyInfoRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PreheatSignSurveyInfoRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PreheatSignSurveyInfoRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PreheatNodeId != other.PreheatNodeId)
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
		if (PreheatNodeId != 0)
		{
			num ^= PreheatNodeId.GetHashCode();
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
		if (PreheatNodeId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(PreheatNodeId);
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
		if (PreheatNodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreheatNodeId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PreheatSignSurveyInfoRequest other)
	{
		if (other != null)
		{
			if (other.PreheatNodeId != 0)
			{
				PreheatNodeId = other.PreheatNodeId;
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
			if (num != 64)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				PreheatNodeId = input.ReadInt32();
			}
		}
	}
}
