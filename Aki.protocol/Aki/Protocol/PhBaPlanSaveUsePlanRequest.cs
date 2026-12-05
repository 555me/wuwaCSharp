using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhBaPlanSaveUsePlanRequest)]
public sealed class PhBaPlanSaveUsePlanRequest : IMessage<PhBaPlanSaveUsePlanRequest>, IMessage, IEquatable<PhBaPlanSaveUsePlanRequest>, IDeepCloneable<PhBaPlanSaveUsePlanRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UsePlanFieldNumber = 13;

	private PhBaOneAllSuitPlan usePlan_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaOneAllSuitPlan UsePlan
	{
		get
		{
			return usePlan_;
		}
		set
		{
			usePlan_ = value;
		}
	}

	public static PhBaPlanSaveUsePlanRequest Create()
	{
		return new PhBaPlanSaveUsePlanRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaPlanSaveUsePlanRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaPlanSaveUsePlanRequest(PhBaPlanSaveUsePlanRequest other)
		: this()
	{
		usePlan_ = ((other.usePlan_ != null) ? other.usePlan_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaPlanSaveUsePlanRequest Clone()
	{
		return new PhBaPlanSaveUsePlanRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhBaPlanSaveUsePlanRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhBaPlanSaveUsePlanRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(UsePlan, other.UsePlan))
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
		if (usePlan_ != null)
		{
			num ^= UsePlan.GetHashCode();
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
		if (usePlan_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)UsePlan);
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
		if (usePlan_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UsePlan);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhBaPlanSaveUsePlanRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.usePlan_ != null)
		{
			if (usePlan_ == null)
			{
				UsePlan = new PhBaOneAllSuitPlan();
			}
			UsePlan.MergeFrom(other.UsePlan);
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
			if (num != 106)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (usePlan_ == null)
			{
				UsePlan = new PhBaOneAllSuitPlan();
			}
			input.ReadMessage((IMessage)(object)UsePlan);
		}
	}
}
