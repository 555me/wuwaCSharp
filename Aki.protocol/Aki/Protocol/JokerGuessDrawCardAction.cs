using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class JokerGuessDrawCardAction : IMessage<JokerGuessDrawCardAction>, IMessage, IEquatable<JokerGuessDrawCardAction>, IDeepCloneable<JokerGuessDrawCardAction>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DrawerFieldNumber = 1;

	private JokerGuessActor drawer_;

	public const int DrawCardFieldNumber = 2;

	private int drawCard_;

	public const int PreSkillFieldNumber = 3;

	private int preSkill_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessActor Drawer
	{
		get
		{
			return drawer_;
		}
		set
		{
			drawer_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DrawCard
	{
		get
		{
			return drawCard_;
		}
		set
		{
			drawCard_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PreSkill
	{
		get
		{
			return preSkill_;
		}
		set
		{
			preSkill_ = value;
		}
	}

	public static JokerGuessDrawCardAction Create()
	{
		return new JokerGuessDrawCardAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessDrawCardAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessDrawCardAction(JokerGuessDrawCardAction other)
		: this()
	{
		drawer_ = other.drawer_;
		drawCard_ = other.drawCard_;
		preSkill_ = other.preSkill_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessDrawCardAction Clone()
	{
		return new JokerGuessDrawCardAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as JokerGuessDrawCardAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JokerGuessDrawCardAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Drawer != other.Drawer)
		{
			return false;
		}
		if (DrawCard != other.DrawCard)
		{
			return false;
		}
		if (PreSkill != other.PreSkill)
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
		if (Drawer != JokerGuessActor.Who)
		{
			num ^= Drawer.GetHashCode();
		}
		if (DrawCard != 0)
		{
			num ^= DrawCard.GetHashCode();
		}
		if (PreSkill != 0)
		{
			num ^= PreSkill.GetHashCode();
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
		if (Drawer != JokerGuessActor.Who)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)Drawer);
		}
		if (DrawCard != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(DrawCard);
		}
		if (PreSkill != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(PreSkill);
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
		if (Drawer != JokerGuessActor.Who)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Drawer);
		}
		if (DrawCard != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DrawCard);
		}
		if (PreSkill != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreSkill);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JokerGuessDrawCardAction other)
	{
		if (other != null)
		{
			if (other.Drawer != JokerGuessActor.Who)
			{
				Drawer = other.Drawer;
			}
			if (other.DrawCard != 0)
			{
				DrawCard = other.DrawCard;
			}
			if (other.PreSkill != 0)
			{
				PreSkill = other.PreSkill;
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
				Drawer = (JokerGuessActor)input.ReadEnum();
				break;
			case 16u:
				DrawCard = input.ReadInt32();
				break;
			case 24u:
				PreSkill = input.ReadInt32();
				break;
			}
		}
	}
}
