using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class MessageOptions : IExtendableMessage<MessageOptions>, IMessage<MessageOptions>, IMessage, IEquatable<MessageOptions>, IDeepCloneable<MessageOptions>, IBufferMessage
{
	private static readonly MessageParser<MessageOptions> _parser = new MessageParser<MessageOptions>(() => new MessageOptions());

	private UnknownFieldSet _unknownFields;

	internal ExtensionSet<MessageOptions> _extensions;

	private int _hasBits0;

	public const int MessageSetWireFormatFieldNumber = 1;

	private static readonly bool MessageSetWireFormatDefaultValue = false;

	private bool messageSetWireFormat_;

	public const int NoStandardDescriptorAccessorFieldNumber = 2;

	private static readonly bool NoStandardDescriptorAccessorDefaultValue = false;

	private bool noStandardDescriptorAccessor_;

	public const int DeprecatedFieldNumber = 3;

	private static readonly bool DeprecatedDefaultValue = false;

	private bool deprecated_;

	public const int MapEntryFieldNumber = 7;

	private static readonly bool MapEntryDefaultValue = false;

	private bool mapEntry_;

	public const int DeprecatedLegacyJsonFieldConflictsFieldNumber = 11;

	private static readonly bool DeprecatedLegacyJsonFieldConflictsDefaultValue = false;

	private bool deprecatedLegacyJsonFieldConflicts_;

	public const int FeaturesFieldNumber = 12;

	private FeatureSet features_;

	public const int UninterpretedOptionFieldNumber = 999;

	private static readonly FieldCodec<UninterpretedOption> _repeated_uninterpretedOption_codec = FieldCodec.ForMessage(7994u, Google.Protobuf.Reflection.UninterpretedOption.Parser);

	private readonly RepeatedField<UninterpretedOption> uninterpretedOption_ = new RepeatedField<UninterpretedOption>();

	private ExtensionSet<MessageOptions> _Extensions => _extensions;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MessageOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => DescriptorReflection.Descriptor.MessageTypes[11];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MessageSetWireFormat
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return messageSetWireFormat_;
			}
			return MessageSetWireFormatDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			messageSetWireFormat_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMessageSetWireFormat => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NoStandardDescriptorAccessor
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return noStandardDescriptorAccessor_;
			}
			return NoStandardDescriptorAccessorDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			noStandardDescriptorAccessor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNoStandardDescriptorAccessor => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Deprecated
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return deprecated_;
			}
			return DeprecatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			deprecated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecated => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MapEntry
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return mapEntry_;
			}
			return MapEntryDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			mapEntry_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMapEntry => (_hasBits0 & 8) != 0;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DeprecatedLegacyJsonFieldConflicts
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return deprecatedLegacyJsonFieldConflicts_;
			}
			return DeprecatedLegacyJsonFieldConflictsDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			deprecatedLegacyJsonFieldConflicts_ = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecatedLegacyJsonFieldConflicts => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FeatureSet Features
	{
		get
		{
			return features_;
		}
		set
		{
			features_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<UninterpretedOption> UninterpretedOption => uninterpretedOption_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MessageOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MessageOptions(MessageOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		messageSetWireFormat_ = other.messageSetWireFormat_;
		noStandardDescriptorAccessor_ = other.noStandardDescriptorAccessor_;
		deprecated_ = other.deprecated_;
		mapEntry_ = other.mapEntry_;
		deprecatedLegacyJsonFieldConflicts_ = other.deprecatedLegacyJsonFieldConflicts_;
		features_ = ((other.features_ != null) ? other.features_.Clone() : null);
		uninterpretedOption_ = other.uninterpretedOption_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
		_extensions = ExtensionSet.Clone(other._extensions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MessageOptions Clone()
	{
		return new MessageOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMessageSetWireFormat()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNoStandardDescriptorAccessor()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecated()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMapEntry()
	{
		_hasBits0 &= -9;
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecatedLegacyJsonFieldConflicts()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MessageOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MessageOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MessageSetWireFormat != other.MessageSetWireFormat)
		{
			return false;
		}
		if (NoStandardDescriptorAccessor != other.NoStandardDescriptorAccessor)
		{
			return false;
		}
		if (Deprecated != other.Deprecated)
		{
			return false;
		}
		if (MapEntry != other.MapEntry)
		{
			return false;
		}
		if (DeprecatedLegacyJsonFieldConflicts != other.DeprecatedLegacyJsonFieldConflicts)
		{
			return false;
		}
		if (!object.Equals(Features, other.Features))
		{
			return false;
		}
		if (!uninterpretedOption_.Equals(other.uninterpretedOption_))
		{
			return false;
		}
		if (!object.Equals(_extensions, other._extensions))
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
		if (HasMessageSetWireFormat)
		{
			num ^= MessageSetWireFormat.GetHashCode();
		}
		if (HasNoStandardDescriptorAccessor)
		{
			num ^= NoStandardDescriptorAccessor.GetHashCode();
		}
		if (HasDeprecated)
		{
			num ^= Deprecated.GetHashCode();
		}
		if (HasMapEntry)
		{
			num ^= MapEntry.GetHashCode();
		}
		if (HasDeprecatedLegacyJsonFieldConflicts)
		{
			num ^= DeprecatedLegacyJsonFieldConflicts.GetHashCode();
		}
		if (features_ != null)
		{
			num ^= Features.GetHashCode();
		}
		num ^= uninterpretedOption_.GetHashCode();
		if (_extensions != null)
		{
			num ^= _extensions.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (HasMessageSetWireFormat)
		{
			output.WriteRawTag(8);
			output.WriteBool(MessageSetWireFormat);
		}
		if (HasNoStandardDescriptorAccessor)
		{
			output.WriteRawTag(16);
			output.WriteBool(NoStandardDescriptorAccessor);
		}
		if (HasDeprecated)
		{
			output.WriteRawTag(24);
			output.WriteBool(Deprecated);
		}
		if (HasMapEntry)
		{
			output.WriteRawTag(56);
			output.WriteBool(MapEntry);
		}
		if (HasDeprecatedLegacyJsonFieldConflicts)
		{
			output.WriteRawTag(88);
			output.WriteBool(DeprecatedLegacyJsonFieldConflicts);
		}
		if (features_ != null)
		{
			output.WriteRawTag(98);
			output.WriteMessage(Features);
		}
		uninterpretedOption_.WriteTo(ref output, _repeated_uninterpretedOption_codec);
		if (_extensions != null)
		{
			_extensions.WriteTo(ref output);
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
		if (HasMessageSetWireFormat)
		{
			num += 2;
		}
		if (HasNoStandardDescriptorAccessor)
		{
			num += 2;
		}
		if (HasDeprecated)
		{
			num += 2;
		}
		if (HasMapEntry)
		{
			num += 2;
		}
		if (HasDeprecatedLegacyJsonFieldConflicts)
		{
			num += 2;
		}
		if (features_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Features);
		}
		num += uninterpretedOption_.CalculateSize(_repeated_uninterpretedOption_codec);
		if (_extensions != null)
		{
			num += _extensions.CalculateSize();
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MessageOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasMessageSetWireFormat)
		{
			MessageSetWireFormat = other.MessageSetWireFormat;
		}
		if (other.HasNoStandardDescriptorAccessor)
		{
			NoStandardDescriptorAccessor = other.NoStandardDescriptorAccessor;
		}
		if (other.HasDeprecated)
		{
			Deprecated = other.Deprecated;
		}
		if (other.HasMapEntry)
		{
			MapEntry = other.MapEntry;
		}
		if (other.HasDeprecatedLegacyJsonFieldConflicts)
		{
			DeprecatedLegacyJsonFieldConflicts = other.DeprecatedLegacyJsonFieldConflicts;
		}
		if (other.features_ != null)
		{
			if (features_ == null)
			{
				Features = new FeatureSet();
			}
			Features.MergeFrom(other.Features);
		}
		uninterpretedOption_.Add(other.uninterpretedOption_);
		ExtensionSet.MergeFrom(ref _extensions, other._extensions);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage(this);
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
				if (!ExtensionSet.TryMergeFieldFrom(ref _extensions, ref input))
				{
					_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				}
				break;
			case 8u:
				MessageSetWireFormat = input.ReadBool();
				break;
			case 16u:
				NoStandardDescriptorAccessor = input.ReadBool();
				break;
			case 24u:
				Deprecated = input.ReadBool();
				break;
			case 56u:
				MapEntry = input.ReadBool();
				break;
			case 88u:
				DeprecatedLegacyJsonFieldConflicts = input.ReadBool();
				break;
			case 98u:
				if (features_ == null)
				{
					Features = new FeatureSet();
				}
				input.ReadMessage(Features);
				break;
			case 7994u:
				uninterpretedOption_.AddEntriesFrom(ref input, _repeated_uninterpretedOption_codec);
				break;
			}
		}
	}

	public TValue GetExtension<TValue>(Extension<MessageOptions, TValue> extension)
	{
		return ExtensionSet.Get(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<MessageOptions, TValue> extension)
	{
		return ExtensionSet.Get(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<MessageOptions, TValue> extension)
	{
		return ExtensionSet.GetOrInitialize(ref _extensions, extension);
	}

	public void SetExtension<TValue>(Extension<MessageOptions, TValue> extension, TValue value)
	{
		ExtensionSet.Set(ref _extensions, extension, value);
	}

	public bool HasExtension<TValue>(Extension<MessageOptions, TValue> extension)
	{
		return ExtensionSet.Has(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(Extension<MessageOptions, TValue> extension)
	{
		ExtensionSet.Clear(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(RepeatedExtension<MessageOptions, TValue> extension)
	{
		ExtensionSet.Clear(ref _extensions, extension);
	}
}
