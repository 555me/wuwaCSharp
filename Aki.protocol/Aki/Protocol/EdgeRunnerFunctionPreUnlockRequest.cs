using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EdgeRunnerFunctionPreUnlockRequest)]
public sealed class EdgeRunnerFunctionPreUnlockRequest : IMessage<EdgeRunnerFunctionPreUnlockRequest>, IMessage, IEquatable<EdgeRunnerFunctionPreUnlockRequest>, IDeepCloneable<EdgeRunnerFunctionPreUnlockRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FuncIdFieldNumber = 4;

	private int funcId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FuncId
	{
		get
		{
			return funcId_;
		}
		set
		{
			funcId_ = value;
		}
	}

	public static EdgeRunnerFunctionPreUnlockRequest Create()
	{
		return new EdgeRunnerFunctionPreUnlockRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EdgeRunnerFunctionPreUnlockRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EdgeRunnerFunctionPreUnlockRequest(EdgeRunnerFunctionPreUnlockRequest other)
		: this()
	{
		funcId_ = other.funcId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EdgeRunnerFunctionPreUnlockRequest Clone()
	{
		return new EdgeRunnerFunctionPreUnlockRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EdgeRunnerFunctionPreUnlockRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EdgeRunnerFunctionPreUnlockRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FuncId != other.FuncId)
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
		if (FuncId != 0)
		{
			num ^= FuncId.GetHashCode();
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
		if (FuncId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(FuncId);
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
		if (FuncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FuncId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EdgeRunnerFunctionPreUnlockRequest other)
	{
		if (other != null)
		{
			if (other.FuncId != 0)
			{
				FuncId = other.FuncId;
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
			if (num != 32)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				FuncId = input.ReadInt32();
			}
		}
	}
}
