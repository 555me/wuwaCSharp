using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RewardItemPackage : IMessage<RewardItemPackage>, IMessage, IEquatable<RewardItemPackage>, IDeepCloneable<RewardItemPackage>, IBufferMessage
{
	private static readonly MessageParser<RewardItemPackage> _parser = new MessageParser<RewardItemPackage>((Func<RewardItemPackage>)(() => new RewardItemPackage()));

	private UnknownFieldSet _unknownFields;

	public const int RewardItemFieldNumber = 1;

	private RewardItem rewardItem_;

	public const int RewardItemsFieldNumber = 2;

	private static readonly FieldCodec<RewardItem> _repeated_rewardItems_codec = FieldCodec.ForMessage<RewardItem>(18u, RewardItem.Parser);

	private readonly RepeatedField<RewardItem> rewardItems_ = new RepeatedField<RewardItem>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RewardItemPackage> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RewardItem RewardItem
	{
		get
		{
			return rewardItem_;
		}
		set
		{
			rewardItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RewardItem> RewardItems => rewardItems_;

	public static RewardItemPackage Create()
	{
		return new RewardItemPackage();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RewardItemPackage()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RewardItemPackage(RewardItemPackage other)
		: this()
	{
		rewardItem_ = ((other.rewardItem_ != null) ? other.rewardItem_.Clone() : null);
		rewardItems_ = other.rewardItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RewardItemPackage Clone()
	{
		return new RewardItemPackage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RewardItemPackage);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RewardItemPackage other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(RewardItem, other.RewardItem))
		{
			return false;
		}
		if (!rewardItems_.Equals(other.rewardItems_))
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
		if (rewardItem_ != null)
		{
			num ^= RewardItem.GetHashCode();
		}
		num ^= ((object)rewardItems_).GetHashCode();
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
		if (rewardItem_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)RewardItem);
		}
		rewardItems_.WriteTo(ref output, _repeated_rewardItems_codec);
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
		if (rewardItem_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RewardItem);
		}
		num += rewardItems_.CalculateSize(_repeated_rewardItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RewardItemPackage other)
	{
		if (other == null)
		{
			return;
		}
		if (other.rewardItem_ != null)
		{
			if (rewardItem_ == null)
			{
				RewardItem = new RewardItem();
			}
			RewardItem.MergeFrom(other.RewardItem);
		}
		rewardItems_.Add((IEnumerable<RewardItem>)other.rewardItems_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 10u:
				if (rewardItem_ == null)
				{
					RewardItem = new RewardItem();
				}
				input.ReadMessage((IMessage)(object)RewardItem);
				break;
			case 18u:
				rewardItems_.AddEntriesFrom(ref input, _repeated_rewardItems_codec);
				break;
			}
		}
	}
}
