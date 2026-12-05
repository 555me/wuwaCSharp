using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AlertArea : IMessage<AlertArea>, IMessage, IEquatable<AlertArea>, IDeepCloneable<AlertArea>, IBufferMessage
{
	private static readonly MessageParser<AlertArea> _parser = new MessageParser<AlertArea>((Func<AlertArea>)(() => new AlertArea()));

	private UnknownFieldSet _unknownFields;

	public const int AreaIdFieldNumber = 1;

	private int areaId_;

	public const int AlertValueFieldNumber = 2;

	private float alertValue_;

	public const int ChangeSpeedFieldNumber = 3;

	private float changeSpeed_;

	public const int EnableUiFieldNumber = 4;

	private bool enableUi_;

	public const int VisibleUiFieldNumber = 5;

	private bool visibleUi_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AlertArea> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AreaId
	{
		get
		{
			return areaId_;
		}
		set
		{
			areaId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float AlertValue
	{
		get
		{
			return alertValue_;
		}
		set
		{
			alertValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float ChangeSpeed
	{
		get
		{
			return changeSpeed_;
		}
		set
		{
			changeSpeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool EnableUi
	{
		get
		{
			return enableUi_;
		}
		set
		{
			enableUi_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool VisibleUi
	{
		get
		{
			return visibleUi_;
		}
		set
		{
			visibleUi_ = value;
		}
	}

	public static AlertArea Create()
	{
		return new AlertArea();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AlertArea()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AlertArea(AlertArea other)
		: this()
	{
		areaId_ = other.areaId_;
		alertValue_ = other.alertValue_;
		changeSpeed_ = other.changeSpeed_;
		enableUi_ = other.enableUi_;
		visibleUi_ = other.visibleUi_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AlertArea Clone()
	{
		return new AlertArea(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AlertArea);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AlertArea other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AreaId != other.AreaId)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(AlertValue, other.AlertValue))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ChangeSpeed, other.ChangeSpeed))
		{
			return false;
		}
		if (EnableUi != other.EnableUi)
		{
			return false;
		}
		if (VisibleUi != other.VisibleUi)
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
		if (AreaId != 0)
		{
			num ^= AreaId.GetHashCode();
		}
		if (AlertValue != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(AlertValue);
		}
		if (ChangeSpeed != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ChangeSpeed);
		}
		if (EnableUi)
		{
			num ^= EnableUi.GetHashCode();
		}
		if (VisibleUi)
		{
			num ^= VisibleUi.GetHashCode();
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
		if (AreaId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(AreaId);
		}
		if (AlertValue != 0f)
		{
			output.WriteRawTag((byte)21);
			output.WriteFloat(AlertValue);
		}
		if (ChangeSpeed != 0f)
		{
			output.WriteRawTag((byte)29);
			output.WriteFloat(ChangeSpeed);
		}
		if (EnableUi)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(EnableUi);
		}
		if (VisibleUi)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(VisibleUi);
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
		if (AreaId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AreaId);
		}
		if (AlertValue != 0f)
		{
			num += 5;
		}
		if (ChangeSpeed != 0f)
		{
			num += 5;
		}
		if (EnableUi)
		{
			num += 2;
		}
		if (VisibleUi)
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
	public void MergeFrom(AlertArea other)
	{
		if (other != null)
		{
			if (other.AreaId != 0)
			{
				AreaId = other.AreaId;
			}
			if (other.AlertValue != 0f)
			{
				AlertValue = other.AlertValue;
			}
			if (other.ChangeSpeed != 0f)
			{
				ChangeSpeed = other.ChangeSpeed;
			}
			if (other.EnableUi)
			{
				EnableUi = other.EnableUi;
			}
			if (other.VisibleUi)
			{
				VisibleUi = other.VisibleUi;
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
				AreaId = input.ReadInt32();
				break;
			case 21u:
				AlertValue = input.ReadFloat();
				break;
			case 29u:
				ChangeSpeed = input.ReadFloat();
				break;
			case 32u:
				EnableUi = input.ReadBool();
				break;
			case 40u:
				VisibleUi = input.ReadBool();
				break;
			}
		}
	}
}
