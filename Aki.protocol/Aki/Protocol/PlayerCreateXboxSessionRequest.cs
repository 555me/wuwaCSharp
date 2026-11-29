using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PlayerCreateXboxSessionRequest)]
public sealed class PlayerCreateXboxSessionRequest : IMessage<PlayerCreateXboxSessionRequest>, IMessage, IEquatable<PlayerCreateXboxSessionRequest>, IDeepCloneable<PlayerCreateXboxSessionRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int XboxSessionIdFieldNumber = 2;

	private string xboxSessionId_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string XboxSessionId
	{
		get
		{
			return xboxSessionId_;
		}
		set
		{
			xboxSessionId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static PlayerCreateXboxSessionRequest Create()
	{
		return new PlayerCreateXboxSessionRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerCreateXboxSessionRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerCreateXboxSessionRequest(PlayerCreateXboxSessionRequest other)
		: this()
	{
		xboxSessionId_ = other.xboxSessionId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerCreateXboxSessionRequest Clone()
	{
		return new PlayerCreateXboxSessionRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerCreateXboxSessionRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerCreateXboxSessionRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (XboxSessionId != other.XboxSessionId)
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
		if (XboxSessionId.Length != 0)
		{
			num ^= XboxSessionId.GetHashCode();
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
		if (XboxSessionId.Length != 0)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(XboxSessionId);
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
		if (XboxSessionId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(XboxSessionId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlayerCreateXboxSessionRequest other)
	{
		if (other != null)
		{
			if (other.XboxSessionId.Length != 0)
			{
				XboxSessionId = other.XboxSessionId;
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
			if (num != 18)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				XboxSessionId = input.ReadString();
			}
		}
	}
}
