using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleSlotInsteadRequest)]
public sealed class PhantomBattleSlotInsteadRequest : IMessage<PhantomBattleSlotInsteadRequest>, IMessage, IEquatable<PhantomBattleSlotInsteadRequest>, IDeepCloneable<PhantomBattleSlotInsteadRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int StartSlotIndexFieldNumber = 10;

	private int startSlotIndex_;

	public const int TargetSlotIndexFieldNumber = 5;

	private int targetSlotIndex_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StartSlotIndex
	{
		get
		{
			return startSlotIndex_;
		}
		set
		{
			startSlotIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetSlotIndex
	{
		get
		{
			return targetSlotIndex_;
		}
		set
		{
			targetSlotIndex_ = value;
		}
	}

	public static PhantomBattleSlotInsteadRequest Create()
	{
		return new PhantomBattleSlotInsteadRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSlotInsteadRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSlotInsteadRequest(PhantomBattleSlotInsteadRequest other)
		: this()
	{
		startSlotIndex_ = other.startSlotIndex_;
		targetSlotIndex_ = other.targetSlotIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSlotInsteadRequest Clone()
	{
		return new PhantomBattleSlotInsteadRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleSlotInsteadRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleSlotInsteadRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (StartSlotIndex != other.StartSlotIndex)
		{
			return false;
		}
		if (TargetSlotIndex != other.TargetSlotIndex)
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
		if (StartSlotIndex != 0)
		{
			num ^= StartSlotIndex.GetHashCode();
		}
		if (TargetSlotIndex != 0)
		{
			num ^= TargetSlotIndex.GetHashCode();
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
		if (TargetSlotIndex != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(TargetSlotIndex);
		}
		if (StartSlotIndex != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(StartSlotIndex);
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
		if (StartSlotIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartSlotIndex);
		}
		if (TargetSlotIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetSlotIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleSlotInsteadRequest other)
	{
		if (other != null)
		{
			if (other.StartSlotIndex != 0)
			{
				StartSlotIndex = other.StartSlotIndex;
			}
			if (other.TargetSlotIndex != 0)
			{
				TargetSlotIndex = other.TargetSlotIndex;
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
			case 40u:
				TargetSlotIndex = input.ReadInt32();
				break;
			case 80u:
				StartSlotIndex = input.ReadInt32();
				break;
			}
		}
	}
}
