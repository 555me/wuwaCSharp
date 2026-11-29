using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ButtonIsEnableRequest)]
public sealed class ButtonIsEnableRequest : IMessage<ButtonIsEnableRequest>, IMessage, IEquatable<ButtonIsEnableRequest>, IDeepCloneable<ButtonIsEnableRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 3;

	private ButtonType type_;

	public const int Types_FieldNumber = 4;

	private static readonly FieldCodec<ButtonType> _repeated_types_codec = FieldCodec.ForEnum<ButtonType>(34u, (Func<ButtonType, int>)((ButtonType x) => (int)x), (Func<int, ButtonType>)((int x) => (ButtonType)x));

	private readonly RepeatedField<ButtonType> types_ = new RepeatedField<ButtonType>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ButtonType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ButtonType> Types_ => types_;

	public static ButtonIsEnableRequest Create()
	{
		return new ButtonIsEnableRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ButtonIsEnableRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ButtonIsEnableRequest(ButtonIsEnableRequest other)
		: this()
	{
		type_ = other.type_;
		types_ = other.types_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ButtonIsEnableRequest Clone()
	{
		return new ButtonIsEnableRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ButtonIsEnableRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ButtonIsEnableRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (!types_.Equals(other.types_))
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
		if (Type != ButtonType.Home)
		{
			num ^= Type.GetHashCode();
		}
		num ^= ((object)types_).GetHashCode();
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
		if (Type != ButtonType.Home)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)Type);
		}
		types_.WriteTo(ref output, _repeated_types_codec);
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
		if (Type != ButtonType.Home)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		num += types_.CalculateSize(_repeated_types_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ButtonIsEnableRequest other)
	{
		if (other != null)
		{
			if (other.Type != ButtonType.Home)
			{
				Type = other.Type;
			}
			types_.Add((IEnumerable<ButtonType>)other.types_);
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
			case 24u:
				Type = (ButtonType)input.ReadEnum();
				break;
			case 32u:
			case 34u:
				types_.AddEntriesFrom(ref input, _repeated_types_codec);
				break;
			}
		}
	}
}
