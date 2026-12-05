using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ActiveDragonPoolRequest)]
public sealed class ActiveDragonPoolRequest : IMessage<ActiveDragonPoolRequest>, IMessage, IEquatable<ActiveDragonPoolRequest>, IDeepCloneable<ActiveDragonPoolRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DragonPoolIdFieldNumber = 6;

	private int dragonPoolId_;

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

	public static ActiveDragonPoolRequest Create()
	{
		return new ActiveDragonPoolRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActiveDragonPoolRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActiveDragonPoolRequest(ActiveDragonPoolRequest other)
		: this()
	{
		dragonPoolId_ = other.dragonPoolId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActiveDragonPoolRequest Clone()
	{
		return new ActiveDragonPoolRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ActiveDragonPoolRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ActiveDragonPoolRequest other)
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
			output.WriteRawTag((byte)48);
			output.WriteInt32(DragonPoolId);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ActiveDragonPoolRequest other)
	{
		if (other != null)
		{
			if (other.DragonPoolId != 0)
			{
				DragonPoolId = other.DragonPoolId;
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
			if (num != 48)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				DragonPoolId = input.ReadInt32();
			}
		}
	}
}
