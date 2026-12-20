using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SurvivorsOpDoneRequest)]
public sealed class SurvivorsOpDoneRequest : IMessage<SurvivorsOpDoneRequest>, IMessage, IEquatable<SurvivorsOpDoneRequest>, IDeepCloneable<SurvivorsOpDoneRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IncIdFieldNumber = 9;

	private int incId_;

	public const int ClientSelectIdsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_clientSelectIds_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> clientSelectIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IncId
	{
		get
		{
			return incId_;
		}
		set
		{
			incId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ClientSelectIds => clientSelectIds_;

	public static SurvivorsOpDoneRequest Create()
	{
		return new SurvivorsOpDoneRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsOpDoneRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsOpDoneRequest(SurvivorsOpDoneRequest other)
		: this()
	{
		incId_ = other.incId_;
		clientSelectIds_ = other.clientSelectIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsOpDoneRequest Clone()
	{
		return new SurvivorsOpDoneRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SurvivorsOpDoneRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SurvivorsOpDoneRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IncId != other.IncId)
		{
			return false;
		}
		if (!clientSelectIds_.Equals(other.clientSelectIds_))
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
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
		}
		num ^= ((object)clientSelectIds_).GetHashCode();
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
		if (IncId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(IncId);
		}
		clientSelectIds_.WriteTo(ref output, _repeated_clientSelectIds_codec);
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
		if (IncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncId);
		}
		num += clientSelectIds_.CalculateSize(_repeated_clientSelectIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SurvivorsOpDoneRequest other)
	{
		if (other != null)
		{
			if (other.IncId != 0)
			{
				IncId = other.IncId;
			}
			clientSelectIds_.Add((IEnumerable<int>)other.clientSelectIds_);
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
			case 72u:
				IncId = input.ReadInt32();
				break;
			case 88u:
			case 90u:
				clientSelectIds_.AddEntriesFrom(ref input, _repeated_clientSelectIds_codec);
				break;
			}
		}
	}
}
