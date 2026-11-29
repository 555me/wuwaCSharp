using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleTowerStageRetryRequest)]
public sealed class RoleTowerStageRetryRequest : IMessage<RoleTowerStageRetryRequest>, IMessage, IEquatable<RoleTowerStageRetryRequest>, IDeepCloneable<RoleTowerStageRetryRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ChallengeIdFieldNumber = 13;

	private int challengeId_;

	public const int SelectionFieldNumber = 7;

	private RoleTowerPrepareSelection selection_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChallengeId
	{
		get
		{
			return challengeId_;
		}
		set
		{
			challengeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerPrepareSelection Selection
	{
		get
		{
			return selection_;
		}
		set
		{
			selection_ = value;
		}
	}

	public static RoleTowerStageRetryRequest Create()
	{
		return new RoleTowerStageRetryRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerStageRetryRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerStageRetryRequest(RoleTowerStageRetryRequest other)
		: this()
	{
		challengeId_ = other.challengeId_;
		selection_ = ((other.selection_ != null) ? other.selection_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerStageRetryRequest Clone()
	{
		return new RoleTowerStageRetryRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerStageRetryRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerStageRetryRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ChallengeId != other.ChallengeId)
		{
			return false;
		}
		if (!object.Equals(Selection, other.Selection))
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
		if (ChallengeId != 0)
		{
			num ^= ChallengeId.GetHashCode();
		}
		if (selection_ != null)
		{
			num ^= Selection.GetHashCode();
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
		if (selection_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)Selection);
		}
		if (ChallengeId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(ChallengeId);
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
		if (ChallengeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeId);
		}
		if (selection_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Selection);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerStageRetryRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ChallengeId != 0)
		{
			ChallengeId = other.ChallengeId;
		}
		if (other.selection_ != null)
		{
			if (selection_ == null)
			{
				Selection = new RoleTowerPrepareSelection();
			}
			Selection.MergeFrom(other.Selection);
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
			case 58u:
				if (selection_ == null)
				{
					Selection = new RoleTowerPrepareSelection();
				}
				input.ReadMessage((IMessage)(object)Selection);
				break;
			case 104u:
				ChallengeId = input.ReadInt32();
				break;
			}
		}
	}
}
