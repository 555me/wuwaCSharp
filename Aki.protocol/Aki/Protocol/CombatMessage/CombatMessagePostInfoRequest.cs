using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.CombatMessage;

[NetMessage(EMessageId.CombatMessagePostInfoRequest)]
public sealed class CombatMessagePostInfoRequest : IMessage<CombatMessagePostInfoRequest>, IMessage, IEquatable<CombatMessagePostInfoRequest>, IDeepCloneable<CombatMessagePostInfoRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PostIdFieldNumber = 15;

	private ByteString postId_ = ByteString.Empty;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString PostId
	{
		get
		{
			return postId_;
		}
		set
		{
			postId_ = ProtoPreconditions.CheckNotNull<ByteString>(value, "value");
		}
	}

	public static CombatMessagePostInfoRequest Create()
	{
		return new CombatMessagePostInfoRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatMessagePostInfoRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatMessagePostInfoRequest(CombatMessagePostInfoRequest other)
		: this()
	{
		postId_ = other.postId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatMessagePostInfoRequest Clone()
	{
		return new CombatMessagePostInfoRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CombatMessagePostInfoRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CombatMessagePostInfoRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PostId != other.PostId)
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
		if (PostId.Length != 0)
		{
			num ^= ((object)PostId).GetHashCode();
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
		if (PostId.Length != 0)
		{
			output.WriteRawTag((byte)122);
			output.WriteBytes(PostId);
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
		if (PostId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(PostId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CombatMessagePostInfoRequest other)
	{
		if (other != null)
		{
			if (other.PostId.Length != 0)
			{
				PostId = other.PostId;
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
			if (num != 122)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				PostId = input.ReadBytes();
			}
		}
	}
}
