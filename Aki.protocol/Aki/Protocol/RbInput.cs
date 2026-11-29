using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RbInput : IMessage<RbInput>, IMessage, IEquatable<RbInput>, IDeepCloneable<RbInput>, IBufferMessage
{
	public enum InputOneofCase
	{
		None,
		Roll
	}

	private static readonly MessageParser<RbInput> _parser = new MessageParser<RbInput>((Func<RbInput>)(() => new RbInput()));

	private UnknownFieldSet _unknownFields;

	public const int RollFieldNumber = 1;

	private object input_;

	private InputOneofCase inputCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RbInput> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbRollInput Roll
	{
		get
		{
			if (inputCase_ != InputOneofCase.Roll)
			{
				return null;
			}
			return (RbRollInput)input_;
		}
		set
		{
			input_ = value;
			inputCase_ = ((value != null) ? InputOneofCase.Roll : InputOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InputOneofCase InputCase => inputCase_;

	public static RbInput Create()
	{
		return new RbInput();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbInput()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbInput(RbInput other)
		: this()
	{
		if (other.InputCase == InputOneofCase.Roll)
		{
			Roll = other.Roll.Clone();
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbInput Clone()
	{
		return new RbInput(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInput()
	{
		inputCase_ = InputOneofCase.None;
		input_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RbInput);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RbInput other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Roll, other.Roll))
		{
			return false;
		}
		if (InputCase != other.InputCase)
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
		if (inputCase_ == InputOneofCase.Roll)
		{
			num ^= Roll.GetHashCode();
		}
		num ^= (int)inputCase_;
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
		if (inputCase_ == InputOneofCase.Roll)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)Roll);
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
		if (inputCase_ == InputOneofCase.Roll)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Roll);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RbInput other)
	{
		if (other == null)
		{
			return;
		}
		if (other.InputCase == InputOneofCase.Roll)
		{
			if (Roll == null)
			{
				Roll = new RbRollInput();
			}
			Roll.MergeFrom(other.Roll);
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
			RbRollInput rbRollInput = new RbRollInput();
			if (inputCase_ == InputOneofCase.Roll)
			{
				rbRollInput.MergeFrom(Roll);
			}
			input.ReadMessage((IMessage)(object)rbRollInput);
			Roll = rbRollInput;
		}
	}
}
