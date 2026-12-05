using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ProtoKeyRequest)]
public sealed class ProtoKeyRequest : IMessage<ProtoKeyRequest>, IMessage, IEquatable<ProtoKeyRequest>, IDeepCloneable<ProtoKeyRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsLoginFieldNumber = 1;

	private bool isLogin_;

	public const int TraceIdFieldNumber = 2;

	private string traceId_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsLogin
	{
		get
		{
			return isLogin_;
		}
		set
		{
			isLogin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string TraceId
	{
		get
		{
			return traceId_;
		}
		set
		{
			traceId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static ProtoKeyRequest Create()
	{
		return new ProtoKeyRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ProtoKeyRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ProtoKeyRequest(ProtoKeyRequest other)
		: this()
	{
		isLogin_ = other.isLogin_;
		traceId_ = other.traceId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ProtoKeyRequest Clone()
	{
		return new ProtoKeyRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ProtoKeyRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ProtoKeyRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsLogin != other.IsLogin)
		{
			return false;
		}
		if (TraceId != other.TraceId)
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
		if (IsLogin)
		{
			num ^= IsLogin.GetHashCode();
		}
		if (TraceId.Length != 0)
		{
			num ^= TraceId.GetHashCode();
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
		if (IsLogin)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(IsLogin);
		}
		if (TraceId.Length != 0)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(TraceId);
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
		if (IsLogin)
		{
			num += 2;
		}
		if (TraceId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TraceId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ProtoKeyRequest other)
	{
		if (other != null)
		{
			if (other.IsLogin)
			{
				IsLogin = other.IsLogin;
			}
			if (other.TraceId.Length != 0)
			{
				TraceId = other.TraceId;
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
				IsLogin = input.ReadBool();
				break;
			case 18u:
				TraceId = input.ReadString();
				break;
			}
		}
	}
}
