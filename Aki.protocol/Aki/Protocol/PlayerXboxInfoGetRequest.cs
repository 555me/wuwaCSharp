using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PlayerXboxInfoGetRequest)]
public sealed class PlayerXboxInfoGetRequest : IMessage<PlayerXboxInfoGetRequest>, IMessage, IEquatable<PlayerXboxInfoGetRequest>, IDeepCloneable<PlayerXboxInfoGetRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int XboxOnlineIdFieldNumber = 14;

	private string xboxOnlineId_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string XboxOnlineId
	{
		get
		{
			return xboxOnlineId_;
		}
		set
		{
			xboxOnlineId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static PlayerXboxInfoGetRequest Create()
	{
		return new PlayerXboxInfoGetRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerXboxInfoGetRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerXboxInfoGetRequest(PlayerXboxInfoGetRequest other)
		: this()
	{
		xboxOnlineId_ = other.xboxOnlineId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerXboxInfoGetRequest Clone()
	{
		return new PlayerXboxInfoGetRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerXboxInfoGetRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerXboxInfoGetRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (XboxOnlineId != other.XboxOnlineId)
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
		if (XboxOnlineId.Length != 0)
		{
			num ^= XboxOnlineId.GetHashCode();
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
		if (XboxOnlineId.Length != 0)
		{
			output.WriteRawTag((byte)114);
			output.WriteString(XboxOnlineId);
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
		if (XboxOnlineId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(XboxOnlineId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlayerXboxInfoGetRequest other)
	{
		if (other != null)
		{
			if (other.XboxOnlineId.Length != 0)
			{
				XboxOnlineId = other.XboxOnlineId;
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
			if (num != 114)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				XboxOnlineId = input.ReadString();
			}
		}
	}
}
