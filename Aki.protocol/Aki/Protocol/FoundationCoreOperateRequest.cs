using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FoundationCoreOperateRequest)]
public sealed class FoundationCoreOperateRequest : IMessage<FoundationCoreOperateRequest>, IMessage, IEquatable<FoundationCoreOperateRequest>, IDeepCloneable<FoundationCoreOperateRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FoundationEntityIncIdFieldNumber = 4;

	private long foundationEntityIncId_;

	public const int IsTakeOutFieldNumber = 14;

	private bool isTakeOut_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FoundationEntityIncId
	{
		get
		{
			return foundationEntityIncId_;
		}
		set
		{
			foundationEntityIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsTakeOut
	{
		get
		{
			return isTakeOut_;
		}
		set
		{
			isTakeOut_ = value;
		}
	}

	public static FoundationCoreOperateRequest Create()
	{
		return new FoundationCoreOperateRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FoundationCoreOperateRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FoundationCoreOperateRequest(FoundationCoreOperateRequest other)
		: this()
	{
		foundationEntityIncId_ = other.foundationEntityIncId_;
		isTakeOut_ = other.isTakeOut_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FoundationCoreOperateRequest Clone()
	{
		return new FoundationCoreOperateRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FoundationCoreOperateRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FoundationCoreOperateRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FoundationEntityIncId != other.FoundationEntityIncId)
		{
			return false;
		}
		if (IsTakeOut != other.IsTakeOut)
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
		if (FoundationEntityIncId != 0L)
		{
			num ^= FoundationEntityIncId.GetHashCode();
		}
		if (IsTakeOut)
		{
			num ^= IsTakeOut.GetHashCode();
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
		if (FoundationEntityIncId != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(FoundationEntityIncId);
		}
		if (IsTakeOut)
		{
			output.WriteRawTag((byte)112);
			output.WriteBool(IsTakeOut);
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
		if (FoundationEntityIncId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FoundationEntityIncId);
		}
		if (IsTakeOut)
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
	public void MergeFrom(FoundationCoreOperateRequest other)
	{
		if (other != null)
		{
			if (other.FoundationEntityIncId != 0L)
			{
				FoundationEntityIncId = other.FoundationEntityIncId;
			}
			if (other.IsTakeOut)
			{
				IsTakeOut = other.IsTakeOut;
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
			case 32u:
				FoundationEntityIncId = input.ReadInt64();
				break;
			case 112u:
				IsTakeOut = input.ReadBool();
				break;
			}
		}
	}
}
