using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleTowerChallengeSettleNotify)]
public sealed class RoleTowerChallengeSettleNotify : IMessage<RoleTowerChallengeSettleNotify>, IMessage, IEquatable<RoleTowerChallengeSettleNotify>, IDeepCloneable<RoleTowerChallengeSettleNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ChallengeSettleInfoFieldNumber = 15;

	private RoleTowerChallengeSettleInfo challengeSettleInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerChallengeSettleInfo ChallengeSettleInfo
	{
		get
		{
			return challengeSettleInfo_;
		}
		set
		{
			challengeSettleInfo_ = value;
		}
	}

	public static RoleTowerChallengeSettleNotify Create()
	{
		return new RoleTowerChallengeSettleNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerChallengeSettleNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerChallengeSettleNotify(RoleTowerChallengeSettleNotify other)
		: this()
	{
		challengeSettleInfo_ = ((other.challengeSettleInfo_ != null) ? other.challengeSettleInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerChallengeSettleNotify Clone()
	{
		return new RoleTowerChallengeSettleNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerChallengeSettleNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerChallengeSettleNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(ChallengeSettleInfo, other.ChallengeSettleInfo))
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
		if (challengeSettleInfo_ != null)
		{
			num ^= ChallengeSettleInfo.GetHashCode();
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
		if (challengeSettleInfo_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)ChallengeSettleInfo);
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
		if (challengeSettleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ChallengeSettleInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerChallengeSettleNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.challengeSettleInfo_ != null)
		{
			if (challengeSettleInfo_ == null)
			{
				ChallengeSettleInfo = new RoleTowerChallengeSettleInfo();
			}
			ChallengeSettleInfo.MergeFrom(other.ChallengeSettleInfo);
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
			if (num != 122)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (challengeSettleInfo_ == null)
			{
				ChallengeSettleInfo = new RoleTowerChallengeSettleInfo();
			}
			input.ReadMessage((IMessage)(object)ChallengeSettleInfo);
		}
	}
}
