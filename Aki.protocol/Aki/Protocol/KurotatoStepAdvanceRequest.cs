using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.KurotatoStepAdvanceRequest)]
public sealed class KurotatoStepAdvanceRequest : IMessage<KurotatoStepAdvanceRequest>, IMessage, IEquatable<KurotatoStepAdvanceRequest>, IDeepCloneable<KurotatoStepAdvanceRequest>, IBufferMessage
{
	public enum StepPbDataOneofCase
	{
		None = 0,
		EndStepPbData = 12
	}

	private UnknownFieldSet _unknownFields;

	public const int EndStepPbDataFieldNumber = 12;

	private object stepPbData_;

	private StepPbDataOneofCase stepPbDataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoEndStepPbData EndStepPbData
	{
		get
		{
			if (stepPbDataCase_ != StepPbDataOneofCase.EndStepPbData)
			{
				return null;
			}
			return (KurotatoEndStepPbData)stepPbData_;
		}
		set
		{
			stepPbData_ = value;
			stepPbDataCase_ = ((value != null) ? StepPbDataOneofCase.EndStepPbData : StepPbDataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StepPbDataOneofCase StepPbDataCase => stepPbDataCase_;

	public static KurotatoStepAdvanceRequest Create()
	{
		return new KurotatoStepAdvanceRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoStepAdvanceRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoStepAdvanceRequest(KurotatoStepAdvanceRequest other)
		: this()
	{
		if (other.StepPbDataCase == StepPbDataOneofCase.EndStepPbData)
		{
			EndStepPbData = other.EndStepPbData.Clone();
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoStepAdvanceRequest Clone()
	{
		return new KurotatoStepAdvanceRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStepPbData()
	{
		stepPbDataCase_ = StepPbDataOneofCase.None;
		stepPbData_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KurotatoStepAdvanceRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KurotatoStepAdvanceRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(EndStepPbData, other.EndStepPbData))
		{
			return false;
		}
		if (StepPbDataCase != other.StepPbDataCase)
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
		if (stepPbDataCase_ == StepPbDataOneofCase.EndStepPbData)
		{
			num ^= EndStepPbData.GetHashCode();
		}
		num ^= (int)stepPbDataCase_;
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
		if (stepPbDataCase_ == StepPbDataOneofCase.EndStepPbData)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)EndStepPbData);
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
		if (stepPbDataCase_ == StepPbDataOneofCase.EndStepPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EndStepPbData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KurotatoStepAdvanceRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.StepPbDataCase == StepPbDataOneofCase.EndStepPbData)
		{
			if (EndStepPbData == null)
			{
				EndStepPbData = new KurotatoEndStepPbData();
			}
			EndStepPbData.MergeFrom(other.EndStepPbData);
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
			if (num != 98)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			KurotatoEndStepPbData kurotatoEndStepPbData = new KurotatoEndStepPbData();
			if (stepPbDataCase_ == StepPbDataOneofCase.EndStepPbData)
			{
				kurotatoEndStepPbData.MergeFrom(EndStepPbData);
			}
			input.ReadMessage((IMessage)(object)kurotatoEndStepPbData);
			EndStepPbData = kurotatoEndStepPbData;
		}
	}
}
