using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FormationAttrRequest)]
public sealed class FormationAttrRequest : IMessage<FormationAttrRequest>, IMessage, IEquatable<FormationAttrRequest>, IDeepCloneable<FormationAttrRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CurTimeFieldNumber = 12;

	private long curTime_;

	public const int FormationAttrsFieldNumber = 13;

	private static readonly FieldCodec<FormationAttr> _repeated_formationAttrs_codec = FieldCodec.ForMessage<FormationAttr>(106u, FormationAttr.Parser);

	private readonly RepeatedField<FormationAttr> formationAttrs_ = new RepeatedField<FormationAttr>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CurTime
	{
		get
		{
			return curTime_;
		}
		set
		{
			curTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FormationAttr> FormationAttrs => formationAttrs_;

	public static FormationAttrRequest Create()
	{
		return new FormationAttrRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FormationAttrRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FormationAttrRequest(FormationAttrRequest other)
		: this()
	{
		curTime_ = other.curTime_;
		formationAttrs_ = other.formationAttrs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FormationAttrRequest Clone()
	{
		return new FormationAttrRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FormationAttrRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FormationAttrRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CurTime != other.CurTime)
		{
			return false;
		}
		if (!formationAttrs_.Equals(other.formationAttrs_))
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
		if (CurTime != 0L)
		{
			num ^= CurTime.GetHashCode();
		}
		num ^= ((object)formationAttrs_).GetHashCode();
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
		if (CurTime != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(CurTime);
		}
		formationAttrs_.WriteTo(ref output, _repeated_formationAttrs_codec);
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
		if (CurTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CurTime);
		}
		num += formationAttrs_.CalculateSize(_repeated_formationAttrs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FormationAttrRequest other)
	{
		if (other != null)
		{
			if (other.CurTime != 0L)
			{
				CurTime = other.CurTime;
			}
			formationAttrs_.Add((IEnumerable<FormationAttr>)other.formationAttrs_);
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
			case 96u:
				CurTime = input.ReadInt64();
				break;
			case 106u:
				formationAttrs_.AddEntriesFrom(ref input, _repeated_formationAttrs_codec);
				break;
			}
		}
	}
}
