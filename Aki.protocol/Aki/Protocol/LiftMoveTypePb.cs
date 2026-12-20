using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class LiftMoveTypePb : IMessage<LiftMoveTypePb>, IMessage, IEquatable<LiftMoveTypePb>, IDeepCloneable<LiftMoveTypePb>, IBufferMessage
{
	public enum OptionOneofCase
	{
		None = 0,
		MoveDefault = 2,
		MoveTeleport = 3,
		CustomSpeed = 4,
		Circular = 5
	}

	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 1;

	private LiftMoveType type_;

	public const int MoveDefaultFieldNumber = 2;

	public const int MoveTeleportFieldNumber = 3;

	public const int CustomSpeedFieldNumber = 4;

	public const int CircularFieldNumber = 5;

	private object option_;

	private OptionOneofCase optionCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LiftMoveType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LiftMoveTypeDefaultPb MoveDefault
	{
		get
		{
			if (optionCase_ != OptionOneofCase.MoveDefault)
			{
				return null;
			}
			return (LiftMoveTypeDefaultPb)option_;
		}
		set
		{
			option_ = value;
			optionCase_ = ((value != null) ? OptionOneofCase.MoveDefault : OptionOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LiftMoveTypeTeleportPb MoveTeleport
	{
		get
		{
			if (optionCase_ != OptionOneofCase.MoveTeleport)
			{
				return null;
			}
			return (LiftMoveTypeTeleportPb)option_;
		}
		set
		{
			option_ = value;
			optionCase_ = ((value != null) ? OptionOneofCase.MoveTeleport : OptionOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LiftMoveTypeCustomSpeedPb CustomSpeed
	{
		get
		{
			if (optionCase_ != OptionOneofCase.CustomSpeed)
			{
				return null;
			}
			return (LiftMoveTypeCustomSpeedPb)option_;
		}
		set
		{
			option_ = value;
			optionCase_ = ((value != null) ? OptionOneofCase.CustomSpeed : OptionOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LiftMoveTypeCircularPb Circular
	{
		get
		{
			if (optionCase_ != OptionOneofCase.Circular)
			{
				return null;
			}
			return (LiftMoveTypeCircularPb)option_;
		}
		set
		{
			option_ = value;
			optionCase_ = ((value != null) ? OptionOneofCase.Circular : OptionOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OptionOneofCase OptionCase => optionCase_;

	public static LiftMoveTypePb Create()
	{
		return new LiftMoveTypePb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LiftMoveTypePb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LiftMoveTypePb(LiftMoveTypePb other)
		: this()
	{
		type_ = other.type_;
		switch (other.OptionCase)
		{
		case OptionOneofCase.MoveDefault:
			MoveDefault = other.MoveDefault.Clone();
			break;
		case OptionOneofCase.MoveTeleport:
			MoveTeleport = other.MoveTeleport.Clone();
			break;
		case OptionOneofCase.CustomSpeed:
			CustomSpeed = other.CustomSpeed.Clone();
			break;
		case OptionOneofCase.Circular:
			Circular = other.Circular.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LiftMoveTypePb Clone()
	{
		return new LiftMoveTypePb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOption()
	{
		optionCase_ = OptionOneofCase.None;
		option_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LiftMoveTypePb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LiftMoveTypePb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (!object.Equals(MoveDefault, other.MoveDefault))
		{
			return false;
		}
		if (!object.Equals(MoveTeleport, other.MoveTeleport))
		{
			return false;
		}
		if (!object.Equals(CustomSpeed, other.CustomSpeed))
		{
			return false;
		}
		if (!object.Equals(Circular, other.Circular))
		{
			return false;
		}
		if (OptionCase != other.OptionCase)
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
		if (Type != LiftMoveType.Default)
		{
			num ^= Type.GetHashCode();
		}
		if (optionCase_ == OptionOneofCase.MoveDefault)
		{
			num ^= MoveDefault.GetHashCode();
		}
		if (optionCase_ == OptionOneofCase.MoveTeleport)
		{
			num ^= MoveTeleport.GetHashCode();
		}
		if (optionCase_ == OptionOneofCase.CustomSpeed)
		{
			num ^= CustomSpeed.GetHashCode();
		}
		if (optionCase_ == OptionOneofCase.Circular)
		{
			num ^= Circular.GetHashCode();
		}
		num ^= (int)optionCase_;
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
		if (Type != LiftMoveType.Default)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)Type);
		}
		if (optionCase_ == OptionOneofCase.MoveDefault)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)MoveDefault);
		}
		if (optionCase_ == OptionOneofCase.MoveTeleport)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)MoveTeleport);
		}
		if (optionCase_ == OptionOneofCase.CustomSpeed)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)CustomSpeed);
		}
		if (optionCase_ == OptionOneofCase.Circular)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)Circular);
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
		if (Type != LiftMoveType.Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (optionCase_ == OptionOneofCase.MoveDefault)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MoveDefault);
		}
		if (optionCase_ == OptionOneofCase.MoveTeleport)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MoveTeleport);
		}
		if (optionCase_ == OptionOneofCase.CustomSpeed)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CustomSpeed);
		}
		if (optionCase_ == OptionOneofCase.Circular)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Circular);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LiftMoveTypePb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Type != LiftMoveType.Default)
		{
			Type = other.Type;
		}
		switch (other.OptionCase)
		{
		case OptionOneofCase.MoveDefault:
			if (MoveDefault == null)
			{
				MoveDefault = new LiftMoveTypeDefaultPb();
			}
			MoveDefault.MergeFrom(other.MoveDefault);
			break;
		case OptionOneofCase.MoveTeleport:
			if (MoveTeleport == null)
			{
				MoveTeleport = new LiftMoveTypeTeleportPb();
			}
			MoveTeleport.MergeFrom(other.MoveTeleport);
			break;
		case OptionOneofCase.CustomSpeed:
			if (CustomSpeed == null)
			{
				CustomSpeed = new LiftMoveTypeCustomSpeedPb();
			}
			CustomSpeed.MergeFrom(other.CustomSpeed);
			break;
		case OptionOneofCase.Circular:
			if (Circular == null)
			{
				Circular = new LiftMoveTypeCircularPb();
			}
			Circular.MergeFrom(other.Circular);
			break;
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
				Type = (LiftMoveType)input.ReadEnum();
				break;
			case 18u:
			{
				LiftMoveTypeDefaultPb liftMoveTypeDefaultPb = new LiftMoveTypeDefaultPb();
				if (optionCase_ == OptionOneofCase.MoveDefault)
				{
					liftMoveTypeDefaultPb.MergeFrom(MoveDefault);
				}
				input.ReadMessage((IMessage)(object)liftMoveTypeDefaultPb);
				MoveDefault = liftMoveTypeDefaultPb;
				break;
			}
			case 26u:
			{
				LiftMoveTypeTeleportPb liftMoveTypeTeleportPb = new LiftMoveTypeTeleportPb();
				if (optionCase_ == OptionOneofCase.MoveTeleport)
				{
					liftMoveTypeTeleportPb.MergeFrom(MoveTeleport);
				}
				input.ReadMessage((IMessage)(object)liftMoveTypeTeleportPb);
				MoveTeleport = liftMoveTypeTeleportPb;
				break;
			}
			case 34u:
			{
				LiftMoveTypeCustomSpeedPb liftMoveTypeCustomSpeedPb = new LiftMoveTypeCustomSpeedPb();
				if (optionCase_ == OptionOneofCase.CustomSpeed)
				{
					liftMoveTypeCustomSpeedPb.MergeFrom(CustomSpeed);
				}
				input.ReadMessage((IMessage)(object)liftMoveTypeCustomSpeedPb);
				CustomSpeed = liftMoveTypeCustomSpeedPb;
				break;
			}
			case 42u:
			{
				LiftMoveTypeCircularPb liftMoveTypeCircularPb = new LiftMoveTypeCircularPb();
				if (optionCase_ == OptionOneofCase.Circular)
				{
					liftMoveTypeCircularPb.MergeFrom(Circular);
				}
				input.ReadMessage((IMessage)(object)liftMoveTypeCircularPb);
				Circular = liftMoveTypeCircularPb;
				break;
			}
			}
		}
	}
}
