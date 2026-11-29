using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NpcPhantomBattleEnterSlotInfo : IMessage<NpcPhantomBattleEnterSlotInfo>, IMessage, IEquatable<NpcPhantomBattleEnterSlotInfo>, IDeepCloneable<NpcPhantomBattleEnterSlotInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PhantomBattleFighterInfoFieldNumber = 1;

	private PhantomBattleFighterInfo phantomBattleFighterInfo_;

	public const int CurHandNumFieldNumber = 2;

	private int curHandNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleFighterInfo PhantomBattleFighterInfo
	{
		get
		{
			return phantomBattleFighterInfo_;
		}
		set
		{
			phantomBattleFighterInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurHandNum
	{
		get
		{
			return curHandNum_;
		}
		set
		{
			curHandNum_ = value;
		}
	}

	public static NpcPhantomBattleEnterSlotInfo Create()
	{
		return new NpcPhantomBattleEnterSlotInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleEnterSlotInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleEnterSlotInfo(NpcPhantomBattleEnterSlotInfo other)
		: this()
	{
		phantomBattleFighterInfo_ = ((other.phantomBattleFighterInfo_ != null) ? other.phantomBattleFighterInfo_.Clone() : null);
		curHandNum_ = other.curHandNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleEnterSlotInfo Clone()
	{
		return new NpcPhantomBattleEnterSlotInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NpcPhantomBattleEnterSlotInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NpcPhantomBattleEnterSlotInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(PhantomBattleFighterInfo, other.PhantomBattleFighterInfo))
		{
			return false;
		}
		if (CurHandNum != other.CurHandNum)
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
		if (phantomBattleFighterInfo_ != null)
		{
			num ^= PhantomBattleFighterInfo.GetHashCode();
		}
		if (CurHandNum != 0)
		{
			num ^= CurHandNum.GetHashCode();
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
		if (phantomBattleFighterInfo_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)PhantomBattleFighterInfo);
		}
		if (CurHandNum != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CurHandNum);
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
		if (phantomBattleFighterInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleFighterInfo);
		}
		if (CurHandNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurHandNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NpcPhantomBattleEnterSlotInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.phantomBattleFighterInfo_ != null)
		{
			if (phantomBattleFighterInfo_ == null)
			{
				PhantomBattleFighterInfo = new PhantomBattleFighterInfo();
			}
			PhantomBattleFighterInfo.MergeFrom(other.PhantomBattleFighterInfo);
		}
		if (other.CurHandNum != 0)
		{
			CurHandNum = other.CurHandNum;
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
				if (phantomBattleFighterInfo_ == null)
				{
					PhantomBattleFighterInfo = new PhantomBattleFighterInfo();
				}
				input.ReadMessage((IMessage)(object)PhantomBattleFighterInfo);
				break;
			case 16u:
				CurHandNum = input.ReadInt32();
				break;
			}
		}
	}
}
