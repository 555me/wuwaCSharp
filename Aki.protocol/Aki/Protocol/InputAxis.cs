using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class InputAxis : IMessage<InputAxis>, IMessage, IEquatable<InputAxis>, IDeepCloneable<InputAxis>, IBufferMessage
{
	private static readonly MessageParser<InputAxis> _parser = new MessageParser<InputAxis>((Func<InputAxis>)(() => new InputAxis()));

	private UnknownFieldSet _unknownFields;

	public const int AxisNameFieldNumber = 1;

	private string axisName_ = "";

	public const int KeyScaleMapFieldNumber = 2;

	private static readonly Codec<string, int> _map_keyScaleMap_codec = new Codec<string, int>(FieldCodec.ForString(10u, ""), FieldCodec.ForInt32(16u, 0), 18u);

	private readonly MapField<string, int> keyScaleMap_ = new MapField<string, int>();

	public const int VersionFieldNumber = 3;

	private int version_;

	public const int InputTypeFieldNumber = 4;

	private SettingInputType inputType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<InputAxis> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string AxisName
	{
		get
		{
			return axisName_;
		}
		set
		{
			axisName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<string, int> KeyScaleMap => keyScaleMap_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Version
	{
		get
		{
			return version_;
		}
		set
		{
			version_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SettingInputType InputType
	{
		get
		{
			return inputType_;
		}
		set
		{
			inputType_ = value;
		}
	}

	public static InputAxis Create()
	{
		return new InputAxis();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InputAxis()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InputAxis(InputAxis other)
		: this()
	{
		axisName_ = other.axisName_;
		keyScaleMap_ = other.keyScaleMap_.Clone();
		version_ = other.version_;
		inputType_ = other.inputType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InputAxis Clone()
	{
		return new InputAxis(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InputAxis);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InputAxis other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AxisName != other.AxisName)
		{
			return false;
		}
		if (!KeyScaleMap.Equals(other.KeyScaleMap))
		{
			return false;
		}
		if (Version != other.Version)
		{
			return false;
		}
		if (InputType != other.InputType)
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
		if (AxisName.Length != 0)
		{
			num ^= AxisName.GetHashCode();
		}
		num ^= ((object)KeyScaleMap).GetHashCode();
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (InputType != SettingInputType.Normal)
		{
			num ^= InputType.GetHashCode();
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
		if (AxisName.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(AxisName);
		}
		keyScaleMap_.WriteTo(ref output, _map_keyScaleMap_codec);
		if (Version != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Version);
		}
		if (InputType != SettingInputType.Normal)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)InputType);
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
		if (AxisName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AxisName);
		}
		num += keyScaleMap_.CalculateSize(_map_keyScaleMap_codec);
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		if (InputType != SettingInputType.Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)InputType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InputAxis other)
	{
		if (other != null)
		{
			if (other.AxisName.Length != 0)
			{
				AxisName = other.AxisName;
			}
			keyScaleMap_.MergeFrom((IDictionary<string, int>)other.keyScaleMap_);
			if (other.Version != 0)
			{
				Version = other.Version;
			}
			if (other.InputType != SettingInputType.Normal)
			{
				InputType = other.InputType;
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
			case 10u:
				AxisName = input.ReadString();
				break;
			case 18u:
				keyScaleMap_.AddEntriesFrom(ref input, _map_keyScaleMap_codec);
				break;
			case 24u:
				Version = input.ReadInt32();
				break;
			case 32u:
				InputType = (SettingInputType)input.ReadEnum();
				break;
			}
		}
	}
}
