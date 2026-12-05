using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MoraleInfoNotify)]
public sealed class MoraleInfoNotify : IMessage<MoraleInfoNotify>, IMessage, IEquatable<MoraleInfoNotify>, IDeepCloneable<MoraleInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 13;

	private int playerId_;

	public const int IsStartFieldNumber = 8;

	private bool isStart_;

	public const int MoraleConfigIdFieldNumber = 12;

	private int moraleConfigId_;

	public const int IndomitableLevelFieldNumber = 6;

	private int indomitableLevel_;

	public const int KeepMoraleLevelFieldNumber = 9;

	private int keepMoraleLevel_;

	public const int KeepMoraleExpFieldNumber = 15;

	private int keepMoraleExp_;

	public const int TempMoraleLevelFieldNumber = 14;

	private int tempMoraleLevel_;

	public const int TempMoraleExpFieldNumber = 3;

	private int tempMoraleExp_;

	public const int ExpRatioFieldNumber = 10;

	private int expRatio_;

	public const int ReasonFieldNumber = 2;

	private int reason_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsStart
	{
		get
		{
			return isStart_;
		}
		set
		{
			isStart_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MoraleConfigId
	{
		get
		{
			return moraleConfigId_;
		}
		set
		{
			moraleConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IndomitableLevel
	{
		get
		{
			return indomitableLevel_;
		}
		set
		{
			indomitableLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int KeepMoraleLevel
	{
		get
		{
			return keepMoraleLevel_;
		}
		set
		{
			keepMoraleLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int KeepMoraleExp
	{
		get
		{
			return keepMoraleExp_;
		}
		set
		{
			keepMoraleExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TempMoraleLevel
	{
		get
		{
			return tempMoraleLevel_;
		}
		set
		{
			tempMoraleLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TempMoraleExp
	{
		get
		{
			return tempMoraleExp_;
		}
		set
		{
			tempMoraleExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ExpRatio
	{
		get
		{
			return expRatio_;
		}
		set
		{
			expRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Reason
	{
		get
		{
			return reason_;
		}
		set
		{
			reason_ = value;
		}
	}

	public static MoraleInfoNotify Create()
	{
		return new MoraleInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoraleInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoraleInfoNotify(MoraleInfoNotify other)
		: this()
	{
		playerId_ = other.playerId_;
		isStart_ = other.isStart_;
		moraleConfigId_ = other.moraleConfigId_;
		indomitableLevel_ = other.indomitableLevel_;
		keepMoraleLevel_ = other.keepMoraleLevel_;
		keepMoraleExp_ = other.keepMoraleExp_;
		tempMoraleLevel_ = other.tempMoraleLevel_;
		tempMoraleExp_ = other.tempMoraleExp_;
		expRatio_ = other.expRatio_;
		reason_ = other.reason_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoraleInfoNotify Clone()
	{
		return new MoraleInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MoraleInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MoraleInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (IsStart != other.IsStart)
		{
			return false;
		}
		if (MoraleConfigId != other.MoraleConfigId)
		{
			return false;
		}
		if (IndomitableLevel != other.IndomitableLevel)
		{
			return false;
		}
		if (KeepMoraleLevel != other.KeepMoraleLevel)
		{
			return false;
		}
		if (KeepMoraleExp != other.KeepMoraleExp)
		{
			return false;
		}
		if (TempMoraleLevel != other.TempMoraleLevel)
		{
			return false;
		}
		if (TempMoraleExp != other.TempMoraleExp)
		{
			return false;
		}
		if (ExpRatio != other.ExpRatio)
		{
			return false;
		}
		if (Reason != other.Reason)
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
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (IsStart)
		{
			num ^= IsStart.GetHashCode();
		}
		if (MoraleConfigId != 0)
		{
			num ^= MoraleConfigId.GetHashCode();
		}
		if (IndomitableLevel != 0)
		{
			num ^= IndomitableLevel.GetHashCode();
		}
		if (KeepMoraleLevel != 0)
		{
			num ^= KeepMoraleLevel.GetHashCode();
		}
		if (KeepMoraleExp != 0)
		{
			num ^= KeepMoraleExp.GetHashCode();
		}
		if (TempMoraleLevel != 0)
		{
			num ^= TempMoraleLevel.GetHashCode();
		}
		if (TempMoraleExp != 0)
		{
			num ^= TempMoraleExp.GetHashCode();
		}
		if (ExpRatio != 0)
		{
			num ^= ExpRatio.GetHashCode();
		}
		if (Reason != 0)
		{
			num ^= Reason.GetHashCode();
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
		if (Reason != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Reason);
		}
		if (TempMoraleExp != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(TempMoraleExp);
		}
		if (IndomitableLevel != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(IndomitableLevel);
		}
		if (IsStart)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(IsStart);
		}
		if (KeepMoraleLevel != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(KeepMoraleLevel);
		}
		if (ExpRatio != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(ExpRatio);
		}
		if (MoraleConfigId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(MoraleConfigId);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(PlayerId);
		}
		if (TempMoraleLevel != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(TempMoraleLevel);
		}
		if (KeepMoraleExp != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(KeepMoraleExp);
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
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (IsStart)
		{
			num += 2;
		}
		if (MoraleConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MoraleConfigId);
		}
		if (IndomitableLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IndomitableLevel);
		}
		if (KeepMoraleLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KeepMoraleLevel);
		}
		if (KeepMoraleExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KeepMoraleExp);
		}
		if (TempMoraleLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TempMoraleLevel);
		}
		if (TempMoraleExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TempMoraleExp);
		}
		if (ExpRatio != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExpRatio);
		}
		if (Reason != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reason);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MoraleInfoNotify other)
	{
		if (other != null)
		{
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			if (other.IsStart)
			{
				IsStart = other.IsStart;
			}
			if (other.MoraleConfigId != 0)
			{
				MoraleConfigId = other.MoraleConfigId;
			}
			if (other.IndomitableLevel != 0)
			{
				IndomitableLevel = other.IndomitableLevel;
			}
			if (other.KeepMoraleLevel != 0)
			{
				KeepMoraleLevel = other.KeepMoraleLevel;
			}
			if (other.KeepMoraleExp != 0)
			{
				KeepMoraleExp = other.KeepMoraleExp;
			}
			if (other.TempMoraleLevel != 0)
			{
				TempMoraleLevel = other.TempMoraleLevel;
			}
			if (other.TempMoraleExp != 0)
			{
				TempMoraleExp = other.TempMoraleExp;
			}
			if (other.ExpRatio != 0)
			{
				ExpRatio = other.ExpRatio;
			}
			if (other.Reason != 0)
			{
				Reason = other.Reason;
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
			case 16u:
				Reason = input.ReadInt32();
				break;
			case 24u:
				TempMoraleExp = input.ReadInt32();
				break;
			case 48u:
				IndomitableLevel = input.ReadInt32();
				break;
			case 64u:
				IsStart = input.ReadBool();
				break;
			case 72u:
				KeepMoraleLevel = input.ReadInt32();
				break;
			case 80u:
				ExpRatio = input.ReadInt32();
				break;
			case 96u:
				MoraleConfigId = input.ReadInt32();
				break;
			case 104u:
				PlayerId = input.ReadInt32();
				break;
			case 112u:
				TempMoraleLevel = input.ReadInt32();
				break;
			case 120u:
				KeepMoraleExp = input.ReadInt32();
				break;
			}
		}
	}
}
