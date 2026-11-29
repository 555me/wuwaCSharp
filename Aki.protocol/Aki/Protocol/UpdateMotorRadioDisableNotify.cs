using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.UpdateMotorRadioDisableNotify)]
public sealed class UpdateMotorRadioDisableNotify : IMessage<UpdateMotorRadioDisableNotify>, IMessage, IEquatable<UpdateMotorRadioDisableNotify>, IDeepCloneable<UpdateMotorRadioDisableNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InfosFieldNumber = 5;

	private static readonly FieldCodec<MotorRadioDisableInfo> _repeated_infos_codec = FieldCodec.ForMessage<MotorRadioDisableInfo>(42u, MotorRadioDisableInfo.Parser);

	private readonly RepeatedField<MotorRadioDisableInfo> infos_ = new RepeatedField<MotorRadioDisableInfo>();

	public const int GlobalDisabledFieldNumber = 1;

	private bool globalDisabled_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MotorRadioDisableInfo> Infos => infos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool GlobalDisabled
	{
		get
		{
			return globalDisabled_;
		}
		set
		{
			globalDisabled_ = value;
		}
	}

	public static UpdateMotorRadioDisableNotify Create()
	{
		return new UpdateMotorRadioDisableNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateMotorRadioDisableNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateMotorRadioDisableNotify(UpdateMotorRadioDisableNotify other)
		: this()
	{
		infos_ = other.infos_.Clone();
		globalDisabled_ = other.globalDisabled_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateMotorRadioDisableNotify Clone()
	{
		return new UpdateMotorRadioDisableNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as UpdateMotorRadioDisableNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(UpdateMotorRadioDisableNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!infos_.Equals(other.infos_))
		{
			return false;
		}
		if (GlobalDisabled != other.GlobalDisabled)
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
		num ^= ((object)infos_).GetHashCode();
		if (GlobalDisabled)
		{
			num ^= GlobalDisabled.GetHashCode();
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
		if (GlobalDisabled)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(GlobalDisabled);
		}
		infos_.WriteTo(ref output, _repeated_infos_codec);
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
		num += infos_.CalculateSize(_repeated_infos_codec);
		if (GlobalDisabled)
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
	public void MergeFrom(UpdateMotorRadioDisableNotify other)
	{
		if (other != null)
		{
			infos_.Add((IEnumerable<MotorRadioDisableInfo>)other.infos_);
			if (other.GlobalDisabled)
			{
				GlobalDisabled = other.GlobalDisabled;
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
				GlobalDisabled = input.ReadBool();
				break;
			case 42u:
				infos_.AddEntriesFrom(ref input, _repeated_infos_codec);
				break;
			}
		}
	}
}
