using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FlagChallengeTempRoleLevelNotify)]
public sealed class FlagChallengeTempRoleLevelNotify : IMessage<FlagChallengeTempRoleLevelNotify>, IMessage, IEquatable<FlagChallengeTempRoleLevelNotify>, IDeepCloneable<FlagChallengeTempRoleLevelNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ChallengeLevelIdFieldNumber = 14;

	private int challengeLevelId_;

	public const int FlagChallengeRoleLevelInfoFieldNumber = 8;

	private FlagChallengeRoleLevelInfo flagChallengeRoleLevelInfo_;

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
	public FlagChallengeRoleLevelInfo FlagChallengeRoleLevelInfo
	{
		get
		{
			return flagChallengeRoleLevelInfo_;
		}
		set
		{
			flagChallengeRoleLevelInfo_ = value;
		}
	}

	public static FlagChallengeTempRoleLevelNotify Create()
	{
		return new FlagChallengeTempRoleLevelNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagChallengeTempRoleLevelNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagChallengeTempRoleLevelNotify(FlagChallengeTempRoleLevelNotify other)
		: this()
	{
		challengeLevelId_ = other.challengeLevelId_;
		flagChallengeRoleLevelInfo_ = ((other.flagChallengeRoleLevelInfo_ != null) ? other.flagChallengeRoleLevelInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagChallengeTempRoleLevelNotify Clone()
	{
		return new FlagChallengeTempRoleLevelNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FlagChallengeTempRoleLevelNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FlagChallengeTempRoleLevelNotify other)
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
		if (!object.Equals(FlagChallengeRoleLevelInfo, other.FlagChallengeRoleLevelInfo))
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
		if (flagChallengeRoleLevelInfo_ != null)
		{
			num ^= FlagChallengeRoleLevelInfo.GetHashCode();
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
		if (flagChallengeRoleLevelInfo_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)FlagChallengeRoleLevelInfo);
		}
		if (ChallengeLevelId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(ChallengeLevelId);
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
		if (flagChallengeRoleLevelInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FlagChallengeRoleLevelInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FlagChallengeTempRoleLevelNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ChallengeLevelId != 0)
		{
			ChallengeLevelId = other.ChallengeLevelId;
		}
		if (other.flagChallengeRoleLevelInfo_ != null)
		{
			if (flagChallengeRoleLevelInfo_ == null)
			{
				FlagChallengeRoleLevelInfo = new FlagChallengeRoleLevelInfo();
			}
			FlagChallengeRoleLevelInfo.MergeFrom(other.FlagChallengeRoleLevelInfo);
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
			case 66u:
				if (flagChallengeRoleLevelInfo_ == null)
				{
					FlagChallengeRoleLevelInfo = new FlagChallengeRoleLevelInfo();
				}
				input.ReadMessage((IMessage)(object)FlagChallengeRoleLevelInfo);
				break;
			case 112u:
				ChallengeLevelId = input.ReadInt32();
				break;
			}
		}
	}
}
