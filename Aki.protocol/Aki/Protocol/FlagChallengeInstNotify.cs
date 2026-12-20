using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FlagChallengeInstNotify)]
public sealed class FlagChallengeInstNotify : IMessage<FlagChallengeInstNotify>, IMessage, IEquatable<FlagChallengeInstNotify>, IDeepCloneable<FlagChallengeInstNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ChallengeLevelIdFieldNumber = 15;

	private int challengeLevelId_;

	public const int FlagChallengePerRoleLevelInfoFieldNumber = 13;

	private FlagChallengeRoleLevelInfo flagChallengePerRoleLevelInfo_;

	public const int FlagChallengeTempRoleLevelInfoFieldNumber = 11;

	private FlagChallengeRoleLevelInfo flagChallengeTempRoleLevelInfo_;

	public const int BoxExpFieldNumber = 14;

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
	public FlagChallengeRoleLevelInfo FlagChallengePerRoleLevelInfo
	{
		get
		{
			return flagChallengePerRoleLevelInfo_;
		}
		set
		{
			flagChallengePerRoleLevelInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagChallengeRoleLevelInfo FlagChallengeTempRoleLevelInfo
	{
		get
		{
			return flagChallengeTempRoleLevelInfo_;
		}
		set
		{
			flagChallengeTempRoleLevelInfo_ = value;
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

	public static FlagChallengeInstNotify Create()
	{
		return new FlagChallengeInstNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagChallengeInstNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagChallengeInstNotify(FlagChallengeInstNotify other)
		: this()
	{
		challengeLevelId_ = other.challengeLevelId_;
		flagChallengePerRoleLevelInfo_ = ((other.flagChallengePerRoleLevelInfo_ != null) ? other.flagChallengePerRoleLevelInfo_.Clone() : null);
		flagChallengeTempRoleLevelInfo_ = ((other.flagChallengeTempRoleLevelInfo_ != null) ? other.flagChallengeTempRoleLevelInfo_.Clone() : null);
		boxExp_ = other.boxExp_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagChallengeInstNotify Clone()
	{
		return new FlagChallengeInstNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FlagChallengeInstNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FlagChallengeInstNotify other)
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
		if (!object.Equals(FlagChallengePerRoleLevelInfo, other.FlagChallengePerRoleLevelInfo))
		{
			return false;
		}
		if (!object.Equals(FlagChallengeTempRoleLevelInfo, other.FlagChallengeTempRoleLevelInfo))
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
		if (flagChallengePerRoleLevelInfo_ != null)
		{
			num ^= FlagChallengePerRoleLevelInfo.GetHashCode();
		}
		if (flagChallengeTempRoleLevelInfo_ != null)
		{
			num ^= FlagChallengeTempRoleLevelInfo.GetHashCode();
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
		if (flagChallengeTempRoleLevelInfo_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)FlagChallengeTempRoleLevelInfo);
		}
		if (flagChallengePerRoleLevelInfo_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)FlagChallengePerRoleLevelInfo);
		}
		if (BoxExp != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(BoxExp);
		}
		if (ChallengeLevelId != 0)
		{
			output.WriteRawTag((byte)120);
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
		if (flagChallengePerRoleLevelInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FlagChallengePerRoleLevelInfo);
		}
		if (flagChallengeTempRoleLevelInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FlagChallengeTempRoleLevelInfo);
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
	public void MergeFrom(FlagChallengeInstNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ChallengeLevelId != 0)
		{
			ChallengeLevelId = other.ChallengeLevelId;
		}
		if (other.flagChallengePerRoleLevelInfo_ != null)
		{
			if (flagChallengePerRoleLevelInfo_ == null)
			{
				FlagChallengePerRoleLevelInfo = new FlagChallengeRoleLevelInfo();
			}
			FlagChallengePerRoleLevelInfo.MergeFrom(other.FlagChallengePerRoleLevelInfo);
		}
		if (other.flagChallengeTempRoleLevelInfo_ != null)
		{
			if (flagChallengeTempRoleLevelInfo_ == null)
			{
				FlagChallengeTempRoleLevelInfo = new FlagChallengeRoleLevelInfo();
			}
			FlagChallengeTempRoleLevelInfo.MergeFrom(other.FlagChallengeTempRoleLevelInfo);
		}
		if (other.BoxExp != 0)
		{
			BoxExp = other.BoxExp;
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
			case 90u:
				if (flagChallengeTempRoleLevelInfo_ == null)
				{
					FlagChallengeTempRoleLevelInfo = new FlagChallengeRoleLevelInfo();
				}
				input.ReadMessage((IMessage)(object)FlagChallengeTempRoleLevelInfo);
				break;
			case 106u:
				if (flagChallengePerRoleLevelInfo_ == null)
				{
					FlagChallengePerRoleLevelInfo = new FlagChallengeRoleLevelInfo();
				}
				input.ReadMessage((IMessage)(object)FlagChallengePerRoleLevelInfo);
				break;
			case 112u:
				BoxExp = input.ReadInt32();
				break;
			case 120u:
				ChallengeLevelId = input.ReadInt32();
				break;
			}
		}
	}
}
