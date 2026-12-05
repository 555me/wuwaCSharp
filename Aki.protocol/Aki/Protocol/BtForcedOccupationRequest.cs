using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BtForcedOccupationRequest)]
public sealed class BtForcedOccupationRequest : IMessage<BtForcedOccupationRequest>, IMessage, IEquatable<BtForcedOccupationRequest>, IDeepCloneable<BtForcedOccupationRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TreeIncIdFieldNumber = 3;

	private long treeIncId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TreeIncId
	{
		get
		{
			return treeIncId_;
		}
		set
		{
			treeIncId_ = value;
		}
	}

	public static BtForcedOccupationRequest Create()
	{
		return new BtForcedOccupationRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BtForcedOccupationRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BtForcedOccupationRequest(BtForcedOccupationRequest other)
		: this()
	{
		treeIncId_ = other.treeIncId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BtForcedOccupationRequest Clone()
	{
		return new BtForcedOccupationRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BtForcedOccupationRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BtForcedOccupationRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TreeIncId != other.TreeIncId)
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
		if (TreeIncId != 0L)
		{
			num ^= TreeIncId.GetHashCode();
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
		if (TreeIncId != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(TreeIncId);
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
		if (TreeIncId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TreeIncId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BtForcedOccupationRequest other)
	{
		if (other != null)
		{
			if (other.TreeIncId != 0L)
			{
				TreeIncId = other.TreeIncId;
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
			if (num != 24)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				TreeIncId = input.ReadInt64();
			}
		}
	}
}
