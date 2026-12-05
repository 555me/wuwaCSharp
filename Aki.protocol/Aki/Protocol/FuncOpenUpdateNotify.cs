using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FuncOpenUpdateNotify)]
public sealed class FuncOpenUpdateNotify : IMessage<FuncOpenUpdateNotify>, IMessage, IEquatable<FuncOpenUpdateNotify>, IDeepCloneable<FuncOpenUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FuncFieldNumber = 12;

	private static readonly FieldCodec<Function> _repeated_func_codec = FieldCodec.ForMessage<Function>(98u, Function.Parser);

	private readonly RepeatedField<Function> func_ = new RepeatedField<Function>();

	public const int SilentFieldNumber = 8;

	private bool silent_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Function> Func => func_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Silent
	{
		get
		{
			return silent_;
		}
		set
		{
			silent_ = value;
		}
	}

	public static FuncOpenUpdateNotify Create()
	{
		return new FuncOpenUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FuncOpenUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FuncOpenUpdateNotify(FuncOpenUpdateNotify other)
		: this()
	{
		func_ = other.func_.Clone();
		silent_ = other.silent_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FuncOpenUpdateNotify Clone()
	{
		return new FuncOpenUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FuncOpenUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FuncOpenUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!func_.Equals(other.func_))
		{
			return false;
		}
		if (Silent != other.Silent)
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
		num ^= ((object)func_).GetHashCode();
		if (Silent)
		{
			num ^= Silent.GetHashCode();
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
		if (Silent)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(Silent);
		}
		func_.WriteTo(ref output, _repeated_func_codec);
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
		num += func_.CalculateSize(_repeated_func_codec);
		if (Silent)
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
	public void MergeFrom(FuncOpenUpdateNotify other)
	{
		if (other != null)
		{
			func_.Add((IEnumerable<Function>)other.func_);
			if (other.Silent)
			{
				Silent = other.Silent;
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
			case 64u:
				Silent = input.ReadBool();
				break;
			case 98u:
				func_.AddEntriesFrom(ref input, _repeated_func_codec);
				break;
			}
		}
	}
}
