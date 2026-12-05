using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MotorOutlookPresetPlanPb : IMessage<MotorOutlookPresetPlanPb>, IMessage, IEquatable<MotorOutlookPresetPlanPb>, IDeepCloneable<MotorOutlookPresetPlanPb>, IBufferMessage
{
	private static readonly MessageParser<MotorOutlookPresetPlanPb> _parser = new MessageParser<MotorOutlookPresetPlanPb>((Func<MotorOutlookPresetPlanPb>)(() => new MotorOutlookPresetPlanPb()));

	private UnknownFieldSet _unknownFields;

	public const int PresetFieldNumber = 1;

	private MotorOutlookEquippedPb preset_;

	public const int NameFieldNumber = 2;

	private string name_ = "";

	public const int IdFieldNumber = 3;

	private int id_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MotorOutlookPresetPlanPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookEquippedPb Preset
	{
		get
		{
			return preset_;
		}
		set
		{
			preset_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Name
	{
		get
		{
			return name_;
		}
		set
		{
			name_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	public static MotorOutlookPresetPlanPb Create()
	{
		return new MotorOutlookPresetPlanPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookPresetPlanPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookPresetPlanPb(MotorOutlookPresetPlanPb other)
		: this()
	{
		preset_ = ((other.preset_ != null) ? other.preset_.Clone() : null);
		name_ = other.name_;
		id_ = other.id_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookPresetPlanPb Clone()
	{
		return new MotorOutlookPresetPlanPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorOutlookPresetPlanPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorOutlookPresetPlanPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Preset, other.Preset))
		{
			return false;
		}
		if (Name != other.Name)
		{
			return false;
		}
		if (Id != other.Id)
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
		if (preset_ != null)
		{
			num ^= Preset.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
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
		if (preset_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)Preset);
		}
		if (Name.Length != 0)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(Name);
		}
		if (Id != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Id);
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
		if (preset_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Preset);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorOutlookPresetPlanPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.preset_ != null)
		{
			if (preset_ == null)
			{
				Preset = new MotorOutlookEquippedPb();
			}
			Preset.MergeFrom(other.Preset);
		}
		if (other.Name.Length != 0)
		{
			Name = other.Name;
		}
		if (other.Id != 0)
		{
			Id = other.Id;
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
				if (preset_ == null)
				{
					Preset = new MotorOutlookEquippedPb();
				}
				input.ReadMessage((IMessage)(object)Preset);
				break;
			case 18u:
				Name = input.ReadString();
				break;
			case 24u:
				Id = input.ReadInt32();
				break;
			}
		}
	}
}
