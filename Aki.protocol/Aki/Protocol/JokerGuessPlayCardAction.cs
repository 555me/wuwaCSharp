using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class JokerGuessPlayCardAction : IMessage<JokerGuessPlayCardAction>, IMessage, IEquatable<JokerGuessPlayCardAction>, IDeepCloneable<JokerGuessPlayCardAction>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayActorFieldNumber = 1;

	private JokerGuessActor playActor_;

	public const int PlayCardFieldNumber = 2;

	private JokerGuessCard playCard_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessActor PlayActor
	{
		get
		{
			return playActor_;
		}
		set
		{
			playActor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessCard PlayCard
	{
		get
		{
			return playCard_;
		}
		set
		{
			playCard_ = value;
		}
	}

	public static JokerGuessPlayCardAction Create()
	{
		return new JokerGuessPlayCardAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessPlayCardAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessPlayCardAction(JokerGuessPlayCardAction other)
		: this()
	{
		playActor_ = other.playActor_;
		playCard_ = ((other.playCard_ != null) ? other.playCard_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessPlayCardAction Clone()
	{
		return new JokerGuessPlayCardAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as JokerGuessPlayCardAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JokerGuessPlayCardAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayActor != other.PlayActor)
		{
			return false;
		}
		if (!object.Equals(PlayCard, other.PlayCard))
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
		if (PlayActor != JokerGuessActor.Who)
		{
			num ^= PlayActor.GetHashCode();
		}
		if (playCard_ != null)
		{
			num ^= PlayCard.GetHashCode();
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
		if (PlayActor != JokerGuessActor.Who)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)PlayActor);
		}
		if (playCard_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)PlayCard);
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
		if (PlayActor != JokerGuessActor.Who)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PlayActor);
		}
		if (playCard_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PlayCard);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JokerGuessPlayCardAction other)
	{
		if (other == null)
		{
			return;
		}
		if (other.PlayActor != JokerGuessActor.Who)
		{
			PlayActor = other.PlayActor;
		}
		if (other.playCard_ != null)
		{
			if (playCard_ == null)
			{
				PlayCard = new JokerGuessCard();
			}
			PlayCard.MergeFrom(other.PlayCard);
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
				PlayActor = (JokerGuessActor)input.ReadEnum();
				break;
			case 18u:
				if (playCard_ == null)
				{
					PlayCard = new JokerGuessCard();
				}
				input.ReadMessage((IMessage)(object)PlayCard);
				break;
			}
		}
	}
}
