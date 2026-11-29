using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class EnableSystemFuncInfo : IMessage<EnableSystemFuncInfo>, IMessage, IEquatable<EnableSystemFuncInfo>, IDeepCloneable<EnableSystemFuncInfo>, IBufferMessage
{
	private static readonly MessageParser<EnableSystemFuncInfo> _parser = new MessageParser<EnableSystemFuncInfo>((Func<EnableSystemFuncInfo>)(() => new EnableSystemFuncInfo()));

	private UnknownFieldSet _unknownFields;

	public const int FuncIdFieldNumber = 1;

	private int funcId_;

	public const int IsOpenFieldNumber = 2;

	private bool isOpen_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EnableSystemFuncInfo> Parser => _parser;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsOpen
	{
		get
		{
			return isOpen_;
		}
		set
		{
			isOpen_ = value;
		}
	}

	public static EnableSystemFuncInfo Create()
	{
		return new EnableSystemFuncInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnableSystemFuncInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnableSystemFuncInfo(EnableSystemFuncInfo other)
		: this()
	{
		funcId_ = other.funcId_;
		isOpen_ = other.isOpen_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnableSystemFuncInfo Clone()
	{
		return new EnableSystemFuncInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EnableSystemFuncInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EnableSystemFuncInfo other)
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
		if (IsOpen != other.IsOpen)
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
		if (IsOpen)
		{
			num ^= IsOpen.GetHashCode();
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
			output.WriteRawTag((byte)8);
			output.WriteInt32(FuncId);
		}
		if (IsOpen)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsOpen);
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
		if (IsOpen)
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
	public void MergeFrom(EnableSystemFuncInfo other)
	{
		if (other != null)
		{
			if (other.FuncId != 0)
			{
				FuncId = other.FuncId;
			}
			if (other.IsOpen)
			{
				IsOpen = other.IsOpen;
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
				FuncId = input.ReadInt32();
				break;
			case 16u:
				IsOpen = input.ReadBool();
				break;
			}
		}
	}
}
