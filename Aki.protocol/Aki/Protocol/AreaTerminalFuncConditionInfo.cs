using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AreaTerminalFuncConditionInfo : IMessage<AreaTerminalFuncConditionInfo>, IMessage, IEquatable<AreaTerminalFuncConditionInfo>, IDeepCloneable<AreaTerminalFuncConditionInfo>, IBufferMessage
{
	private static readonly MessageParser<AreaTerminalFuncConditionInfo> _parser = new MessageParser<AreaTerminalFuncConditionInfo>((Func<AreaTerminalFuncConditionInfo>)(() => new AreaTerminalFuncConditionInfo()));

	private UnknownFieldSet _unknownFields;

	public const int FuncIdFieldNumber = 1;

	private int funcId_;

	public const int FinishConditionIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_finishConditionIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> finishConditionIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AreaTerminalFuncConditionInfo> Parser => _parser;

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
	public RepeatedField<int> FinishConditionIds => finishConditionIds_;

	public static AreaTerminalFuncConditionInfo Create()
	{
		return new AreaTerminalFuncConditionInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AreaTerminalFuncConditionInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AreaTerminalFuncConditionInfo(AreaTerminalFuncConditionInfo other)
		: this()
	{
		funcId_ = other.funcId_;
		finishConditionIds_ = other.finishConditionIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AreaTerminalFuncConditionInfo Clone()
	{
		return new AreaTerminalFuncConditionInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AreaTerminalFuncConditionInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AreaTerminalFuncConditionInfo other)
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
		if (!finishConditionIds_.Equals(other.finishConditionIds_))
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
		num ^= ((object)finishConditionIds_).GetHashCode();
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
		finishConditionIds_.WriteTo(ref output, _repeated_finishConditionIds_codec);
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
		num += finishConditionIds_.CalculateSize(_repeated_finishConditionIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AreaTerminalFuncConditionInfo other)
	{
		if (other != null)
		{
			if (other.FuncId != 0)
			{
				FuncId = other.FuncId;
			}
			finishConditionIds_.Add((IEnumerable<int>)other.finishConditionIds_);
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
			case 18u:
				finishConditionIds_.AddEntriesFrom(ref input, _repeated_finishConditionIds_codec);
				break;
			}
		}
	}
}
