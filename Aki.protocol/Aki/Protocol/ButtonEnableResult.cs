using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ButtonEnableResult : IMessage<ButtonEnableResult>, IMessage, IEquatable<ButtonEnableResult>, IDeepCloneable<ButtonEnableResult>, IBufferMessage
{
	private static readonly MessageParser<ButtonEnableResult> _parser = new MessageParser<ButtonEnableResult>((Func<ButtonEnableResult>)(() => new ButtonEnableResult()));

	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 2;

	private ButtonType type_;

	public const int EnableFieldNumber = 3;

	private bool enable_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ButtonEnableResult> Parser => _parser;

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
	public bool Enable
	{
		get
		{
			return enable_;
		}
		set
		{
			enable_ = value;
		}
	}

	public static ButtonEnableResult Create()
	{
		return new ButtonEnableResult();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ButtonEnableResult()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ButtonEnableResult(ButtonEnableResult other)
		: this()
	{
		type_ = other.type_;
		enable_ = other.enable_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ButtonEnableResult Clone()
	{
		return new ButtonEnableResult(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ButtonEnableResult);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ButtonEnableResult other)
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
		if (Enable != other.Enable)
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
		if (Enable)
		{
			num ^= Enable.GetHashCode();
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
		if (Type != ButtonType.Home)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Type);
		}
		if (Enable)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(Enable);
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
		if (Type != ButtonType.Home)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (Enable)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ButtonEnableResult other)
	{
		if (other != null)
		{
			if (other.Type != ButtonType.Home)
			{
				Type = other.Type;
			}
			if (other.Enable)
			{
				Enable = other.Enable;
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
			case 16u:
				Type = (ButtonType)input.ReadEnum();
				break;
			case 24u:
				Enable = input.ReadBool();
				break;
			}
		}
	}
}
