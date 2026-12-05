using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.KurotatoUpgradeRewardSelectRequest)]
public sealed class KurotatoUpgradeRewardSelectRequest : IMessage<KurotatoUpgradeRewardSelectRequest>, IMessage, IEquatable<KurotatoUpgradeRewardSelectRequest>, IDeepCloneable<KurotatoUpgradeRewardSelectRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SelectionIdFieldNumber = 14;

	private int selectionId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SelectionId
	{
		get
		{
			return selectionId_;
		}
		set
		{
			selectionId_ = value;
		}
	}

	public static KurotatoUpgradeRewardSelectRequest Create()
	{
		return new KurotatoUpgradeRewardSelectRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoUpgradeRewardSelectRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoUpgradeRewardSelectRequest(KurotatoUpgradeRewardSelectRequest other)
		: this()
	{
		selectionId_ = other.selectionId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoUpgradeRewardSelectRequest Clone()
	{
		return new KurotatoUpgradeRewardSelectRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KurotatoUpgradeRewardSelectRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KurotatoUpgradeRewardSelectRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SelectionId != other.SelectionId)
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
		if (SelectionId != 0)
		{
			num ^= SelectionId.GetHashCode();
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
		if (SelectionId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(SelectionId);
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
		if (SelectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectionId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KurotatoUpgradeRewardSelectRequest other)
	{
		if (other != null)
		{
			if (other.SelectionId != 0)
			{
				SelectionId = other.SelectionId;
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
			if (num != 112)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				SelectionId = input.ReadInt32();
			}
		}
	}
}
