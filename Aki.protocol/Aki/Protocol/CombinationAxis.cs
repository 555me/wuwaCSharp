using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CombinationAxis : IMessage<CombinationAxis>, IMessage, IEquatable<CombinationAxis>, IDeepCloneable<CombinationAxis>, IBufferMessage
{
	private static readonly MessageParser<CombinationAxis> _parser = new MessageParser<CombinationAxis>((Func<CombinationAxis>)(() => new CombinationAxis()));

	private UnknownFieldSet _unknownFields;

	public const int AxisNameFieldNumber = 1;

	private string axisName_ = "";

	public const int CombinationKeyListFieldNumber = 2;

	private static readonly FieldCodec<CombinationKey> _repeated_combinationKeyList_codec = FieldCodec.ForMessage<CombinationKey>(18u, CombinationKey.Parser);

	private readonly RepeatedField<CombinationKey> combinationKeyList_ = new RepeatedField<CombinationKey>();

	public const int VersionFieldNumber = 3;

	private int version_;

	public const int InputTypeFieldNumber = 4;

	private SettingInputType inputType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CombinationAxis> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string AxisName
	{
		get
		{
			return axisName_;
		}
		set
		{
			axisName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CombinationKey> CombinationKeyList => combinationKeyList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Version
	{
		get
		{
			return version_;
		}
		set
		{
			version_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SettingInputType InputType
	{
		get
		{
			return inputType_;
		}
		set
		{
			inputType_ = value;
		}
	}

	public static CombinationAxis Create()
	{
		return new CombinationAxis();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombinationAxis()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombinationAxis(CombinationAxis other)
		: this()
	{
		axisName_ = other.axisName_;
		combinationKeyList_ = other.combinationKeyList_.Clone();
		version_ = other.version_;
		inputType_ = other.inputType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombinationAxis Clone()
	{
		return new CombinationAxis(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CombinationAxis);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CombinationAxis other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AxisName != other.AxisName)
		{
			return false;
		}
		if (!combinationKeyList_.Equals(other.combinationKeyList_))
		{
			return false;
		}
		if (Version != other.Version)
		{
			return false;
		}
		if (InputType != other.InputType)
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
		if (AxisName.Length != 0)
		{
			num ^= AxisName.GetHashCode();
		}
		num ^= ((object)combinationKeyList_).GetHashCode();
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (InputType != SettingInputType.Normal)
		{
			num ^= InputType.GetHashCode();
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
		if (AxisName.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(AxisName);
		}
		combinationKeyList_.WriteTo(ref output, _repeated_combinationKeyList_codec);
		if (Version != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Version);
		}
		if (InputType != SettingInputType.Normal)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)InputType);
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
		if (AxisName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AxisName);
		}
		num += combinationKeyList_.CalculateSize(_repeated_combinationKeyList_codec);
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		if (InputType != SettingInputType.Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)InputType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CombinationAxis other)
	{
		if (other != null)
		{
			if (other.AxisName.Length != 0)
			{
				AxisName = other.AxisName;
			}
			combinationKeyList_.Add((IEnumerable<CombinationKey>)other.combinationKeyList_);
			if (other.Version != 0)
			{
				Version = other.Version;
			}
			if (other.InputType != SettingInputType.Normal)
			{
				InputType = other.InputType;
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
			case 10u:
				AxisName = input.ReadString();
				break;
			case 18u:
				combinationKeyList_.AddEntriesFrom(ref input, _repeated_combinationKeyList_codec);
				break;
			case 24u:
				Version = input.ReadInt32();
				break;
			case 32u:
				InputType = (SettingInputType)input.ReadEnum();
				break;
			}
		}
	}
}
