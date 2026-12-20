using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FlagChallengeBoxExpNotify)]
public sealed class FlagChallengeBoxExpNotify : IMessage<FlagChallengeBoxExpNotify>, IMessage, IEquatable<FlagChallengeBoxExpNotify>, IDeepCloneable<FlagChallengeBoxExpNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ChallengeLevelIdFieldNumber = 2;

	private int challengeLevelId_;

	public const int BoxExpFieldNumber = 8;

	private int boxExp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChallengeLevelId
	{
		get
		{
			return challengeLevelId_;
		}
		set
		{
			challengeLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BoxExp
	{
		get
		{
			return boxExp_;
		}
		set
		{
			boxExp_ = value;
		}
	}

	public static FlagChallengeBoxExpNotify Create()
	{
		return new FlagChallengeBoxExpNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagChallengeBoxExpNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagChallengeBoxExpNotify(FlagChallengeBoxExpNotify other)
		: this()
	{
		challengeLevelId_ = other.challengeLevelId_;
		boxExp_ = other.boxExp_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagChallengeBoxExpNotify Clone()
	{
		return new FlagChallengeBoxExpNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FlagChallengeBoxExpNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FlagChallengeBoxExpNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ChallengeLevelId != other.ChallengeLevelId)
		{
			return false;
		}
		if (BoxExp != other.BoxExp)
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
		if (ChallengeLevelId != 0)
		{
			num ^= ChallengeLevelId.GetHashCode();
		}
		if (BoxExp != 0)
		{
			num ^= BoxExp.GetHashCode();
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
		if (ChallengeLevelId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ChallengeLevelId);
		}
		if (BoxExp != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(BoxExp);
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
		if (ChallengeLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeLevelId);
		}
		if (BoxExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BoxExp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FlagChallengeBoxExpNotify other)
	{
		if (other != null)
		{
			if (other.ChallengeLevelId != 0)
			{
				ChallengeLevelId = other.ChallengeLevelId;
			}
			if (other.BoxExp != 0)
			{
				BoxExp = other.BoxExp;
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
				ChallengeLevelId = input.ReadInt32();
				break;
			case 64u:
				BoxExp = input.ReadInt32();
				break;
			}
		}
	}
}
