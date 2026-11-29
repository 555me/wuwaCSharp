using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TestCmdGmParams : IMessage<TestCmdGmParams>, IMessage, IEquatable<TestCmdGmParams>, IDeepCloneable<TestCmdGmParams>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FuncNameFieldNumber = 1;

	private string funcName_ = "";

	public const int ArgsFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_args_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> args_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string FuncName
	{
		get
		{
			return funcName_;
		}
		set
		{
			funcName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> Args => args_;

	public static TestCmdGmParams Create()
	{
		return new TestCmdGmParams();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TestCmdGmParams()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TestCmdGmParams(TestCmdGmParams other)
		: this()
	{
		funcName_ = other.funcName_;
		args_ = other.args_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TestCmdGmParams Clone()
	{
		return new TestCmdGmParams(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TestCmdGmParams);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TestCmdGmParams other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FuncName != other.FuncName)
		{
			return false;
		}
		if (!args_.Equals(other.args_))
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
		if (FuncName.Length != 0)
		{
			num ^= FuncName.GetHashCode();
		}
		num ^= ((object)args_).GetHashCode();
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
		if (FuncName.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(FuncName);
		}
		args_.WriteTo(ref output, _repeated_args_codec);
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
		if (FuncName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FuncName);
		}
		num += args_.CalculateSize(_repeated_args_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TestCmdGmParams other)
	{
		if (other != null)
		{
			if (other.FuncName.Length != 0)
			{
				FuncName = other.FuncName;
			}
			args_.Add((IEnumerable<string>)other.args_);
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
				FuncName = input.ReadString();
				break;
			case 18u:
				args_.AddEntriesFrom(ref input, _repeated_args_codec);
				break;
			}
		}
	}
}
