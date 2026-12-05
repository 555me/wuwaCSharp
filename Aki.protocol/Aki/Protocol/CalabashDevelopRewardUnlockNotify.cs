using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.CalabashDevelopRewardUnlockNotify)]
public sealed class CalabashDevelopRewardUnlockNotify : IMessage<CalabashDevelopRewardUnlockNotify>, IMessage, IEquatable<CalabashDevelopRewardUnlockNotify>, IDeepCloneable<CalabashDevelopRewardUnlockNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UnlockedDevelopRewardFieldNumber = 7;

	private CalabashDevelopInfo unlockedDevelopReward_;

	public const int ItemIdFieldNumber = 13;

	private int itemId_;

	public const int IncrIdFieldNumber = 12;

	private int incrId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalabashDevelopInfo UnlockedDevelopReward
	{
		get
		{
			return unlockedDevelopReward_;
		}
		set
		{
			unlockedDevelopReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemId
	{
		get
		{
			return itemId_;
		}
		set
		{
			itemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IncrId
	{
		get
		{
			return incrId_;
		}
		set
		{
			incrId_ = value;
		}
	}

	public static CalabashDevelopRewardUnlockNotify Create()
	{
		return new CalabashDevelopRewardUnlockNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalabashDevelopRewardUnlockNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalabashDevelopRewardUnlockNotify(CalabashDevelopRewardUnlockNotify other)
		: this()
	{
		unlockedDevelopReward_ = ((other.unlockedDevelopReward_ != null) ? other.unlockedDevelopReward_.Clone() : null);
		itemId_ = other.itemId_;
		incrId_ = other.incrId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalabashDevelopRewardUnlockNotify Clone()
	{
		return new CalabashDevelopRewardUnlockNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CalabashDevelopRewardUnlockNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CalabashDevelopRewardUnlockNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(UnlockedDevelopReward, other.UnlockedDevelopReward))
		{
			return false;
		}
		if (ItemId != other.ItemId)
		{
			return false;
		}
		if (IncrId != other.IncrId)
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
		if (unlockedDevelopReward_ != null)
		{
			num ^= UnlockedDevelopReward.GetHashCode();
		}
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (IncrId != 0)
		{
			num ^= IncrId.GetHashCode();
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
		if (unlockedDevelopReward_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)UnlockedDevelopReward);
		}
		if (IncrId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(IncrId);
		}
		if (ItemId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(ItemId);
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
		if (unlockedDevelopReward_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UnlockedDevelopReward);
		}
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (IncrId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncrId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CalabashDevelopRewardUnlockNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.unlockedDevelopReward_ != null)
		{
			if (unlockedDevelopReward_ == null)
			{
				UnlockedDevelopReward = new CalabashDevelopInfo();
			}
			UnlockedDevelopReward.MergeFrom(other.UnlockedDevelopReward);
		}
		if (other.ItemId != 0)
		{
			ItemId = other.ItemId;
		}
		if (other.IncrId != 0)
		{
			IncrId = other.IncrId;
		}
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
			case 58u:
				if (unlockedDevelopReward_ == null)
				{
					UnlockedDevelopReward = new CalabashDevelopInfo();
				}
				input.ReadMessage((IMessage)(object)UnlockedDevelopReward);
				break;
			case 96u:
				IncrId = input.ReadInt32();
				break;
			case 104u:
				ItemId = input.ReadInt32();
				break;
			}
		}
	}
}
