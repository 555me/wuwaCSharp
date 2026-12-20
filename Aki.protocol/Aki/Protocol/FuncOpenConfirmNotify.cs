using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FuncOpenConfirmNotify)]
public sealed class FuncOpenConfirmNotify : IMessage<FuncOpenConfirmNotify>, IMessage, IEquatable<FuncOpenConfirmNotify>, IDeepCloneable<FuncOpenConfirmNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FuncInfoFieldNumber = 3;

	private ByteString funcInfo_ = ByteString.Empty;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString FuncInfo
	{
		get
		{
			return funcInfo_;
		}
		set
		{
			funcInfo_ = ProtoPreconditions.CheckNotNull<ByteString>(value, "value");
		}
	}

	public static FuncOpenConfirmNotify Create()
	{
		return new FuncOpenConfirmNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FuncOpenConfirmNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FuncOpenConfirmNotify(FuncOpenConfirmNotify other)
		: this()
	{
		funcInfo_ = other.funcInfo_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FuncOpenConfirmNotify Clone()
	{
		return new FuncOpenConfirmNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FuncOpenConfirmNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FuncOpenConfirmNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FuncInfo != other.FuncInfo)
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
		if (FuncInfo.Length != 0)
		{
			num ^= ((object)FuncInfo).GetHashCode();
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
		if (FuncInfo.Length != 0)
		{
			output.WriteRawTag((byte)26);
			output.WriteBytes(FuncInfo);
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
		if (FuncInfo.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(FuncInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FuncOpenConfirmNotify other)
	{
		if (other != null)
		{
			if (other.FuncInfo.Length != 0)
			{
				FuncInfo = other.FuncInfo;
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
			if (num != 26)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				FuncInfo = input.ReadBytes();
			}
		}
	}
}
