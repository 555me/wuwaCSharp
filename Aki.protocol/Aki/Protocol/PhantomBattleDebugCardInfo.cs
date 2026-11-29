using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleDebugCardInfo : IMessage<PhantomBattleDebugCardInfo>, IMessage, IEquatable<PhantomBattleDebugCardInfo>, IDeepCloneable<PhantomBattleDebugCardInfo>, IBufferMessage
{
	private static readonly MessageParser<PhantomBattleDebugCardInfo> _parser = new MessageParser<PhantomBattleDebugCardInfo>((Func<PhantomBattleDebugCardInfo>)(() => new PhantomBattleDebugCardInfo()));

	private UnknownFieldSet _unknownFields;

	public const int PhantomBattleHandCardInfoFieldNumber = 1;

	private PhantomBattleHandCardInfo phantomBattleHandCardInfo_;

	public const int FightPowerFieldNumber = 2;

	private int fightPower_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhantomBattleDebugCardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleHandCardInfo PhantomBattleHandCardInfo
	{
		get
		{
			return phantomBattleHandCardInfo_;
		}
		set
		{
			phantomBattleHandCardInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FightPower
	{
		get
		{
			return fightPower_;
		}
		set
		{
			fightPower_ = value;
		}
	}

	public static PhantomBattleDebugCardInfo Create()
	{
		return new PhantomBattleDebugCardInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDebugCardInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDebugCardInfo(PhantomBattleDebugCardInfo other)
		: this()
	{
		phantomBattleHandCardInfo_ = ((other.phantomBattleHandCardInfo_ != null) ? other.phantomBattleHandCardInfo_.Clone() : null);
		fightPower_ = other.fightPower_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDebugCardInfo Clone()
	{
		return new PhantomBattleDebugCardInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleDebugCardInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleDebugCardInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(PhantomBattleHandCardInfo, other.PhantomBattleHandCardInfo))
		{
			return false;
		}
		if (FightPower != other.FightPower)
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
		if (phantomBattleHandCardInfo_ != null)
		{
			num ^= PhantomBattleHandCardInfo.GetHashCode();
		}
		if (FightPower != 0)
		{
			num ^= FightPower.GetHashCode();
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
		if (phantomBattleHandCardInfo_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)PhantomBattleHandCardInfo);
		}
		if (FightPower != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(FightPower);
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
		if (phantomBattleHandCardInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleHandCardInfo);
		}
		if (FightPower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FightPower);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleDebugCardInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.phantomBattleHandCardInfo_ != null)
		{
			if (phantomBattleHandCardInfo_ == null)
			{
				PhantomBattleHandCardInfo = new PhantomBattleHandCardInfo();
			}
			PhantomBattleHandCardInfo.MergeFrom(other.PhantomBattleHandCardInfo);
		}
		if (other.FightPower != 0)
		{
			FightPower = other.FightPower;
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
			case 10u:
				if (phantomBattleHandCardInfo_ == null)
				{
					PhantomBattleHandCardInfo = new PhantomBattleHandCardInfo();
				}
				input.ReadMessage((IMessage)(object)PhantomBattleHandCardInfo);
				break;
			case 16u:
				FightPower = input.ReadInt32();
				break;
			}
		}
	}
}
