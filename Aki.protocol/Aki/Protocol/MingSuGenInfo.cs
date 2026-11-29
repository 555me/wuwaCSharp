using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MingSuGenInfo : IMessage<MingSuGenInfo>, IMessage, IEquatable<MingSuGenInfo>, IDeepCloneable<MingSuGenInfo>, IBufferMessage
{
	private static readonly MessageParser<MingSuGenInfo> _parser = new MessageParser<MingSuGenInfo>((Func<MingSuGenInfo>)(() => new MingSuGenInfo()));

	private UnknownFieldSet _unknownFields;

	public const int CreatureGenIDFieldNumber = 1;

	private long creatureGenID_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MingSuGenInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CreatureGenID
	{
		get
		{
			return creatureGenID_;
		}
		set
		{
			creatureGenID_ = value;
		}
	}

	public static MingSuGenInfo Create()
	{
		return new MingSuGenInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MingSuGenInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MingSuGenInfo(MingSuGenInfo other)
		: this()
	{
		creatureGenID_ = other.creatureGenID_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MingSuGenInfo Clone()
	{
		return new MingSuGenInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MingSuGenInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MingSuGenInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CreatureGenID != other.CreatureGenID)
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
		if (CreatureGenID != 0L)
		{
			num ^= CreatureGenID.GetHashCode();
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
		if (CreatureGenID != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(CreatureGenID);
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
		if (CreatureGenID != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CreatureGenID);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MingSuGenInfo other)
	{
		if (other != null)
		{
			if (other.CreatureGenID != 0L)
			{
				CreatureGenID = other.CreatureGenID;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				CreatureGenID = input.ReadInt64();
			}
		}
	}
}
