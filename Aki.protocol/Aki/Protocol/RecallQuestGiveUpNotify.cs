using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RecallQuestGiveUpNotify)]
public sealed class RecallQuestGiveUpNotify : IMessage<RecallQuestGiveUpNotify>, IMessage, IEquatable<RecallQuestGiveUpNotify>, IDeepCloneable<RecallQuestGiveUpNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RecallQuestIdFieldNumber = 14;

	private int recallQuestId_;

	public const int TreeIncIdFieldNumber = 12;

	private long treeIncId_;

	public const int FlowIncIdsFieldNumber = 7;

	private static readonly FieldCodec<long> _repeated_flowIncIds_codec = FieldCodec.ForInt64(58u);

	private readonly RepeatedField<long> flowIncIds_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RecallQuestId
	{
		get
		{
			return recallQuestId_;
		}
		set
		{
			recallQuestId_ = value;
		}
	}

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> FlowIncIds => flowIncIds_;

	public static RecallQuestGiveUpNotify Create()
	{
		return new RecallQuestGiveUpNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallQuestGiveUpNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallQuestGiveUpNotify(RecallQuestGiveUpNotify other)
		: this()
	{
		recallQuestId_ = other.recallQuestId_;
		treeIncId_ = other.treeIncId_;
		flowIncIds_ = other.flowIncIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallQuestGiveUpNotify Clone()
	{
		return new RecallQuestGiveUpNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RecallQuestGiveUpNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RecallQuestGiveUpNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RecallQuestId != other.RecallQuestId)
		{
			return false;
		}
		if (TreeIncId != other.TreeIncId)
		{
			return false;
		}
		if (!flowIncIds_.Equals(other.flowIncIds_))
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
		if (RecallQuestId != 0)
		{
			num ^= RecallQuestId.GetHashCode();
		}
		if (TreeIncId != 0L)
		{
			num ^= TreeIncId.GetHashCode();
		}
		num ^= ((object)flowIncIds_).GetHashCode();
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
		flowIncIds_.WriteTo(ref output, _repeated_flowIncIds_codec);
		if (TreeIncId != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(TreeIncId);
		}
		if (RecallQuestId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(RecallQuestId);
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
		if (RecallQuestId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecallQuestId);
		}
		if (TreeIncId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TreeIncId);
		}
		num += flowIncIds_.CalculateSize(_repeated_flowIncIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RecallQuestGiveUpNotify other)
	{
		if (other != null)
		{
			if (other.RecallQuestId != 0)
			{
				RecallQuestId = other.RecallQuestId;
			}
			if (other.TreeIncId != 0L)
			{
				TreeIncId = other.TreeIncId;
			}
			flowIncIds_.Add((IEnumerable<long>)other.flowIncIds_);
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
			case 56u:
			case 58u:
				flowIncIds_.AddEntriesFrom(ref input, _repeated_flowIncIds_codec);
				break;
			case 96u:
				TreeIncId = input.ReadInt64();
				break;
			case 112u:
				RecallQuestId = input.ReadInt32();
				break;
			}
		}
	}
}
