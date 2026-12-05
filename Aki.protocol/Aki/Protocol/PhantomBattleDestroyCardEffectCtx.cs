using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleDestroyCardEffectCtx : IMessage<PhantomBattleDestroyCardEffectCtx>, IMessage, IEquatable<PhantomBattleDestroyCardEffectCtx>, IDeepCloneable<PhantomBattleDestroyCardEffectCtx>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PhantomBattleFighterInfoFieldNumber = 1;

	private PhantomBattleFighterInfo phantomBattleFighterInfo_;

	public const int CampFieldNumber = 5;

	private PhantomBattleEffectCardCamp camp_;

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
	public PhantomBattleEffectCardCamp Camp
	{
		get
		{
			return camp_;
		}
		set
		{
			camp_ = value;
		}
	}

	public static PhantomBattleDestroyCardEffectCtx Create()
	{
		return new PhantomBattleDestroyCardEffectCtx();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDestroyCardEffectCtx()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDestroyCardEffectCtx(PhantomBattleDestroyCardEffectCtx other)
		: this()
	{
		phantomBattleFighterInfo_ = ((other.phantomBattleFighterInfo_ != null) ? other.phantomBattleFighterInfo_.Clone() : null);
		camp_ = other.camp_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDestroyCardEffectCtx Clone()
	{
		return new PhantomBattleDestroyCardEffectCtx(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleDestroyCardEffectCtx);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleDestroyCardEffectCtx other)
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
		if (Camp != other.Camp)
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
		if (Camp != PhantomBattleEffectCardCamp.GamerFighterNpc)
		{
			num ^= Camp.GetHashCode();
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
		if (Camp != PhantomBattleEffectCardCamp.GamerFighterNpc)
		{
			output.WriteRawTag((byte)40);
			output.WriteEnum((int)Camp);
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
		if (Camp != PhantomBattleEffectCardCamp.GamerFighterNpc)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Camp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleDestroyCardEffectCtx other)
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
		if (other.Camp != PhantomBattleEffectCardCamp.GamerFighterNpc)
		{
			Camp = other.Camp;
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
			case 40u:
				Camp = (PhantomBattleEffectCardCamp)input.ReadEnum();
				break;
			}
		}
	}
}
