using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PreheatSignSurveyInfo : IMessage<PreheatSignSurveyInfo>, IMessage, IEquatable<PreheatSignSurveyInfo>, IDeepCloneable<PreheatSignSurveyInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SupportNumFieldNumber = 1;

	private long supportNum_;

	public const int OpposeNumFieldNumber = 2;

	private long opposeNum_;

	public const int AnswerStatusFieldNumber = 3;

	private bool answerStatus_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SupportNum
	{
		get
		{
			return supportNum_;
		}
		set
		{
			supportNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long OpposeNum
	{
		get
		{
			return opposeNum_;
		}
		set
		{
			opposeNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AnswerStatus
	{
		get
		{
			return answerStatus_;
		}
		set
		{
			answerStatus_ = value;
		}
	}

	public static PreheatSignSurveyInfo Create()
	{
		return new PreheatSignSurveyInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PreheatSignSurveyInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PreheatSignSurveyInfo(PreheatSignSurveyInfo other)
		: this()
	{
		supportNum_ = other.supportNum_;
		opposeNum_ = other.opposeNum_;
		answerStatus_ = other.answerStatus_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PreheatSignSurveyInfo Clone()
	{
		return new PreheatSignSurveyInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PreheatSignSurveyInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PreheatSignSurveyInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SupportNum != other.SupportNum)
		{
			return false;
		}
		if (OpposeNum != other.OpposeNum)
		{
			return false;
		}
		if (AnswerStatus != other.AnswerStatus)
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
		if (SupportNum != 0L)
		{
			num ^= SupportNum.GetHashCode();
		}
		if (OpposeNum != 0L)
		{
			num ^= OpposeNum.GetHashCode();
		}
		if (AnswerStatus)
		{
			num ^= AnswerStatus.GetHashCode();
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
		if (SupportNum != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(SupportNum);
		}
		if (OpposeNum != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(OpposeNum);
		}
		if (AnswerStatus)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(AnswerStatus);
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
		if (SupportNum != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SupportNum);
		}
		if (OpposeNum != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OpposeNum);
		}
		if (AnswerStatus)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PreheatSignSurveyInfo other)
	{
		if (other != null)
		{
			if (other.SupportNum != 0L)
			{
				SupportNum = other.SupportNum;
			}
			if (other.OpposeNum != 0L)
			{
				OpposeNum = other.OpposeNum;
			}
			if (other.AnswerStatus)
			{
				AnswerStatus = other.AnswerStatus;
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
				SupportNum = input.ReadInt64();
				break;
			case 16u:
				OpposeNum = input.ReadInt64();
				break;
			case 24u:
				AnswerStatus = input.ReadBool();
				break;
			}
		}
	}
}
