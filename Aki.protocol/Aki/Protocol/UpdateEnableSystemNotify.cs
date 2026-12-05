using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.UpdateEnableSystemNotify)]
public sealed class UpdateEnableSystemNotify : IMessage<UpdateEnableSystemNotify>, IMessage, IEquatable<UpdateEnableSystemNotify>, IDeepCloneable<UpdateEnableSystemNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FuncInfoFieldNumber = 13;

	private static readonly FieldCodec<EnableSystemFuncInfo> _repeated_funcInfo_codec = FieldCodec.ForMessage<EnableSystemFuncInfo>(106u, EnableSystemFuncInfo.Parser);

	private readonly RepeatedField<EnableSystemFuncInfo> funcInfo_ = new RepeatedField<EnableSystemFuncInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EnableSystemFuncInfo> FuncInfo => funcInfo_;

	public static UpdateEnableSystemNotify Create()
	{
		return new UpdateEnableSystemNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateEnableSystemNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateEnableSystemNotify(UpdateEnableSystemNotify other)
		: this()
	{
		funcInfo_ = other.funcInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateEnableSystemNotify Clone()
	{
		return new UpdateEnableSystemNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as UpdateEnableSystemNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(UpdateEnableSystemNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!funcInfo_.Equals(other.funcInfo_))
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
		num ^= ((object)funcInfo_).GetHashCode();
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
		funcInfo_.WriteTo(ref output, _repeated_funcInfo_codec);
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
		num += funcInfo_.CalculateSize(_repeated_funcInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(UpdateEnableSystemNotify other)
	{
		if (other != null)
		{
			funcInfo_.Add((IEnumerable<EnableSystemFuncInfo>)other.funcInfo_);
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
			if (num != 106)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				funcInfo_.AddEntriesFrom(ref input, _repeated_funcInfo_codec);
			}
		}
	}
}
