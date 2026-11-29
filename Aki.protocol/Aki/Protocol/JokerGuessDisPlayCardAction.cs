using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class JokerGuessDisPlayCardAction : IMessage<JokerGuessDisPlayCardAction>, IMessage, IEquatable<JokerGuessDisPlayCardAction>, IDeepCloneable<JokerGuessDisPlayCardAction>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int JokerSkillIdFieldNumber = 1;

	private int jokerSkillId_;

	public const int OwnerFieldNumber = 2;

	private JokerGuessActor owner_;

	public const int CardIdFieldNumber = 3;

	private int cardId_;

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
	public int CardId
	{
		get
		{
			return cardId_;
		}
		set
		{
			cardId_ = value;
		}
	}

	public static JokerGuessDisPlayCardAction Create()
	{
		return new JokerGuessDisPlayCardAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessDisPlayCardAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessDisPlayCardAction(JokerGuessDisPlayCardAction other)
		: this()
	{
		jokerSkillId_ = other.jokerSkillId_;
		owner_ = other.owner_;
		cardId_ = other.cardId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessDisPlayCardAction Clone()
	{
		return new JokerGuessDisPlayCardAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as JokerGuessDisPlayCardAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JokerGuessDisPlayCardAction other)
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
		if (CardId != other.CardId)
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
		if (CardId != 0)
		{
			num ^= CardId.GetHashCode();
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
		if (CardId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(CardId);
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
		if (CardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JokerGuessDisPlayCardAction other)
	{
		if (other != null)
		{
			if (other.JokerSkillId != 0)
			{
				JokerSkillId = other.JokerSkillId;
			}
			if (other.Owner != JokerGuessActor.Who)
			{
				Owner = other.Owner;
			}
			if (other.CardId != 0)
			{
				CardId = other.CardId;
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
			case 8u:
				JokerSkillId = input.ReadInt32();
				break;
			case 16u:
				Owner = (JokerGuessActor)input.ReadEnum();
				break;
			case 24u:
				CardId = input.ReadInt32();
				break;
			}
		}
	}
}
