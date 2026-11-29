using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class JokerGuessSkillExecAction : IMessage<JokerGuessSkillExecAction>, IMessage, IEquatable<JokerGuessSkillExecAction>, IDeepCloneable<JokerGuessSkillExecAction>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int JokerSkillIdFieldNumber = 1;

	private int jokerSkillId_;

	public const int OwnerFieldNumber = 2;

	private JokerGuessActor owner_;

	public const int ResultFieldNumber = 3;

	private JokerGuessSkillOp result_;

	public const int AiHandCardsFieldNumber = 4;

	private JokerGuessCard aiHandCards_;

	public const int PlayerHandCardsFieldNumber = 5;

	private JokerGuessCard playerHandCards_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int JokerSkillId
	{
		get
		{
			return jokerSkillId_;
		}
		set
		{
			jokerSkillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessActor Owner
	{
		get
		{
			return owner_;
		}
		set
		{
			owner_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessSkillOp Result
	{
		get
		{
			return result_;
		}
		set
		{
			result_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessCard AiHandCards
	{
		get
		{
			return aiHandCards_;
		}
		set
		{
			aiHandCards_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessCard PlayerHandCards
	{
		get
		{
			return playerHandCards_;
		}
		set
		{
			playerHandCards_ = value;
		}
	}

	public static JokerGuessSkillExecAction Create()
	{
		return new JokerGuessSkillExecAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessSkillExecAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessSkillExecAction(JokerGuessSkillExecAction other)
		: this()
	{
		jokerSkillId_ = other.jokerSkillId_;
		owner_ = other.owner_;
		result_ = other.result_;
		aiHandCards_ = ((other.aiHandCards_ != null) ? other.aiHandCards_.Clone() : null);
		playerHandCards_ = ((other.playerHandCards_ != null) ? other.playerHandCards_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessSkillExecAction Clone()
	{
		return new JokerGuessSkillExecAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as JokerGuessSkillExecAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JokerGuessSkillExecAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (JokerSkillId != other.JokerSkillId)
		{
			return false;
		}
		if (Owner != other.Owner)
		{
			return false;
		}
		if (Result != other.Result)
		{
			return false;
		}
		if (!object.Equals(AiHandCards, other.AiHandCards))
		{
			return false;
		}
		if (!object.Equals(PlayerHandCards, other.PlayerHandCards))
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
		if (JokerSkillId != 0)
		{
			num ^= JokerSkillId.GetHashCode();
		}
		if (Owner != JokerGuessActor.Who)
		{
			num ^= Owner.GetHashCode();
		}
		if (Result != JokerGuessSkillOp.Use)
		{
			num ^= Result.GetHashCode();
		}
		if (aiHandCards_ != null)
		{
			num ^= AiHandCards.GetHashCode();
		}
		if (playerHandCards_ != null)
		{
			num ^= PlayerHandCards.GetHashCode();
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
		if (JokerSkillId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(JokerSkillId);
		}
		if (Owner != JokerGuessActor.Who)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Owner);
		}
		if (Result != JokerGuessSkillOp.Use)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)Result);
		}
		if (aiHandCards_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)AiHandCards);
		}
		if (playerHandCards_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)PlayerHandCards);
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
		if (JokerSkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JokerSkillId);
		}
		if (Owner != JokerGuessActor.Who)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Owner);
		}
		if (Result != JokerGuessSkillOp.Use)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Result);
		}
		if (aiHandCards_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AiHandCards);
		}
		if (playerHandCards_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PlayerHandCards);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JokerGuessSkillExecAction other)
	{
		if (other == null)
		{
			return;
		}
		if (other.JokerSkillId != 0)
		{
			JokerSkillId = other.JokerSkillId;
		}
		if (other.Owner != JokerGuessActor.Who)
		{
			Owner = other.Owner;
		}
		if (other.Result != JokerGuessSkillOp.Use)
		{
			Result = other.Result;
		}
		if (other.aiHandCards_ != null)
		{
			if (aiHandCards_ == null)
			{
				AiHandCards = new JokerGuessCard();
			}
			AiHandCards.MergeFrom(other.AiHandCards);
		}
		if (other.playerHandCards_ != null)
		{
			if (playerHandCards_ == null)
			{
				PlayerHandCards = new JokerGuessCard();
			}
			PlayerHandCards.MergeFrom(other.PlayerHandCards);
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
				JokerSkillId = input.ReadInt32();
				break;
			case 16u:
				Owner = (JokerGuessActor)input.ReadEnum();
				break;
			case 24u:
				Result = (JokerGuessSkillOp)input.ReadEnum();
				break;
			case 34u:
				if (aiHandCards_ == null)
				{
					AiHandCards = new JokerGuessCard();
				}
				input.ReadMessage((IMessage)(object)AiHandCards);
				break;
			case 42u:
				if (playerHandCards_ == null)
				{
					PlayerHandCards = new JokerGuessCard();
				}
				input.ReadMessage((IMessage)(object)PlayerHandCards);
				break;
			}
		}
	}
}
