using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameUnitPreActivateAction : IMessage<DiceGameUnitPreActivateAction>, IMessage, IEquatable<DiceGameUnitPreActivateAction>, IDeepCloneable<DiceGameUnitPreActivateAction>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UnitIncIdFieldNumber = 1;

	private int unitIncId_;

	public const int IsActivateFieldNumber = 2;

	private bool isActivate_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UnitIncId
	{
		get
		{
			return unitIncId_;
		}
		set
		{
			unitIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsActivate
	{
		get
		{
			return isActivate_;
		}
		set
		{
			isActivate_ = value;
		}
	}

	public static DiceGameUnitPreActivateAction Create()
	{
		return new DiceGameUnitPreActivateAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameUnitPreActivateAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameUnitPreActivateAction(DiceGameUnitPreActivateAction other)
		: this()
	{
		unitIncId_ = other.unitIncId_;
		isActivate_ = other.isActivate_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameUnitPreActivateAction Clone()
	{
		return new DiceGameUnitPreActivateAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameUnitPreActivateAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameUnitPreActivateAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UnitIncId != other.UnitIncId)
		{
			return false;
		}
		if (IsActivate != other.IsActivate)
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
		if (UnitIncId != 0)
		{
			num ^= UnitIncId.GetHashCode();
		}
		if (IsActivate)
		{
			num ^= IsActivate.GetHashCode();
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
		if (UnitIncId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(UnitIncId);
		}
		if (IsActivate)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsActivate);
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
		if (UnitIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnitIncId);
		}
		if (IsActivate)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameUnitPreActivateAction other)
	{
		if (other != null)
		{
			if (other.UnitIncId != 0)
			{
				UnitIncId = other.UnitIncId;
			}
			if (other.IsActivate)
			{
				IsActivate = other.IsActivate;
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
				UnitIncId = input.ReadInt32();
				break;
			case 16u:
				IsActivate = input.ReadBool();
				break;
			}
		}
	}
}
