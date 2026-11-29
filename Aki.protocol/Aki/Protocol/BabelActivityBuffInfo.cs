using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BabelActivityBuffInfo : IMessage<BabelActivityBuffInfo>, IMessage, IEquatable<BabelActivityBuffInfo>, IDeepCloneable<BabelActivityBuffInfo>, IBufferMessage
{
	private static readonly MessageParser<BabelActivityBuffInfo> _parser = new MessageParser<BabelActivityBuffInfo>((Func<BabelActivityBuffInfo>)(() => new BabelActivityBuffInfo()));

	private UnknownFieldSet _unknownFields;

	public const int BabelBuffIdFieldNumber = 1;

	private int babelBuffId_;

	public const int DifficultUnlockFieldNumber = 2;

	private bool difficultUnlock_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BabelActivityBuffInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BabelBuffId
	{
		get
		{
			return babelBuffId_;
		}
		set
		{
			babelBuffId_ = value;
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

	public static BabelActivityBuffInfo Create()
	{
		return new BabelActivityBuffInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelActivityBuffInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelActivityBuffInfo(BabelActivityBuffInfo other)
		: this()
	{
		babelBuffId_ = other.babelBuffId_;
		difficultUnlock_ = other.difficultUnlock_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelActivityBuffInfo Clone()
	{
		return new BabelActivityBuffInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BabelActivityBuffInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BabelActivityBuffInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BabelBuffId != other.BabelBuffId)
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
		if (BabelBuffId != 0)
		{
			num ^= BabelBuffId.GetHashCode();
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
		if (BabelBuffId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(BabelBuffId);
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
		if (BabelBuffId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BabelBuffId);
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
	public void MergeFrom(BabelActivityBuffInfo other)
	{
		if (other != null)
		{
			if (other.BabelBuffId != 0)
			{
				BabelBuffId = other.BabelBuffId;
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
				BabelBuffId = input.ReadInt32();
				break;
			case 16u:
				DifficultUnlock = input.ReadBool();
				break;
			}
		}
	}
}
