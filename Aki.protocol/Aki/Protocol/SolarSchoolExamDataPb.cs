using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SolarSchoolExamDataPb : IMessage<SolarSchoolExamDataPb>, IMessage, IEquatable<SolarSchoolExamDataPb>, IDeepCloneable<SolarSchoolExamDataPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ExamFieldNumber = 1;

	private static readonly FieldCodec<SolarSchoolExamResult> _repeated_exam_codec = FieldCodec.ForMessage<SolarSchoolExamResult>(10u, SolarSchoolExamResult.Parser);

	private readonly RepeatedField<SolarSchoolExamResult> exam_ = new RepeatedField<SolarSchoolExamResult>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SolarSchoolExamResult> Exam => exam_;

	public static SolarSchoolExamDataPb Create()
	{
		return new SolarSchoolExamDataPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolExamDataPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolExamDataPb(SolarSchoolExamDataPb other)
		: this()
	{
		exam_ = other.exam_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolExamDataPb Clone()
	{
		return new SolarSchoolExamDataPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SolarSchoolExamDataPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SolarSchoolExamDataPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!exam_.Equals(other.exam_))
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
		num ^= ((object)exam_).GetHashCode();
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
		exam_.WriteTo(ref output, _repeated_exam_codec);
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
		num += exam_.CalculateSize(_repeated_exam_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SolarSchoolExamDataPb other)
	{
		if (other != null)
		{
			exam_.Add((IEnumerable<SolarSchoolExamResult>)other.exam_);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				exam_.AddEntriesFrom(ref input, _repeated_exam_codec);
			}
		}
	}
}
