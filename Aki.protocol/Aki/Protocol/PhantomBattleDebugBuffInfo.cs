using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleDebugBuffInfo : IMessage<PhantomBattleDebugBuffInfo>, IMessage, IEquatable<PhantomBattleDebugBuffInfo>, IDeepCloneable<PhantomBattleDebugBuffInfo>, IBufferMessage
{
	private static readonly MessageParser<PhantomBattleDebugBuffInfo> _parser = new MessageParser<PhantomBattleDebugBuffInfo>((Func<PhantomBattleDebugBuffInfo>)(() => new PhantomBattleDebugBuffInfo()));

	private UnknownFieldSet _unknownFields;

	public const int BuffUIdFieldNumber = 1;

	private int buffUId_;

	public const int BuffConfIdFieldNumber = 2;

	private int buffConfId_;

	public const int RemainRoundFieldNumber = 3;

	private int remainRound_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhantomBattleDebugBuffInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BuffUId
	{
		get
		{
			return buffUId_;
		}
		set
		{
			buffUId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BuffConfId
	{
		get
		{
			return buffConfId_;
		}
		set
		{
			buffConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RemainRound
	{
		get
		{
			return remainRound_;
		}
		set
		{
			remainRound_ = value;
		}
	}

	public static PhantomBattleDebugBuffInfo Create()
	{
		return new PhantomBattleDebugBuffInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDebugBuffInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDebugBuffInfo(PhantomBattleDebugBuffInfo other)
		: this()
	{
		buffUId_ = other.buffUId_;
		buffConfId_ = other.buffConfId_;
		remainRound_ = other.remainRound_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDebugBuffInfo Clone()
	{
		return new PhantomBattleDebugBuffInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleDebugBuffInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleDebugBuffInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BuffUId != other.BuffUId)
		{
			return false;
		}
		if (BuffConfId != other.BuffConfId)
		{
			return false;
		}
		if (RemainRound != other.RemainRound)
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
		if (BuffUId != 0)
		{
			num ^= BuffUId.GetHashCode();
		}
		if (BuffConfId != 0)
		{
			num ^= BuffConfId.GetHashCode();
		}
		if (RemainRound != 0)
		{
			num ^= RemainRound.GetHashCode();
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
		if (BuffUId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(BuffUId);
		}
		if (BuffConfId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(BuffConfId);
		}
		if (RemainRound != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RemainRound);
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
		if (BuffUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuffUId);
		}
		if (BuffConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuffConfId);
		}
		if (RemainRound != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RemainRound);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleDebugBuffInfo other)
	{
		if (other != null)
		{
			if (other.BuffUId != 0)
			{
				BuffUId = other.BuffUId;
			}
			if (other.BuffConfId != 0)
			{
				BuffConfId = other.BuffConfId;
			}
			if (other.RemainRound != 0)
			{
				RemainRound = other.RemainRound;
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
				BuffUId = input.ReadInt32();
				break;
			case 16u:
				BuffConfId = input.ReadInt32();
				break;
			case 24u:
				RemainRound = input.ReadInt32();
				break;
			}
		}
	}
}
