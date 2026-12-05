using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorOutlookEditPresetRequest)]
public sealed class MotorOutlookEditPresetRequest : IMessage<MotorOutlookEditPresetRequest>, IMessage, IEquatable<MotorOutlookEditPresetRequest>, IDeepCloneable<MotorOutlookEditPresetRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PresetPlanFieldNumber = 14;

	private MotorOutlookPresetPlanPb presetPlan_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookPresetPlanPb PresetPlan
	{
		get
		{
			return presetPlan_;
		}
		set
		{
			presetPlan_ = value;
		}
	}

	public static MotorOutlookEditPresetRequest Create()
	{
		return new MotorOutlookEditPresetRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookEditPresetRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookEditPresetRequest(MotorOutlookEditPresetRequest other)
		: this()
	{
		presetPlan_ = ((other.presetPlan_ != null) ? other.presetPlan_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookEditPresetRequest Clone()
	{
		return new MotorOutlookEditPresetRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorOutlookEditPresetRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorOutlookEditPresetRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(PresetPlan, other.PresetPlan))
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
		if (presetPlan_ != null)
		{
			num ^= PresetPlan.GetHashCode();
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
		if (presetPlan_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)PresetPlan);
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
		if (presetPlan_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PresetPlan);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorOutlookEditPresetRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.presetPlan_ != null)
		{
			if (presetPlan_ == null)
			{
				PresetPlan = new MotorOutlookPresetPlanPb();
			}
			PresetPlan.MergeFrom(other.PresetPlan);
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
			if (num != 114)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (presetPlan_ == null)
			{
				PresetPlan = new MotorOutlookPresetPlanPb();
			}
			input.ReadMessage((IMessage)(object)PresetPlan);
		}
	}
}
