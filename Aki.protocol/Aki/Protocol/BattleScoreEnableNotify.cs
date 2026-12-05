using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BattleScoreEnableNotify)]
public sealed class BattleScoreEnableNotify : IMessage<BattleScoreEnableNotify>, IMessage, IEquatable<BattleScoreEnableNotify>, IDeepCloneable<BattleScoreEnableNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BattleScoreConfIdFieldNumber = 6;

	private int battleScoreConfId_;

	public const int EnableFieldNumber = 14;

	private bool enable_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BattleScoreConfId
	{
		get
		{
			return battleScoreConfId_;
		}
		set
		{
			battleScoreConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Enable
	{
		get
		{
			return enable_;
		}
		set
		{
			enable_ = value;
		}
	}

	public static BattleScoreEnableNotify Create()
	{
		return new BattleScoreEnableNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleScoreEnableNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleScoreEnableNotify(BattleScoreEnableNotify other)
		: this()
	{
		battleScoreConfId_ = other.battleScoreConfId_;
		enable_ = other.enable_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleScoreEnableNotify Clone()
	{
		return new BattleScoreEnableNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BattleScoreEnableNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BattleScoreEnableNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BattleScoreConfId != other.BattleScoreConfId)
		{
			return false;
		}
		if (Enable != other.Enable)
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
		if (BattleScoreConfId != 0)
		{
			num ^= BattleScoreConfId.GetHashCode();
		}
		if (Enable)
		{
			num ^= Enable.GetHashCode();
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
		if (BattleScoreConfId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(BattleScoreConfId);
		}
		if (Enable)
		{
			output.WriteRawTag((byte)112);
			output.WriteBool(Enable);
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
		if (BattleScoreConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleScoreConfId);
		}
		if (Enable)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BattleScoreEnableNotify other)
	{
		if (other != null)
		{
			if (other.BattleScoreConfId != 0)
			{
				BattleScoreConfId = other.BattleScoreConfId;
			}
			if (other.Enable)
			{
				Enable = other.Enable;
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
			case 48u:
				BattleScoreConfId = input.ReadInt32();
				break;
			case 112u:
				Enable = input.ReadBool();
				break;
			}
		}
	}
}
