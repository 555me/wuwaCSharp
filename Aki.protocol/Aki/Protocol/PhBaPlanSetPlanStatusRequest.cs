using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhBaPlanSetPlanStatusRequest)]
public sealed class PhBaPlanSetPlanStatusRequest : IMessage<PhBaPlanSetPlanStatusRequest>, IMessage, IEquatable<PhBaPlanSetPlanStatusRequest>, IDeepCloneable<PhBaPlanSetPlanStatusRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SetInfoFieldNumber = 9;

	private static readonly FieldCodec<PhBaPlanSetStatusInfo> _repeated_setInfo_codec = FieldCodec.ForMessage<PhBaPlanSetStatusInfo>(74u, PhBaPlanSetStatusInfo.Parser);

	private readonly RepeatedField<PhBaPlanSetStatusInfo> setInfo_ = new RepeatedField<PhBaPlanSetStatusInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhBaPlanSetStatusInfo> SetInfo => setInfo_;

	public static PhBaPlanSetPlanStatusRequest Create()
	{
		return new PhBaPlanSetPlanStatusRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaPlanSetPlanStatusRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaPlanSetPlanStatusRequest(PhBaPlanSetPlanStatusRequest other)
		: this()
	{
		setInfo_ = other.setInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaPlanSetPlanStatusRequest Clone()
	{
		return new PhBaPlanSetPlanStatusRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhBaPlanSetPlanStatusRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhBaPlanSetPlanStatusRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!setInfo_.Equals(other.setInfo_))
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
		num ^= ((object)setInfo_).GetHashCode();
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
		setInfo_.WriteTo(ref output, _repeated_setInfo_codec);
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
		num += setInfo_.CalculateSize(_repeated_setInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhBaPlanSetPlanStatusRequest other)
	{
		if (other != null)
		{
			setInfo_.Add((IEnumerable<PhBaPlanSetStatusInfo>)other.setInfo_);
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
			if (num != 74)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				setInfo_.AddEntriesFrom(ref input, _repeated_setInfo_codec);
			}
		}
	}
}
