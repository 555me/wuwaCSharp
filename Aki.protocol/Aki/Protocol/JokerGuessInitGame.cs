using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class JokerGuessInitGame : IMessage<JokerGuessInitGame>, IMessage, IEquatable<JokerGuessInitGame>, IDeepCloneable<JokerGuessInitGame>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AiHandCardsFieldNumber = 1;

	private JokerGuessCard aiHandCards_;

	public const int PlayerHandCardsFieldNumber = 2;

	private JokerGuessCard playerHandCards_;

	public const int FirstActorFieldNumber = 3;

	private JokerGuessActor firstActor_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessActor FirstActor
	{
		get
		{
			return firstActor_;
		}
		set
		{
			firstActor_ = value;
		}
	}

	public static JokerGuessInitGame Create()
	{
		return new JokerGuessInitGame();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessInitGame()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessInitGame(JokerGuessInitGame other)
		: this()
	{
		aiHandCards_ = ((other.aiHandCards_ != null) ? other.aiHandCards_.Clone() : null);
		playerHandCards_ = ((other.playerHandCards_ != null) ? other.playerHandCards_.Clone() : null);
		firstActor_ = other.firstActor_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessInitGame Clone()
	{
		return new JokerGuessInitGame(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as JokerGuessInitGame);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JokerGuessInitGame other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(AiHandCards, other.AiHandCards))
		{
			return false;
		}
		if (!object.Equals(PlayerHandCards, other.PlayerHandCards))
		{
			return false;
		}
		if (FirstActor != other.FirstActor)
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
		if (aiHandCards_ != null)
		{
			num ^= AiHandCards.GetHashCode();
		}
		if (playerHandCards_ != null)
		{
			num ^= PlayerHandCards.GetHashCode();
		}
		if (FirstActor != JokerGuessActor.Who)
		{
			num ^= FirstActor.GetHashCode();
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
		if (aiHandCards_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)AiHandCards);
		}
		if (playerHandCards_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)PlayerHandCards);
		}
		if (FirstActor != JokerGuessActor.Who)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)FirstActor);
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
		if (aiHandCards_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AiHandCards);
		}
		if (playerHandCards_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PlayerHandCards);
		}
		if (FirstActor != JokerGuessActor.Who)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FirstActor);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JokerGuessInitGame other)
	{
		if (other == null)
		{
			return;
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
		if (other.FirstActor != JokerGuessActor.Who)
		{
			FirstActor = other.FirstActor;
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
			case 10u:
				if (aiHandCards_ == null)
				{
					AiHandCards = new JokerGuessCard();
				}
				input.ReadMessage((IMessage)(object)AiHandCards);
				break;
			case 18u:
				if (playerHandCards_ == null)
				{
					PlayerHandCards = new JokerGuessCard();
				}
				input.ReadMessage((IMessage)(object)PlayerHandCards);
				break;
			case 24u:
				FirstActor = (JokerGuessActor)input.ReadEnum();
				break;
			}
		}
	}
}
