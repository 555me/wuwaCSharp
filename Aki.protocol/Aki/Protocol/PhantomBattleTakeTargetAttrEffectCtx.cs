using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleTakeTargetAttrEffectCtx : IMessage<PhantomBattleTakeTargetAttrEffectCtx>, IMessage, IEquatable<PhantomBattleTakeTargetAttrEffectCtx>, IDeepCloneable<PhantomBattleTakeTargetAttrEffectCtx>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TargetUidFieldNumber = 1;

	private int targetUid_;

	public const int TakeAttrInfoFieldNumber = 2;

	private NpcPhantomBattleCardAttrInfo takeAttrInfo_;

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
	public int TargetUid
	{
		get
		{
			return targetUid_;
		}
		set
		{
			targetUid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleCardAttrInfo TakeAttrInfo
	{
		get
		{
			return takeAttrInfo_;
		}
		set
		{
			takeAttrInfo_ = value;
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

	public static PhantomBattleTakeTargetAttrEffectCtx Create()
	{
		return new PhantomBattleTakeTargetAttrEffectCtx();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleTakeTargetAttrEffectCtx()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleTakeTargetAttrEffectCtx(PhantomBattleTakeTargetAttrEffectCtx other)
		: this()
	{
		targetUid_ = other.targetUid_;
		takeAttrInfo_ = ((other.takeAttrInfo_ != null) ? other.takeAttrInfo_.Clone() : null);
		camp_ = other.camp_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleTakeTargetAttrEffectCtx Clone()
	{
		return new PhantomBattleTakeTargetAttrEffectCtx(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleTakeTargetAttrEffectCtx);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleTakeTargetAttrEffectCtx other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetUid != other.TargetUid)
		{
			return false;
		}
		if (!object.Equals(TakeAttrInfo, other.TakeAttrInfo))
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
		if (TargetUid != 0)
		{
			num ^= TargetUid.GetHashCode();
		}
		if (takeAttrInfo_ != null)
		{
			num ^= TakeAttrInfo.GetHashCode();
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
		if (TargetUid != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TargetUid);
		}
		if (takeAttrInfo_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)TakeAttrInfo);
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
		if (TargetUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetUid);
		}
		if (takeAttrInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TakeAttrInfo);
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
	public void MergeFrom(PhantomBattleTakeTargetAttrEffectCtx other)
	{
		if (other == null)
		{
			return;
		}
		if (other.TargetUid != 0)
		{
			TargetUid = other.TargetUid;
		}
		if (other.takeAttrInfo_ != null)
		{
			if (takeAttrInfo_ == null)
			{
				TakeAttrInfo = new NpcPhantomBattleCardAttrInfo();
			}
			TakeAttrInfo.MergeFrom(other.TakeAttrInfo);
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
			case 8u:
				TargetUid = input.ReadInt32();
				break;
			case 18u:
				if (takeAttrInfo_ == null)
				{
					TakeAttrInfo = new NpcPhantomBattleCardAttrInfo();
				}
				input.ReadMessage((IMessage)(object)TakeAttrInfo);
				break;
			case 40u:
				Camp = (PhantomBattleEffectCardCamp)input.ReadEnum();
				break;
			}
		}
	}
}
