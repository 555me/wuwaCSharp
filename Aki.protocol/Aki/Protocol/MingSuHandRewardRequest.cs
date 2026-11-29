using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MingSuHandRewardRequest)]
public sealed class MingSuHandRewardRequest : IMessage<MingSuHandRewardRequest>, IMessage, IEquatable<MingSuHandRewardRequest>, IDeepCloneable<MingSuHandRewardRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DragonPoolIdFieldNumber = 9;

	private int dragonPoolId_;

	public const int InteractEntityIdFieldNumber = 13;

	private long interactEntityId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DragonPoolId
	{
		get
		{
			return dragonPoolId_;
		}
		set
		{
			dragonPoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long InteractEntityId
	{
		get
		{
			return interactEntityId_;
		}
		set
		{
			interactEntityId_ = value;
		}
	}

	public static MingSuHandRewardRequest Create()
	{
		return new MingSuHandRewardRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MingSuHandRewardRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MingSuHandRewardRequest(MingSuHandRewardRequest other)
		: this()
	{
		dragonPoolId_ = other.dragonPoolId_;
		interactEntityId_ = other.interactEntityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MingSuHandRewardRequest Clone()
	{
		return new MingSuHandRewardRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MingSuHandRewardRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MingSuHandRewardRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DragonPoolId != other.DragonPoolId)
		{
			return false;
		}
		if (InteractEntityId != other.InteractEntityId)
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
		if (DragonPoolId != 0)
		{
			num ^= DragonPoolId.GetHashCode();
		}
		if (InteractEntityId != 0L)
		{
			num ^= InteractEntityId.GetHashCode();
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
		if (DragonPoolId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(DragonPoolId);
		}
		if (InteractEntityId != 0L)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt64(InteractEntityId);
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
		if (DragonPoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DragonPoolId);
		}
		if (InteractEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(InteractEntityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MingSuHandRewardRequest other)
	{
		if (other != null)
		{
			if (other.DragonPoolId != 0)
			{
				DragonPoolId = other.DragonPoolId;
			}
			if (other.InteractEntityId != 0L)
			{
				InteractEntityId = other.InteractEntityId;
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
			case 72u:
				DragonPoolId = input.ReadInt32();
				break;
			case 104u:
				InteractEntityId = input.ReadInt64();
				break;
			}
		}
	}
}
