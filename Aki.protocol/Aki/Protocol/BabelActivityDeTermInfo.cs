using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BabelActivityDeTermInfo : IMessage<BabelActivityDeTermInfo>, IMessage, IEquatable<BabelActivityDeTermInfo>, IDeepCloneable<BabelActivityDeTermInfo>, IBufferMessage
{
	private static readonly MessageParser<BabelActivityDeTermInfo> _parser = new MessageParser<BabelActivityDeTermInfo>((Func<BabelActivityDeTermInfo>)(() => new BabelActivityDeTermInfo()));

	private UnknownFieldSet _unknownFields;

	public const int DeTermIdFieldNumber = 1;

	private int deTermId_;

	public const int DifficultUnlockFieldNumber = 2;

	private bool difficultUnlock_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BabelActivityDeTermInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DeTermId
	{
		get
		{
			return deTermId_;
		}
		set
		{
			deTermId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DifficultUnlock
	{
		get
		{
			return difficultUnlock_;
		}
		set
		{
			difficultUnlock_ = value;
		}
	}

	public static BabelActivityDeTermInfo Create()
	{
		return new BabelActivityDeTermInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelActivityDeTermInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelActivityDeTermInfo(BabelActivityDeTermInfo other)
		: this()
	{
		deTermId_ = other.deTermId_;
		difficultUnlock_ = other.difficultUnlock_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelActivityDeTermInfo Clone()
	{
		return new BabelActivityDeTermInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BabelActivityDeTermInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BabelActivityDeTermInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DeTermId != other.DeTermId)
		{
			return false;
		}
		if (DifficultUnlock != other.DifficultUnlock)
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
		if (DeTermId != 0)
		{
			num ^= DeTermId.GetHashCode();
		}
		if (DifficultUnlock)
		{
			num ^= DifficultUnlock.GetHashCode();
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
		if (DeTermId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(DeTermId);
		}
		if (DifficultUnlock)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(DifficultUnlock);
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
		if (DeTermId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DeTermId);
		}
		if (DifficultUnlock)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BabelActivityDeTermInfo other)
	{
		if (other != null)
		{
			if (other.DeTermId != 0)
			{
				DeTermId = other.DeTermId;
			}
			if (other.DifficultUnlock)
			{
				DifficultUnlock = other.DifficultUnlock;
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
				DeTermId = input.ReadInt32();
				break;
			case 16u:
				DifficultUnlock = input.ReadBool();
				break;
			}
		}
	}
}
