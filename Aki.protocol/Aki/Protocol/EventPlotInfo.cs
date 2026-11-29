using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class EventPlotInfo : IMessage<EventPlotInfo>, IMessage, IEquatable<EventPlotInfo>, IDeepCloneable<EventPlotInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlotIdFieldNumber = 1;

	private int plotId_;

	public const int StepIdFieldNumber = 2;

	private int stepId_;

	public const int StepStateFieldNumber = 3;

	private StepState stepState_;

	public const int OptionsFieldNumber = 4;

	private static readonly FieldCodec<EventOption> _repeated_options_codec = FieldCodec.ForMessage<EventOption>(34u, EventOption.Parser);

	private readonly RepeatedField<EventOption> options_ = new RepeatedField<EventOption>();

	public const int ModifyImageFieldNumber = 5;

	private int modifyImage_;

	public const int ModifyBgmFieldNumber = 6;

	private int modifyBgm_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlotId
	{
		get
		{
			return plotId_;
		}
		set
		{
			plotId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StepId
	{
		get
		{
			return stepId_;
		}
		set
		{
			stepId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StepState StepState
	{
		get
		{
			return stepState_;
		}
		set
		{
			stepState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EventOption> Options => options_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ModifyImage
	{
		get
		{
			return modifyImage_;
		}
		set
		{
			modifyImage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ModifyBgm
	{
		get
		{
			return modifyBgm_;
		}
		set
		{
			modifyBgm_ = value;
		}
	}

	public static EventPlotInfo Create()
	{
		return new EventPlotInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EventPlotInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EventPlotInfo(EventPlotInfo other)
		: this()
	{
		plotId_ = other.plotId_;
		stepId_ = other.stepId_;
		stepState_ = other.stepState_;
		options_ = other.options_.Clone();
		modifyImage_ = other.modifyImage_;
		modifyBgm_ = other.modifyBgm_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EventPlotInfo Clone()
	{
		return new EventPlotInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EventPlotInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EventPlotInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlotId != other.PlotId)
		{
			return false;
		}
		if (StepId != other.StepId)
		{
			return false;
		}
		if (StepState != other.StepState)
		{
			return false;
		}
		if (!options_.Equals(other.options_))
		{
			return false;
		}
		if (ModifyImage != other.ModifyImage)
		{
			return false;
		}
		if (ModifyBgm != other.ModifyBgm)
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
		if (PlotId != 0)
		{
			num ^= PlotId.GetHashCode();
		}
		if (StepId != 0)
		{
			num ^= StepId.GetHashCode();
		}
		if (StepState != StepState.NotInit)
		{
			num ^= StepState.GetHashCode();
		}
		num ^= ((object)options_).GetHashCode();
		if (ModifyImage != 0)
		{
			num ^= ModifyImage.GetHashCode();
		}
		if (ModifyBgm != 0)
		{
			num ^= ModifyBgm.GetHashCode();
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
		if (PlotId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PlotId);
		}
		if (StepId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(StepId);
		}
		if (StepState != StepState.NotInit)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)StepState);
		}
		options_.WriteTo(ref output, _repeated_options_codec);
		if (ModifyImage != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(ModifyImage);
		}
		if (ModifyBgm != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(ModifyBgm);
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
		if (PlotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlotId);
		}
		if (StepId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StepId);
		}
		if (StepState != StepState.NotInit)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)StepState);
		}
		num += options_.CalculateSize(_repeated_options_codec);
		if (ModifyImage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModifyImage);
		}
		if (ModifyBgm != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModifyBgm);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EventPlotInfo other)
	{
		if (other != null)
		{
			if (other.PlotId != 0)
			{
				PlotId = other.PlotId;
			}
			if (other.StepId != 0)
			{
				StepId = other.StepId;
			}
			if (other.StepState != StepState.NotInit)
			{
				StepState = other.StepState;
			}
			options_.Add((IEnumerable<EventOption>)other.options_);
			if (other.ModifyImage != 0)
			{
				ModifyImage = other.ModifyImage;
			}
			if (other.ModifyBgm != 0)
			{
				ModifyBgm = other.ModifyBgm;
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
				PlotId = input.ReadInt32();
				break;
			case 16u:
				StepId = input.ReadInt32();
				break;
			case 24u:
				StepState = (StepState)input.ReadEnum();
				break;
			case 34u:
				options_.AddEntriesFrom(ref input, _repeated_options_codec);
				break;
			case 40u:
				ModifyImage = input.ReadInt32();
				break;
			case 48u:
				ModifyBgm = input.ReadInt32();
				break;
			}
		}
	}
}
