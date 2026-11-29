using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class JokerGuessHpAction : IMessage<JokerGuessHpAction>, IMessage, IEquatable<JokerGuessHpAction>, IDeepCloneable<JokerGuessHpAction>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActorFieldNumber = 1;

	private JokerGuessActor actor_;

	public const int HealthHpFieldNumber = 2;

	private int healthHp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessActor Actor
	{
		get
		{
			return actor_;
		}
		set
		{
			actor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HealthHp
	{
		get
		{
			return healthHp_;
		}
		set
		{
			healthHp_ = value;
		}
	}

	public static JokerGuessHpAction Create()
	{
		return new JokerGuessHpAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessHpAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessHpAction(JokerGuessHpAction other)
		: this()
	{
		actor_ = other.actor_;
		healthHp_ = other.healthHp_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessHpAction Clone()
	{
		return new JokerGuessHpAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as JokerGuessHpAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JokerGuessHpAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Actor != other.Actor)
		{
			return false;
		}
		if (HealthHp != other.HealthHp)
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
		if (Actor != JokerGuessActor.Who)
		{
			num ^= Actor.GetHashCode();
		}
		if (HealthHp != 0)
		{
			num ^= HealthHp.GetHashCode();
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
		if (Actor != JokerGuessActor.Who)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)Actor);
		}
		if (HealthHp != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(HealthHp);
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
		if (Actor != JokerGuessActor.Who)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Actor);
		}
		if (HealthHp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HealthHp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JokerGuessHpAction other)
	{
		if (other != null)
		{
			if (other.Actor != JokerGuessActor.Who)
			{
				Actor = other.Actor;
			}
			if (other.HealthHp != 0)
			{
				HealthHp = other.HealthHp;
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
				Actor = (JokerGuessActor)input.ReadEnum();
				break;
			case 16u:
				HealthHp = input.ReadInt32();
				break;
			}
		}
	}
}
