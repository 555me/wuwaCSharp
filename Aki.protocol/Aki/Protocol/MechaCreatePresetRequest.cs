using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MechaCreatePresetRequest)]
public sealed class MechaCreatePresetRequest : IMessage<MechaCreatePresetRequest>, IMessage, IEquatable<MechaCreatePresetRequest>, IDeepCloneable<MechaCreatePresetRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PresetPlanFieldNumber = 1;

	private MechaPresetPlanPb presetPlan_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaPresetPlanPb PresetPlan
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

	public static MechaCreatePresetRequest Create()
	{
		return new MechaCreatePresetRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaCreatePresetRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaCreatePresetRequest(MechaCreatePresetRequest other)
		: this()
	{
		presetPlan_ = ((other.presetPlan_ != null) ? other.presetPlan_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaCreatePresetRequest Clone()
	{
		return new MechaCreatePresetRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MechaCreatePresetRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MechaCreatePresetRequest other)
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
			output.WriteRawTag((byte)10);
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
	public void MergeFrom(MechaCreatePresetRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.presetPlan_ != null)
		{
			if (presetPlan_ == null)
			{
				PresetPlan = new MechaPresetPlanPb();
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (presetPlan_ == null)
			{
				PresetPlan = new MechaPresetPlanPb();
			}
			input.ReadMessage((IMessage)(object)PresetPlan);
		}
	}
}
