using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class OneDeviceInputSetting : IMessage<OneDeviceInputSetting>, IMessage, IEquatable<OneDeviceInputSetting>, IDeepCloneable<OneDeviceInputSetting>, IBufferMessage
{
	private static readonly MessageParser<OneDeviceInputSetting> _parser = new MessageParser<OneDeviceInputSetting>((Func<OneDeviceInputSetting>)(() => new OneDeviceInputSetting()));

	private UnknownFieldSet _unknownFields;

	public const int DeviceFieldNumber = 5;

	private InputSettingDevice device_;

	public const int DeviceSubTypeFieldNumber = 6;

	private string deviceSubType_ = "";

	public const int InputActionFieldNumber = 7;

	private static readonly FieldCodec<InputAction> _repeated_inputAction_codec = FieldCodec.ForMessage<InputAction>(58u, Aki.Protocol.InputAction.Parser);

	private readonly RepeatedField<InputAction> inputAction_ = new RepeatedField<InputAction>();

	public const int InputAxisFieldNumber = 8;

	private static readonly FieldCodec<InputAxis> _repeated_inputAxis_codec = FieldCodec.ForMessage<InputAxis>(66u, Aki.Protocol.InputAxis.Parser);

	private readonly RepeatedField<InputAxis> inputAxis_ = new RepeatedField<InputAxis>();

	public const int InputCombinationActionFieldNumber = 9;

	private static readonly FieldCodec<CombinationAction> _repeated_inputCombinationAction_codec = FieldCodec.ForMessage<CombinationAction>(74u, CombinationAction.Parser);

	private readonly RepeatedField<CombinationAction> inputCombinationAction_ = new RepeatedField<CombinationAction>();

	public const int InputCombinationAxisFieldNumber = 10;

	private static readonly FieldCodec<CombinationAxis> _repeated_inputCombinationAxis_codec = FieldCodec.ForMessage<CombinationAxis>(82u, CombinationAxis.Parser);

	private readonly RepeatedField<CombinationAxis> inputCombinationAxis_ = new RepeatedField<CombinationAxis>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OneDeviceInputSetting> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InputSettingDevice Device
	{
		get
		{
			return device_;
		}
		set
		{
			device_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string DeviceSubType
	{
		get
		{
			return deviceSubType_;
		}
		set
		{
			deviceSubType_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<InputAction> InputAction => inputAction_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<InputAxis> InputAxis => inputAxis_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CombinationAction> InputCombinationAction => inputCombinationAction_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CombinationAxis> InputCombinationAxis => inputCombinationAxis_;

	public static OneDeviceInputSetting Create()
	{
		return new OneDeviceInputSetting();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneDeviceInputSetting()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneDeviceInputSetting(OneDeviceInputSetting other)
		: this()
	{
		device_ = other.device_;
		deviceSubType_ = other.deviceSubType_;
		inputAction_ = other.inputAction_.Clone();
		inputAxis_ = other.inputAxis_.Clone();
		inputCombinationAction_ = other.inputCombinationAction_.Clone();
		inputCombinationAxis_ = other.inputCombinationAxis_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneDeviceInputSetting Clone()
	{
		return new OneDeviceInputSetting(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OneDeviceInputSetting);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OneDeviceInputSetting other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Device != other.Device)
		{
			return false;
		}
		if (DeviceSubType != other.DeviceSubType)
		{
			return false;
		}
		if (!inputAction_.Equals(other.inputAction_))
		{
			return false;
		}
		if (!inputAxis_.Equals(other.inputAxis_))
		{
			return false;
		}
		if (!inputCombinationAction_.Equals(other.inputCombinationAction_))
		{
			return false;
		}
		if (!inputCombinationAxis_.Equals(other.inputCombinationAxis_))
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
		if (Device != InputSettingDevice.Mouse)
		{
			num ^= Device.GetHashCode();
		}
		if (DeviceSubType.Length != 0)
		{
			num ^= DeviceSubType.GetHashCode();
		}
		num ^= ((object)inputAction_).GetHashCode();
		num ^= ((object)inputAxis_).GetHashCode();
		num ^= ((object)inputCombinationAction_).GetHashCode();
		num ^= ((object)inputCombinationAxis_).GetHashCode();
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
		if (Device != InputSettingDevice.Mouse)
		{
			output.WriteRawTag((byte)40);
			output.WriteEnum((int)Device);
		}
		if (DeviceSubType.Length != 0)
		{
			output.WriteRawTag((byte)50);
			output.WriteString(DeviceSubType);
		}
		inputAction_.WriteTo(ref output, _repeated_inputAction_codec);
		inputAxis_.WriteTo(ref output, _repeated_inputAxis_codec);
		inputCombinationAction_.WriteTo(ref output, _repeated_inputCombinationAction_codec);
		inputCombinationAxis_.WriteTo(ref output, _repeated_inputCombinationAxis_codec);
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
		if (Device != InputSettingDevice.Mouse)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Device);
		}
		if (DeviceSubType.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DeviceSubType);
		}
		num += inputAction_.CalculateSize(_repeated_inputAction_codec);
		num += inputAxis_.CalculateSize(_repeated_inputAxis_codec);
		num += inputCombinationAction_.CalculateSize(_repeated_inputCombinationAction_codec);
		num += inputCombinationAxis_.CalculateSize(_repeated_inputCombinationAxis_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OneDeviceInputSetting other)
	{
		if (other != null)
		{
			if (other.Device != InputSettingDevice.Mouse)
			{
				Device = other.Device;
			}
			if (other.DeviceSubType.Length != 0)
			{
				DeviceSubType = other.DeviceSubType;
			}
			inputAction_.Add((IEnumerable<InputAction>)other.inputAction_);
			inputAxis_.Add((IEnumerable<InputAxis>)other.inputAxis_);
			inputCombinationAction_.Add((IEnumerable<CombinationAction>)other.inputCombinationAction_);
			inputCombinationAxis_.Add((IEnumerable<CombinationAxis>)other.inputCombinationAxis_);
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
			case 40u:
				Device = (InputSettingDevice)input.ReadEnum();
				break;
			case 50u:
				DeviceSubType = input.ReadString();
				break;
			case 58u:
				inputAction_.AddEntriesFrom(ref input, _repeated_inputAction_codec);
				break;
			case 66u:
				inputAxis_.AddEntriesFrom(ref input, _repeated_inputAxis_codec);
				break;
			case 74u:
				inputCombinationAction_.AddEntriesFrom(ref input, _repeated_inputCombinationAction_codec);
				break;
			case 82u:
				inputCombinationAxis_.AddEntriesFrom(ref input, _repeated_inputCombinationAxis_codec);
				break;
			}
		}
	}
}
