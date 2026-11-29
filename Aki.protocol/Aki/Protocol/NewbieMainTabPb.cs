using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NewbieMainTabPb : IMessage<NewbieMainTabPb>, IMessage, IEquatable<NewbieMainTabPb>, IDeepCloneable<NewbieMainTabPb>, IBufferMessage
{
	private static readonly MessageParser<NewbieMainTabPb> _parser = new MessageParser<NewbieMainTabPb>((Func<NewbieMainTabPb>)(() => new NewbieMainTabPb()));

	private UnknownFieldSet _unknownFields;

	public const int TabIdFieldNumber = 1;

	private int tabId_;

	public const int CompletedTaskIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_completedTaskIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> completedTaskIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NewbieMainTabPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TabId
	{
		get
		{
			return tabId_;
		}
		set
		{
			tabId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> CompletedTaskIds => completedTaskIds_;

	public static NewbieMainTabPb Create()
	{
		return new NewbieMainTabPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieMainTabPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieMainTabPb(NewbieMainTabPb other)
		: this()
	{
		tabId_ = other.tabId_;
		completedTaskIds_ = other.completedTaskIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieMainTabPb Clone()
	{
		return new NewbieMainTabPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewbieMainTabPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewbieMainTabPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TabId != other.TabId)
		{
			return false;
		}
		if (!completedTaskIds_.Equals(other.completedTaskIds_))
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
		if (TabId != 0)
		{
			num ^= TabId.GetHashCode();
		}
		num ^= ((object)completedTaskIds_).GetHashCode();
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
		if (TabId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TabId);
		}
		completedTaskIds_.WriteTo(ref output, _repeated_completedTaskIds_codec);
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
		if (TabId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TabId);
		}
		num += completedTaskIds_.CalculateSize(_repeated_completedTaskIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewbieMainTabPb other)
	{
		if (other != null)
		{
			if (other.TabId != 0)
			{
				TabId = other.TabId;
			}
			completedTaskIds_.Add((IEnumerable<int>)other.completedTaskIds_);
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
				TabId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				completedTaskIds_.AddEntriesFrom(ref input, _repeated_completedTaskIds_codec);
				break;
			}
		}
	}
}
