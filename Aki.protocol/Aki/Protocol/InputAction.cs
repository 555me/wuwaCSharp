using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class InputAction : IMessage<InputAction>, IMessage, IEquatable<InputAction>, IDeepCloneable<InputAction>, IBufferMessage
{
	private static readonly MessageParser<InputAction> _parser = new MessageParser<InputAction>((Func<InputAction>)(() => new InputAction()));

	private UnknownFieldSet _unknownFields;

	public const int ActionNameFieldNumber = 1;

	private string actionName_ = "";

	public const int KeyNameListFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_keyNameList_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> keyNameList_ = new RepeatedField<string>();

	public const int VersionFieldNumber = 3;

	private int version_;

	public const int InputTypeFieldNumber = 4;

	private SettingInputType inputType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<InputAction> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ActionName
	{
		get
		{
			return actionName_;
		}
		set
		{
			actionName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> KeyNameList => keyNameList_;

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

	public static InputAction Create()
	{
		return new InputAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InputAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InputAction(InputAction other)
		: this()
	{
		actionName_ = other.actionName_;
		keyNameList_ = other.keyNameList_.Clone();
		version_ = other.version_;
		inputType_ = other.inputType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InputAction Clone()
	{
		return new InputAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InputAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InputAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActionName != other.ActionName)
		{
			return false;
		}
		if (!keyNameList_.Equals(other.keyNameList_))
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
		if (ActionName.Length != 0)
		{
			num ^= ActionName.GetHashCode();
		}
		num ^= ((object)keyNameList_).GetHashCode();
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
		if (ActionName.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(ActionName);
		}
		keyNameList_.WriteTo(ref output, _repeated_keyNameList_codec);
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
		if (ActionName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ActionName);
		}
		num += keyNameList_.CalculateSize(_repeated_keyNameList_codec);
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
	public void MergeFrom(InputAction other)
	{
		if (other != null)
		{
			if (other.ActionName.Length != 0)
			{
				ActionName = other.ActionName;
			}
			keyNameList_.Add((IEnumerable<string>)other.keyNameList_);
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
				ActionName = input.ReadString();
				break;
			case 18u:
				keyNameList_.AddEntriesFrom(ref input, _repeated_keyNameList_codec);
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
