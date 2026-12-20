using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.CombatMessage;

[NetMessage(EMessageId.CombatMessagePrefixInfoResponse)]
public sealed class CombatMessagePrefixInfoResponse : IMessage<CombatMessagePrefixInfoResponse>, IMessage, IEquatable<CombatMessagePrefixInfoResponse>, IDeepCloneable<CombatMessagePrefixInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PrefixInfoFieldNumber = 12;

	private ByteString prefixInfo_ = ByteString.Empty;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString PrefixInfo
	{
		get
		{
			return prefixInfo_;
		}
		set
		{
			prefixInfo_ = ProtoPreconditions.CheckNotNull<ByteString>(value, "value");
		}
	}

	public static CombatMessagePrefixInfoResponse Create()
	{
		return new CombatMessagePrefixInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatMessagePrefixInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatMessagePrefixInfoResponse(CombatMessagePrefixInfoResponse other)
		: this()
	{
		prefixInfo_ = other.prefixInfo_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatMessagePrefixInfoResponse Clone()
	{
		return new CombatMessagePrefixInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CombatMessagePrefixInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CombatMessagePrefixInfoResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PrefixInfo != other.PrefixInfo)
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
		if (PrefixInfo.Length != 0)
		{
			num ^= ((object)PrefixInfo).GetHashCode();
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
		if (PrefixInfo.Length != 0)
		{
			output.WriteRawTag((byte)98);
			output.WriteBytes(PrefixInfo);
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
		if (PrefixInfo.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(PrefixInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CombatMessagePrefixInfoResponse other)
	{
		if (other != null)
		{
			if (other.PrefixInfo.Length != 0)
			{
				PrefixInfo = other.PrefixInfo;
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
			if (num != 98)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				PrefixInfo = input.ReadBytes();
			}
		}
	}
}
