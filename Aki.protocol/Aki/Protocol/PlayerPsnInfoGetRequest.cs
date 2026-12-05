using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PlayerPsnInfoGetRequest)]
public sealed class PlayerPsnInfoGetRequest : IMessage<PlayerPsnInfoGetRequest>, IMessage, IEquatable<PlayerPsnInfoGetRequest>, IDeepCloneable<PlayerPsnInfoGetRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PsnOnlineIdFieldNumber = 13;

	private string psnOnlineId_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PsnOnlineId
	{
		get
		{
			return psnOnlineId_;
		}
		set
		{
			psnOnlineId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static PlayerPsnInfoGetRequest Create()
	{
		return new PlayerPsnInfoGetRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerPsnInfoGetRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerPsnInfoGetRequest(PlayerPsnInfoGetRequest other)
		: this()
	{
		psnOnlineId_ = other.psnOnlineId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerPsnInfoGetRequest Clone()
	{
		return new PlayerPsnInfoGetRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerPsnInfoGetRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerPsnInfoGetRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PsnOnlineId != other.PsnOnlineId)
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
		if (PsnOnlineId.Length != 0)
		{
			num ^= PsnOnlineId.GetHashCode();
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
		if (PsnOnlineId.Length != 0)
		{
			output.WriteRawTag((byte)106);
			output.WriteString(PsnOnlineId);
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
		if (PsnOnlineId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PsnOnlineId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlayerPsnInfoGetRequest other)
	{
		if (other != null)
		{
			if (other.PsnOnlineId.Length != 0)
			{
				PsnOnlineId = other.PsnOnlineId;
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
			if (num != 106)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				PsnOnlineId = input.ReadString();
			}
		}
	}
}
