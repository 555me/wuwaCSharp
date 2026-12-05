using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorParkourStartNotify)]
public sealed class MotorParkourStartNotify : IMessage<MotorParkourStartNotify>, IMessage, IEquatable<MotorParkourStartNotify>, IDeepCloneable<MotorParkourStartNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int VariableKeyNamesFieldNumber = 3;

	private static readonly Codec<string, string> _map_variableKeyNames_codec = new Codec<string, string>(FieldCodec.ForString(10u, ""), FieldCodec.ForString(18u, ""), 26u);

	private readonly MapField<string, string> variableKeyNames_ = new MapField<string, string>();

	public const int FlowTimeFieldNumber = 15;

	private long flowTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<string, string> VariableKeyNames => variableKeyNames_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FlowTime
	{
		get
		{
			return flowTime_;
		}
		set
		{
			flowTime_ = value;
		}
	}

	public static MotorParkourStartNotify Create()
	{
		return new MotorParkourStartNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorParkourStartNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorParkourStartNotify(MotorParkourStartNotify other)
		: this()
	{
		variableKeyNames_ = other.variableKeyNames_.Clone();
		flowTime_ = other.flowTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorParkourStartNotify Clone()
	{
		return new MotorParkourStartNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorParkourStartNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorParkourStartNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!VariableKeyNames.Equals(other.VariableKeyNames))
		{
			return false;
		}
		if (FlowTime != other.FlowTime)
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
		num ^= ((object)VariableKeyNames).GetHashCode();
		if (FlowTime != 0L)
		{
			num ^= FlowTime.GetHashCode();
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
		variableKeyNames_.WriteTo(ref output, _map_variableKeyNames_codec);
		if (FlowTime != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(FlowTime);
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
		num += variableKeyNames_.CalculateSize(_map_variableKeyNames_codec);
		if (FlowTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FlowTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorParkourStartNotify other)
	{
		if (other != null)
		{
			variableKeyNames_.MergeFrom((IDictionary<string, string>)other.variableKeyNames_);
			if (other.FlowTime != 0L)
			{
				FlowTime = other.FlowTime;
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
			case 26u:
				variableKeyNames_.AddEntriesFrom(ref input, _map_variableKeyNames_codec);
				break;
			case 120u:
				FlowTime = input.ReadInt64();
				break;
			}
		}
	}
}
