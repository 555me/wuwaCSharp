using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class FieldOptions : IExtendableMessage<FieldOptions>, IMessage<FieldOptions>, IMessage, IEquatable<FieldOptions>, IDeepCloneable<FieldOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum CType
		{
			[OriginalName("STRING")]
			String,
			[OriginalName("CORD")]
			Cord,
			[OriginalName("STRING_PIECE")]
			StringPiece
		}

		public enum JSType
		{
			[OriginalName("JS_NORMAL")]
			JsNormal,
			[OriginalName("JS_STRING")]
			JsString,
			[OriginalName("JS_NUMBER")]
			JsNumber
		}

		public enum OptionRetention
		{
			[OriginalName("RETENTION_UNKNOWN")]
			RetentionUnknown,
			[OriginalName("RETENTION_RUNTIME")]
			RetentionRuntime,
			[OriginalName("RETENTION_SOURCE")]
			RetentionSource
		}

		public enum OptionTargetType
		{
			[OriginalName("TARGET_TYPE_UNKNOWN")]
			TargetTypeUnknown,
			[OriginalName("TARGET_TYPE_FILE")]
			TargetTypeFile,
			[OriginalName("TARGET_TYPE_EXTENSION_RANGE")]
			TargetTypeExtensionRange,
			[OriginalName("TARGET_TYPE_MESSAGE")]
			TargetTypeMessage,
			[OriginalName("TARGET_TYPE_FIELD")]
			TargetTypeField,
			[OriginalName("TARGET_TYPE_ONEOF")]
			TargetTypeOneof,
			[OriginalName("TARGET_TYPE_ENUM")]
			TargetTypeEnum,
			[OriginalName("TARGET_TYPE_ENUM_ENTRY")]
			TargetTypeEnumEntry,
			[OriginalName("TARGET_TYPE_SERVICE")]
			TargetTypeService,
			[OriginalName("TARGET_TYPE_METHOD")]
			TargetTypeMethod
		}

		[DebuggerDisplay("{ToString(),nq}")]
		public sealed class EditionDefault : IMessage<EditionDefault>, IMessage, IEquatable<EditionDefault>, IDeepCloneable<EditionDefault>, IBufferMessage
		{
			private static readonly MessageParser<EditionDefault> _parser = new MessageParser<EditionDefault>(() => new EditionDefault());

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int EditionFieldNumber = 3;

			private static readonly Edition EditionDefaultValue = Edition.Unknown;

			private Edition edition_;

			public const int ValueFieldNumber = 2;

			private static readonly string ValueDefaultValue = "";

			private string value_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<EditionDefault> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => FieldOptions.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Edition Edition
			{
				get
				{
					if ((_hasBits0 & 1) != 0)
					{
						return edition_;
					}
					return EditionDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					edition_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasEdition => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string Value
			{
				get
				{
					return value_ ?? ValueDefaultValue;
				}
				set
				{
					value_ = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasValue => value_ != null;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EditionDefault()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EditionDefault(EditionDefault other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				edition_ = other.edition_;
				value_ = other.value_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EditionDefault Clone()
			{
				return new EditionDefault(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearEdition()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearValue()
			{
				value_ = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as EditionDefault);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(EditionDefault other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (Edition != other.Edition)
				{
					return false;
				}
				if (Value != other.Value)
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
				if (HasEdition)
				{
					num ^= Edition.GetHashCode();
				}
				if (HasValue)
				{
					num ^= Value.GetHashCode();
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
				if (HasValue)
				{
					output.WriteRawTag(18);
					output.WriteString(Value);
				}
				if (HasEdition)
				{
					output.WriteRawTag(24);
					output.WriteEnum((int)Edition);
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
				if (HasEdition)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)Edition);
				}
				if (HasValue)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(Value);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(EditionDefault other)
			{
				if (other != null)
				{
					if (other.HasEdition)
					{
						Edition = other.Edition;
					}
					if (other.HasValue)
					{
						Value = other.Value;
					}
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
					default:
						_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
						break;
					case 18u:
						Value = input.ReadString();
						break;
					case 24u:
						Edition = (Edition)input.ReadEnum();
						break;
					}
				}
			}
		}

		[DebuggerDisplay("{ToString(),nq}")]
		public sealed class FeatureSupport : IMessage<FeatureSupport>, IMessage, IEquatable<FeatureSupport>, IDeepCloneable<FeatureSupport>, IBufferMessage
		{
			private static readonly MessageParser<FeatureSupport> _parser = new MessageParser<FeatureSupport>(() => new FeatureSupport());

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int EditionIntroducedFieldNumber = 1;

			private static readonly Edition EditionIntroducedDefaultValue = Edition.Unknown;

			private Edition editionIntroduced_;

			public const int EditionDeprecatedFieldNumber = 2;

			private static readonly Edition EditionDeprecatedDefaultValue = Edition.Unknown;

			private Edition editionDeprecated_;

			public const int DeprecationWarningFieldNumber = 3;

			private static readonly string DeprecationWarningDefaultValue = "";

			private string deprecationWarning_;

			public const int EditionRemovedFieldNumber = 4;

			private static readonly Edition EditionRemovedDefaultValue = Edition.Unknown;

			private Edition editionRemoved_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FeatureSupport> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => FieldOptions.Descriptor.NestedTypes[1];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Edition EditionIntroduced
			{
				get
				{
					if ((_hasBits0 & 1) != 0)
					{
						return editionIntroduced_;
					}
					return EditionIntroducedDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					editionIntroduced_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasEditionIntroduced => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Edition EditionDeprecated
			{
				get
				{
					if ((_hasBits0 & 2) != 0)
					{
						return editionDeprecated_;
					}
					return EditionDeprecatedDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					editionDeprecated_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasEditionDeprecated => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string DeprecationWarning
			{
				get
				{
					return deprecationWarning_ ?? DeprecationWarningDefaultValue;
				}
				set
				{
					deprecationWarning_ = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasDeprecationWarning => deprecationWarning_ != null;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Edition EditionRemoved
			{
				get
				{
					if ((_hasBits0 & 4) != 0)
					{
						return editionRemoved_;
					}
					return EditionRemovedDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					editionRemoved_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasEditionRemoved => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FeatureSupport()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FeatureSupport(FeatureSupport other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				editionIntroduced_ = other.editionIntroduced_;
				editionDeprecated_ = other.editionDeprecated_;
				deprecationWarning_ = other.deprecationWarning_;
				editionRemoved_ = other.editionRemoved_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FeatureSupport Clone()
			{
				return new FeatureSupport(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearEditionIntroduced()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearEditionDeprecated()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearDeprecationWarning()
			{
				deprecationWarning_ = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearEditionRemoved()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as FeatureSupport);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(FeatureSupport other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (EditionIntroduced != other.EditionIntroduced)
				{
					return false;
				}
				if (EditionDeprecated != other.EditionDeprecated)
				{
					return false;
				}
				if (DeprecationWarning != other.DeprecationWarning)
				{
					return false;
				}
				if (EditionRemoved != other.EditionRemoved)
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
				if (HasEditionIntroduced)
				{
					num ^= EditionIntroduced.GetHashCode();
				}
				if (HasEditionDeprecated)
				{
					num ^= EditionDeprecated.GetHashCode();
				}
				if (HasDeprecationWarning)
				{
					num ^= DeprecationWarning.GetHashCode();
				}
				if (HasEditionRemoved)
				{
					num ^= EditionRemoved.GetHashCode();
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
				if (HasEditionIntroduced)
				{
					output.WriteRawTag(8);
					output.WriteEnum((int)EditionIntroduced);
				}
				if (HasEditionDeprecated)
				{
					output.WriteRawTag(16);
					output.WriteEnum((int)EditionDeprecated);
				}
				if (HasDeprecationWarning)
				{
					output.WriteRawTag(26);
					output.WriteString(DeprecationWarning);
				}
				if (HasEditionRemoved)
				{
					output.WriteRawTag(32);
					output.WriteEnum((int)EditionRemoved);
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
				if (HasEditionIntroduced)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)EditionIntroduced);
				}
				if (HasEditionDeprecated)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)EditionDeprecated);
				}
				if (HasDeprecationWarning)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(DeprecationWarning);
				}
				if (HasEditionRemoved)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)EditionRemoved);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FeatureSupport other)
			{
				if (other != null)
				{
					if (other.HasEditionIntroduced)
					{
						EditionIntroduced = other.EditionIntroduced;
					}
					if (other.HasEditionDeprecated)
					{
						EditionDeprecated = other.EditionDeprecated;
					}
					if (other.HasDeprecationWarning)
					{
						DeprecationWarning = other.DeprecationWarning;
					}
					if (other.HasEditionRemoved)
					{
						EditionRemoved = other.EditionRemoved;
					}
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
					default:
						_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
						break;
					case 8u:
						EditionIntroduced = (Edition)input.ReadEnum();
						break;
					case 16u:
						EditionDeprecated = (Edition)input.ReadEnum();
						break;
					case 26u:
						DeprecationWarning = input.ReadString();
						break;
					case 32u:
						EditionRemoved = (Edition)input.ReadEnum();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<FieldOptions> _parser = new MessageParser<FieldOptions>(() => new FieldOptions());

	private UnknownFieldSet _unknownFields;

	internal ExtensionSet<FieldOptions> _extensions;

	private int _hasBits0;

	public const int CtypeFieldNumber = 1;

	private static readonly Types.CType CtypeDefaultValue = Types.CType.String;

	private Types.CType ctype_;

	public const int PackedFieldNumber = 2;

	private static readonly bool PackedDefaultValue = false;

	private bool packed_;

	public const int JstypeFieldNumber = 6;

	private static readonly Types.JSType JstypeDefaultValue = Types.JSType.JsNormal;

	private Types.JSType jstype_;

	public const int LazyFieldNumber = 5;

	private static readonly bool LazyDefaultValue = false;

	private bool lazy_;

	public const int UnverifiedLazyFieldNumber = 15;

	private static readonly bool UnverifiedLazyDefaultValue = false;

	private bool unverifiedLazy_;

	public const int DeprecatedFieldNumber = 3;

	private static readonly bool DeprecatedDefaultValue = false;

	private bool deprecated_;

	public const int WeakFieldNumber = 10;

	private static readonly bool WeakDefaultValue = false;

	private bool weak_;

	public const int DebugRedactFieldNumber = 16;

	private static readonly bool DebugRedactDefaultValue = false;

	private bool debugRedact_;

	public const int RetentionFieldNumber = 17;

	private static readonly Types.OptionRetention RetentionDefaultValue = Types.OptionRetention.RetentionUnknown;

	private Types.OptionRetention retention_;

	public const int TargetsFieldNumber = 19;

	private static readonly FieldCodec<Types.OptionTargetType> _repeated_targets_codec = FieldCodec.ForEnum(152u, (Types.OptionTargetType x) => (int)x, (int x) => (Types.OptionTargetType)x);

	private readonly RepeatedField<Types.OptionTargetType> targets_ = new RepeatedField<Types.OptionTargetType>();

	public const int EditionDefaultsFieldNumber = 20;

	private static readonly FieldCodec<Types.EditionDefault> _repeated_editionDefaults_codec = FieldCodec.ForMessage(162u, Types.EditionDefault.Parser);

	private readonly RepeatedField<Types.EditionDefault> editionDefaults_ = new RepeatedField<Types.EditionDefault>();

	public const int FeaturesFieldNumber = 21;

	private FeatureSet features_;

	public const int FeatureSupportFieldNumber = 22;

	private Types.FeatureSupport featureSupport_;

	public const int UninterpretedOptionFieldNumber = 999;

	private static readonly FieldCodec<UninterpretedOption> _repeated_uninterpretedOption_codec = FieldCodec.ForMessage(7994u, Google.Protobuf.Reflection.UninterpretedOption.Parser);

	private readonly RepeatedField<UninterpretedOption> uninterpretedOption_ = new RepeatedField<UninterpretedOption>();

	private ExtensionSet<FieldOptions> _Extensions => _extensions;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FieldOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => DescriptorReflection.Descriptor.MessageTypes[12];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.CType Ctype
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return ctype_;
			}
			return CtypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			ctype_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCtype => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Packed
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return packed_;
			}
			return PackedDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			packed_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPacked => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.JSType Jstype
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return jstype_;
			}
			return JstypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			jstype_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasJstype => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Lazy
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return lazy_;
			}
			return LazyDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			lazy_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLazy => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UnverifiedLazy
	{
		get
		{
			if ((_hasBits0 & 0x40) != 0)
			{
				return unverifiedLazy_;
			}
			return UnverifiedLazyDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			unverifiedLazy_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUnverifiedLazy => (_hasBits0 & 0x40) != 0;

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
	public bool Weak
	{
		get
		{
			if ((_hasBits0 & 0x20) != 0)
			{
				return weak_;
			}
			return WeakDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			weak_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasWeak => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DebugRedact
	{
		get
		{
			if ((_hasBits0 & 0x80) != 0)
			{
				return debugRedact_;
			}
			return DebugRedactDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			debugRedact_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDebugRedact => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.OptionRetention Retention
	{
		get
		{
			if ((_hasBits0 & 0x100) != 0)
			{
				return retention_;
			}
			return RetentionDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			retention_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRetention => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Types.OptionTargetType> Targets => targets_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Types.EditionDefault> EditionDefaults => editionDefaults_;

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
	public Types.FeatureSupport FeatureSupport
	{
		get
		{
			return featureSupport_;
		}
		set
		{
			featureSupport_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<UninterpretedOption> UninterpretedOption => uninterpretedOption_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldOptions(FieldOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		ctype_ = other.ctype_;
		packed_ = other.packed_;
		jstype_ = other.jstype_;
		lazy_ = other.lazy_;
		unverifiedLazy_ = other.unverifiedLazy_;
		deprecated_ = other.deprecated_;
		weak_ = other.weak_;
		debugRedact_ = other.debugRedact_;
		retention_ = other.retention_;
		targets_ = other.targets_.Clone();
		editionDefaults_ = other.editionDefaults_.Clone();
		features_ = ((other.features_ != null) ? other.features_.Clone() : null);
		featureSupport_ = ((other.featureSupport_ != null) ? other.featureSupport_.Clone() : null);
		uninterpretedOption_ = other.uninterpretedOption_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
		_extensions = ExtensionSet.Clone(other._extensions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldOptions Clone()
	{
		return new FieldOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCtype()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPacked()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearJstype()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLazy()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUnverifiedLazy()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecated()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearWeak()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDebugRedact()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRetention()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FieldOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FieldOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Ctype != other.Ctype)
		{
			return false;
		}
		if (Packed != other.Packed)
		{
			return false;
		}
		if (Jstype != other.Jstype)
		{
			return false;
		}
		if (Lazy != other.Lazy)
		{
			return false;
		}
		if (UnverifiedLazy != other.UnverifiedLazy)
		{
			return false;
		}
		if (Deprecated != other.Deprecated)
		{
			return false;
		}
		if (Weak != other.Weak)
		{
			return false;
		}
		if (DebugRedact != other.DebugRedact)
		{
			return false;
		}
		if (Retention != other.Retention)
		{
			return false;
		}
		if (!targets_.Equals(other.targets_))
		{
			return false;
		}
		if (!editionDefaults_.Equals(other.editionDefaults_))
		{
			return false;
		}
		if (!object.Equals(Features, other.Features))
		{
			return false;
		}
		if (!object.Equals(FeatureSupport, other.FeatureSupport))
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
		if (HasCtype)
		{
			num ^= Ctype.GetHashCode();
		}
		if (HasPacked)
		{
			num ^= Packed.GetHashCode();
		}
		if (HasJstype)
		{
			num ^= Jstype.GetHashCode();
		}
		if (HasLazy)
		{
			num ^= Lazy.GetHashCode();
		}
		if (HasUnverifiedLazy)
		{
			num ^= UnverifiedLazy.GetHashCode();
		}
		if (HasDeprecated)
		{
			num ^= Deprecated.GetHashCode();
		}
		if (HasWeak)
		{
			num ^= Weak.GetHashCode();
		}
		if (HasDebugRedact)
		{
			num ^= DebugRedact.GetHashCode();
		}
		if (HasRetention)
		{
			num ^= Retention.GetHashCode();
		}
		num ^= targets_.GetHashCode();
		num ^= editionDefaults_.GetHashCode();
		if (features_ != null)
		{
			num ^= Features.GetHashCode();
		}
		if (featureSupport_ != null)
		{
			num ^= FeatureSupport.GetHashCode();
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
		if (HasCtype)
		{
			output.WriteRawTag(8);
			output.WriteEnum((int)Ctype);
		}
		if (HasPacked)
		{
			output.WriteRawTag(16);
			output.WriteBool(Packed);
		}
		if (HasDeprecated)
		{
			output.WriteRawTag(24);
			output.WriteBool(Deprecated);
		}
		if (HasLazy)
		{
			output.WriteRawTag(40);
			output.WriteBool(Lazy);
		}
		if (HasJstype)
		{
			output.WriteRawTag(48);
			output.WriteEnum((int)Jstype);
		}
		if (HasWeak)
		{
			output.WriteRawTag(80);
			output.WriteBool(Weak);
		}
		if (HasUnverifiedLazy)
		{
			output.WriteRawTag(120);
			output.WriteBool(UnverifiedLazy);
		}
		if (HasDebugRedact)
		{
			output.WriteRawTag(128, 1);
			output.WriteBool(DebugRedact);
		}
		if (HasRetention)
		{
			output.WriteRawTag(136, 1);
			output.WriteEnum((int)Retention);
		}
		targets_.WriteTo(ref output, _repeated_targets_codec);
		editionDefaults_.WriteTo(ref output, _repeated_editionDefaults_codec);
		if (features_ != null)
		{
			output.WriteRawTag(170, 1);
			output.WriteMessage(Features);
		}
		if (featureSupport_ != null)
		{
			output.WriteRawTag(178, 1);
			output.WriteMessage(FeatureSupport);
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
		if (HasCtype)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Ctype);
		}
		if (HasPacked)
		{
			num += 2;
		}
		if (HasJstype)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Jstype);
		}
		if (HasLazy)
		{
			num += 2;
		}
		if (HasUnverifiedLazy)
		{
			num += 2;
		}
		if (HasDeprecated)
		{
			num += 2;
		}
		if (HasWeak)
		{
			num += 2;
		}
		if (HasDebugRedact)
		{
			num += 3;
		}
		if (HasRetention)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)Retention);
		}
		num += targets_.CalculateSize(_repeated_targets_codec);
		num += editionDefaults_.CalculateSize(_repeated_editionDefaults_codec);
		if (features_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(Features);
		}
		if (featureSupport_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FeatureSupport);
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
	public void MergeFrom(FieldOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasCtype)
		{
			Ctype = other.Ctype;
		}
		if (other.HasPacked)
		{
			Packed = other.Packed;
		}
		if (other.HasJstype)
		{
			Jstype = other.Jstype;
		}
		if (other.HasLazy)
		{
			Lazy = other.Lazy;
		}
		if (other.HasUnverifiedLazy)
		{
			UnverifiedLazy = other.UnverifiedLazy;
		}
		if (other.HasDeprecated)
		{
			Deprecated = other.Deprecated;
		}
		if (other.HasWeak)
		{
			Weak = other.Weak;
		}
		if (other.HasDebugRedact)
		{
			DebugRedact = other.DebugRedact;
		}
		if (other.HasRetention)
		{
			Retention = other.Retention;
		}
		targets_.Add(other.targets_);
		editionDefaults_.Add(other.editionDefaults_);
		if (other.features_ != null)
		{
			if (features_ == null)
			{
				Features = new FeatureSet();
			}
			Features.MergeFrom(other.Features);
		}
		if (other.featureSupport_ != null)
		{
			if (featureSupport_ == null)
			{
				FeatureSupport = new Types.FeatureSupport();
			}
			FeatureSupport.MergeFrom(other.FeatureSupport);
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
				Ctype = (Types.CType)input.ReadEnum();
				break;
			case 16u:
				Packed = input.ReadBool();
				break;
			case 24u:
				Deprecated = input.ReadBool();
				break;
			case 40u:
				Lazy = input.ReadBool();
				break;
			case 48u:
				Jstype = (Types.JSType)input.ReadEnum();
				break;
			case 80u:
				Weak = input.ReadBool();
				break;
			case 120u:
				UnverifiedLazy = input.ReadBool();
				break;
			case 128u:
				DebugRedact = input.ReadBool();
				break;
			case 136u:
				Retention = (Types.OptionRetention)input.ReadEnum();
				break;
			case 152u:
			case 154u:
				targets_.AddEntriesFrom(ref input, _repeated_targets_codec);
				break;
			case 162u:
				editionDefaults_.AddEntriesFrom(ref input, _repeated_editionDefaults_codec);
				break;
			case 170u:
				if (features_ == null)
				{
					Features = new FeatureSet();
				}
				input.ReadMessage(Features);
				break;
			case 178u:
				if (featureSupport_ == null)
				{
					FeatureSupport = new Types.FeatureSupport();
				}
				input.ReadMessage(FeatureSupport);
				break;
			case 7994u:
				uninterpretedOption_.AddEntriesFrom(ref input, _repeated_uninterpretedOption_codec);
				break;
			}
		}
	}

	public TValue GetExtension<TValue>(Extension<FieldOptions, TValue> extension)
	{
		return ExtensionSet.Get(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<FieldOptions, TValue> extension)
	{
		return ExtensionSet.Get(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<FieldOptions, TValue> extension)
	{
		return ExtensionSet.GetOrInitialize(ref _extensions, extension);
	}

	public void SetExtension<TValue>(Extension<FieldOptions, TValue> extension, TValue value)
	{
		ExtensionSet.Set(ref _extensions, extension, value);
	}

	public bool HasExtension<TValue>(Extension<FieldOptions, TValue> extension)
	{
		return ExtensionSet.Has(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(Extension<FieldOptions, TValue> extension)
	{
		ExtensionSet.Clear(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(RepeatedExtension<FieldOptions, TValue> extension)
	{
		ExtensionSet.Clear(ref _extensions, extension);
	}
}
