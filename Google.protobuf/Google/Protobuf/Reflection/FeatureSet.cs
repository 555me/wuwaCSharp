using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class FeatureSet : IExtendableMessage<FeatureSet>, IMessage<FeatureSet>, IMessage, IEquatable<FeatureSet>, IDeepCloneable<FeatureSet>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum FieldPresence
		{
			[OriginalName("FIELD_PRESENCE_UNKNOWN")]
			Unknown,
			[OriginalName("EXPLICIT")]
			Explicit,
			[OriginalName("IMPLICIT")]
			Implicit,
			[OriginalName("LEGACY_REQUIRED")]
			LegacyRequired
		}

		public enum EnumType
		{
			[OriginalName("ENUM_TYPE_UNKNOWN")]
			Unknown,
			[OriginalName("OPEN")]
			Open,
			[OriginalName("CLOSED")]
			Closed
		}

		public enum RepeatedFieldEncoding
		{
			[OriginalName("REPEATED_FIELD_ENCODING_UNKNOWN")]
			Unknown,
			[OriginalName("PACKED")]
			Packed,
			[OriginalName("EXPANDED")]
			Expanded
		}

		public enum Utf8Validation
		{
			[OriginalName("UTF8_VALIDATION_UNKNOWN")]
			Unknown = 0,
			[OriginalName("VERIFY")]
			Verify = 2,
			[OriginalName("NONE")]
			None = 3
		}

		public enum MessageEncoding
		{
			[OriginalName("MESSAGE_ENCODING_UNKNOWN")]
			Unknown,
			[OriginalName("LENGTH_PREFIXED")]
			LengthPrefixed,
			[OriginalName("DELIMITED")]
			Delimited
		}

		public enum JsonFormat
		{
			[OriginalName("JSON_FORMAT_UNKNOWN")]
			Unknown,
			[OriginalName("ALLOW")]
			Allow,
			[OriginalName("LEGACY_BEST_EFFORT")]
			LegacyBestEffort
		}

		public enum EnforceNamingStyle
		{
			[OriginalName("ENFORCE_NAMING_STYLE_UNKNOWN")]
			Unknown,
			[OriginalName("STYLE2024")]
			Style2024,
			[OriginalName("STYLE_LEGACY")]
			StyleLegacy
		}

		[DebuggerDisplay("{ToString(),nq}")]
		public sealed class VisibilityFeature : IMessage<VisibilityFeature>, IMessage, IEquatable<VisibilityFeature>, IDeepCloneable<VisibilityFeature>, IBufferMessage
		{
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static class Types
			{
				public enum DefaultSymbolVisibility
				{
					[OriginalName("DEFAULT_SYMBOL_VISIBILITY_UNKNOWN")]
					Unknown,
					[OriginalName("EXPORT_ALL")]
					ExportAll,
					[OriginalName("EXPORT_TOP_LEVEL")]
					ExportTopLevel,
					[OriginalName("LOCAL_ALL")]
					LocalAll,
					[OriginalName("STRICT")]
					Strict
				}
			}

			private static readonly MessageParser<VisibilityFeature> _parser = new MessageParser<VisibilityFeature>(() => new VisibilityFeature());

			private UnknownFieldSet _unknownFields;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<VisibilityFeature> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => FeatureSet.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public VisibilityFeature()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public VisibilityFeature(VisibilityFeature other)
				: this()
			{
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public VisibilityFeature Clone()
			{
				return new VisibilityFeature(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as VisibilityFeature);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(VisibilityFeature other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				return object.Equals(_unknownFields, other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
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
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(VisibilityFeature other)
			{
				if (other != null)
				{
					_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
				}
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
					_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				}
			}
		}
	}

	private static readonly MessageParser<FeatureSet> _parser = new MessageParser<FeatureSet>(() => new FeatureSet());

	private UnknownFieldSet _unknownFields;

	internal ExtensionSet<FeatureSet> _extensions;

	private int _hasBits0;

	public const int FieldPresenceFieldNumber = 1;

	private static readonly Types.FieldPresence FieldPresenceDefaultValue = Types.FieldPresence.Unknown;

	private Types.FieldPresence fieldPresence_;

	public const int EnumTypeFieldNumber = 2;

	private static readonly Types.EnumType EnumTypeDefaultValue = Types.EnumType.Unknown;

	private Types.EnumType enumType_;

	public const int RepeatedFieldEncodingFieldNumber = 3;

	private static readonly Types.RepeatedFieldEncoding RepeatedFieldEncodingDefaultValue = Types.RepeatedFieldEncoding.Unknown;

	private Types.RepeatedFieldEncoding repeatedFieldEncoding_;

	public const int Utf8ValidationFieldNumber = 4;

	private static readonly Types.Utf8Validation Utf8ValidationDefaultValue = Types.Utf8Validation.Unknown;

	private Types.Utf8Validation utf8Validation_;

	public const int MessageEncodingFieldNumber = 5;

	private static readonly Types.MessageEncoding MessageEncodingDefaultValue = Types.MessageEncoding.Unknown;

	private Types.MessageEncoding messageEncoding_;

	public const int JsonFormatFieldNumber = 6;

	private static readonly Types.JsonFormat JsonFormatDefaultValue = Types.JsonFormat.Unknown;

	private Types.JsonFormat jsonFormat_;

	public const int EnforceNamingStyleFieldNumber = 7;

	private static readonly Types.EnforceNamingStyle EnforceNamingStyleDefaultValue = Types.EnforceNamingStyle.Unknown;

	private Types.EnforceNamingStyle enforceNamingStyle_;

	public const int DefaultSymbolVisibilityFieldNumber = 8;

	private static readonly Types.VisibilityFeature.Types.DefaultSymbolVisibility DefaultSymbolVisibilityDefaultValue = Types.VisibilityFeature.Types.DefaultSymbolVisibility.Unknown;

	private Types.VisibilityFeature.Types.DefaultSymbolVisibility defaultSymbolVisibility_;

	private ExtensionSet<FeatureSet> _Extensions => _extensions;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FeatureSet> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => DescriptorReflection.Descriptor.MessageTypes[19];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.FieldPresence FieldPresence
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return fieldPresence_;
			}
			return FieldPresenceDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			fieldPresence_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFieldPresence => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.EnumType EnumType
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return enumType_;
			}
			return EnumTypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			enumType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEnumType => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.RepeatedFieldEncoding RepeatedFieldEncoding
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return repeatedFieldEncoding_;
			}
			return RepeatedFieldEncodingDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			repeatedFieldEncoding_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRepeatedFieldEncoding => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Utf8Validation Utf8Validation
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return utf8Validation_;
			}
			return Utf8ValidationDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			utf8Validation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUtf8Validation => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.MessageEncoding MessageEncoding
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return messageEncoding_;
			}
			return MessageEncodingDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			messageEncoding_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMessageEncoding => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.JsonFormat JsonFormat
	{
		get
		{
			if ((_hasBits0 & 0x20) != 0)
			{
				return jsonFormat_;
			}
			return JsonFormatDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			jsonFormat_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasJsonFormat => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.EnforceNamingStyle EnforceNamingStyle
	{
		get
		{
			if ((_hasBits0 & 0x40) != 0)
			{
				return enforceNamingStyle_;
			}
			return EnforceNamingStyleDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			enforceNamingStyle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEnforceNamingStyle => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.VisibilityFeature.Types.DefaultSymbolVisibility DefaultSymbolVisibility
	{
		get
		{
			if ((_hasBits0 & 0x80) != 0)
			{
				return defaultSymbolVisibility_;
			}
			return DefaultSymbolVisibilityDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			defaultSymbolVisibility_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDefaultSymbolVisibility => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FeatureSet()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FeatureSet(FeatureSet other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		fieldPresence_ = other.fieldPresence_;
		enumType_ = other.enumType_;
		repeatedFieldEncoding_ = other.repeatedFieldEncoding_;
		utf8Validation_ = other.utf8Validation_;
		messageEncoding_ = other.messageEncoding_;
		jsonFormat_ = other.jsonFormat_;
		enforceNamingStyle_ = other.enforceNamingStyle_;
		defaultSymbolVisibility_ = other.defaultSymbolVisibility_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
		_extensions = ExtensionSet.Clone(other._extensions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FeatureSet Clone()
	{
		return new FeatureSet(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFieldPresence()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEnumType()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRepeatedFieldEncoding()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUtf8Validation()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMessageEncoding()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearJsonFormat()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEnforceNamingStyle()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDefaultSymbolVisibility()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FeatureSet);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FeatureSet other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FieldPresence != other.FieldPresence)
		{
			return false;
		}
		if (EnumType != other.EnumType)
		{
			return false;
		}
		if (RepeatedFieldEncoding != other.RepeatedFieldEncoding)
		{
			return false;
		}
		if (Utf8Validation != other.Utf8Validation)
		{
			return false;
		}
		if (MessageEncoding != other.MessageEncoding)
		{
			return false;
		}
		if (JsonFormat != other.JsonFormat)
		{
			return false;
		}
		if (EnforceNamingStyle != other.EnforceNamingStyle)
		{
			return false;
		}
		if (DefaultSymbolVisibility != other.DefaultSymbolVisibility)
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
		if (HasFieldPresence)
		{
			num ^= FieldPresence.GetHashCode();
		}
		if (HasEnumType)
		{
			num ^= EnumType.GetHashCode();
		}
		if (HasRepeatedFieldEncoding)
		{
			num ^= RepeatedFieldEncoding.GetHashCode();
		}
		if (HasUtf8Validation)
		{
			num ^= Utf8Validation.GetHashCode();
		}
		if (HasMessageEncoding)
		{
			num ^= MessageEncoding.GetHashCode();
		}
		if (HasJsonFormat)
		{
			num ^= JsonFormat.GetHashCode();
		}
		if (HasEnforceNamingStyle)
		{
			num ^= EnforceNamingStyle.GetHashCode();
		}
		if (HasDefaultSymbolVisibility)
		{
			num ^= DefaultSymbolVisibility.GetHashCode();
		}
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
		if (HasFieldPresence)
		{
			output.WriteRawTag(8);
			output.WriteEnum((int)FieldPresence);
		}
		if (HasEnumType)
		{
			output.WriteRawTag(16);
			output.WriteEnum((int)EnumType);
		}
		if (HasRepeatedFieldEncoding)
		{
			output.WriteRawTag(24);
			output.WriteEnum((int)RepeatedFieldEncoding);
		}
		if (HasUtf8Validation)
		{
			output.WriteRawTag(32);
			output.WriteEnum((int)Utf8Validation);
		}
		if (HasMessageEncoding)
		{
			output.WriteRawTag(40);
			output.WriteEnum((int)MessageEncoding);
		}
		if (HasJsonFormat)
		{
			output.WriteRawTag(48);
			output.WriteEnum((int)JsonFormat);
		}
		if (HasEnforceNamingStyle)
		{
			output.WriteRawTag(56);
			output.WriteEnum((int)EnforceNamingStyle);
		}
		if (HasDefaultSymbolVisibility)
		{
			output.WriteRawTag(64);
			output.WriteEnum((int)DefaultSymbolVisibility);
		}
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
		if (HasFieldPresence)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FieldPresence);
		}
		if (HasEnumType)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EnumType);
		}
		if (HasRepeatedFieldEncoding)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RepeatedFieldEncoding);
		}
		if (HasUtf8Validation)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Utf8Validation);
		}
		if (HasMessageEncoding)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MessageEncoding);
		}
		if (HasJsonFormat)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)JsonFormat);
		}
		if (HasEnforceNamingStyle)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EnforceNamingStyle);
		}
		if (HasDefaultSymbolVisibility)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DefaultSymbolVisibility);
		}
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
	public void MergeFrom(FeatureSet other)
	{
		if (other != null)
		{
			if (other.HasFieldPresence)
			{
				FieldPresence = other.FieldPresence;
			}
			if (other.HasEnumType)
			{
				EnumType = other.EnumType;
			}
			if (other.HasRepeatedFieldEncoding)
			{
				RepeatedFieldEncoding = other.RepeatedFieldEncoding;
			}
			if (other.HasUtf8Validation)
			{
				Utf8Validation = other.Utf8Validation;
			}
			if (other.HasMessageEncoding)
			{
				MessageEncoding = other.MessageEncoding;
			}
			if (other.HasJsonFormat)
			{
				JsonFormat = other.JsonFormat;
			}
			if (other.HasEnforceNamingStyle)
			{
				EnforceNamingStyle = other.EnforceNamingStyle;
			}
			if (other.HasDefaultSymbolVisibility)
			{
				DefaultSymbolVisibility = other.DefaultSymbolVisibility;
			}
			ExtensionSet.MergeFrom(ref _extensions, other._extensions);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
			case 8u:
				FieldPresence = (Types.FieldPresence)input.ReadEnum();
				continue;
			case 16u:
				EnumType = (Types.EnumType)input.ReadEnum();
				continue;
			case 24u:
				RepeatedFieldEncoding = (Types.RepeatedFieldEncoding)input.ReadEnum();
				continue;
			case 32u:
				Utf8Validation = (Types.Utf8Validation)input.ReadEnum();
				continue;
			case 40u:
				MessageEncoding = (Types.MessageEncoding)input.ReadEnum();
				continue;
			case 48u:
				JsonFormat = (Types.JsonFormat)input.ReadEnum();
				continue;
			case 56u:
				EnforceNamingStyle = (Types.EnforceNamingStyle)input.ReadEnum();
				continue;
			case 64u:
				DefaultSymbolVisibility = (Types.VisibilityFeature.Types.DefaultSymbolVisibility)input.ReadEnum();
				continue;
			}
			if (!ExtensionSet.TryMergeFieldFrom(ref _extensions, ref input))
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
		}
	}

	public TValue GetExtension<TValue>(Extension<FeatureSet, TValue> extension)
	{
		return ExtensionSet.Get(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<FeatureSet, TValue> extension)
	{
		return ExtensionSet.Get(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<FeatureSet, TValue> extension)
	{
		return ExtensionSet.GetOrInitialize(ref _extensions, extension);
	}

	public void SetExtension<TValue>(Extension<FeatureSet, TValue> extension, TValue value)
	{
		ExtensionSet.Set(ref _extensions, extension, value);
	}

	public bool HasExtension<TValue>(Extension<FeatureSet, TValue> extension)
	{
		return ExtensionSet.Has(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(Extension<FeatureSet, TValue> extension)
	{
		ExtensionSet.Clear(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(RepeatedExtension<FeatureSet, TValue> extension)
	{
		ExtensionSet.Clear(ref _extensions, extension);
	}
}
