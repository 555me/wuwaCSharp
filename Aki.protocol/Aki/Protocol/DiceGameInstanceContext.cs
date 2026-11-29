using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameInstanceContext : IMessage<DiceGameInstanceContext>, IMessage, IEquatable<DiceGameInstanceContext>, IDeepCloneable<DiceGameInstanceContext>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BetAmountFieldNumber = 1;

	private int betAmount_;

	public const int LoadoutIndexFieldNumber = 2;

	private int loadoutIndex_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BetAmount
	{
		get
		{
			return betAmount_;
		}
		set
		{
			betAmount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LoadoutIndex
	{
		get
		{
			return loadoutIndex_;
		}
		set
		{
			loadoutIndex_ = value;
		}
	}

	public static DiceGameInstanceContext Create()
	{
		return new DiceGameInstanceContext();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameInstanceContext()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameInstanceContext(DiceGameInstanceContext other)
		: this()
	{
		betAmount_ = other.betAmount_;
		loadoutIndex_ = other.loadoutIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameInstanceContext Clone()
	{
		return new DiceGameInstanceContext(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameInstanceContext);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameInstanceContext other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BetAmount != other.BetAmount)
		{
			return false;
		}
		if (LoadoutIndex != other.LoadoutIndex)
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
		if (BetAmount != 0)
		{
			num ^= BetAmount.GetHashCode();
		}
		if (LoadoutIndex != 0)
		{
			num ^= LoadoutIndex.GetHashCode();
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
		if (BetAmount != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(BetAmount);
		}
		if (LoadoutIndex != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(LoadoutIndex);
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
		if (BetAmount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BetAmount);
		}
		if (LoadoutIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LoadoutIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameInstanceContext other)
	{
		if (other != null)
		{
			if (other.BetAmount != 0)
			{
				BetAmount = other.BetAmount;
			}
			if (other.LoadoutIndex != 0)
			{
				LoadoutIndex = other.LoadoutIndex;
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
				BetAmount = input.ReadInt32();
				break;
			case 16u:
				LoadoutIndex = input.ReadInt32();
				break;
			}
		}
	}
}
