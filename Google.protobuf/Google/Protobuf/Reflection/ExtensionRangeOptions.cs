using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ExtensionRangeOptions : IExtendableMessage<ExtensionRangeOptions>, IMessage<ExtensionRangeOptions>, IMessage, IEquatable<ExtensionRangeOptions>, IDeepCloneable<ExtensionRangeOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum VerificationState
		{
			[OriginalName("DECLARATION")]
			Declaration,
			[OriginalName("UNVERIFIED")]
			Unverified
		}

		[DebuggerDisplay("{ToString(),nq}")]
		public sealed class Declaration : IMessage<Declaration>, IMessage, IEquatable<Declaration>, IDeepCloneable<Declaration>, IBufferMessage
		{
			private static readonly MessageParser<Declaration> _parser = new MessageParser<Declaration>(() => new Declaration());

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int NumberFieldNumber = 1;

			private static readonly int NumberDefaultValue = 0;

			private int number_;

			public const int FullNameFieldNumber = 2;

			private static readonly string FullNameDefaultValue = "";

			private string fullName_;

			public const int TypeFieldNumber = 3;

			private static readonly string TypeDefaultValue = "";

			private string type_;

			public const int ReservedFieldNumber = 5;

			private static readonly bool ReservedDefaultValue = false;

			private bool reserved_;

			public const int RepeatedFieldNumber = 6;

			private static readonly bool RepeatedDefaultValue = false;

			private bool repeated_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<Declaration> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => ExtensionRangeOptions.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int Number
			{
				get
				{
					if ((_hasBits0 & 1) != 0)
					{
						return number_;
					}
					return NumberDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					number_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasNumber => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string FullName
			{
				get
				{
					return fullName_ ?? FullNameDefaultValue;
				}
				set
				{
					fullName_ = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasFullName => fullName_ != null;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string Type
			{
				get
				{
					return type_ ?? TypeDefaultValue;
				}
				set
				{
					type_ = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasType => type_ != null;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Reserved
			{
				get
				{
					if ((_hasBits0 & 2) != 0)
					{
						return reserved_;
					}
					return ReservedDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					reserved_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasReserved => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Repeated
			{
				get
				{
					if ((_hasBits0 & 4) != 0)
					{
						return repeated_;
					}
					return RepeatedDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					repeated_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasRepeated => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Declaration()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Declaration(Declaration other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				number_ = other.number_;
				fullName_ = other.fullName_;
				type_ = other.type_;
				reserved_ = other.reserved_;
				repeated_ = other.repeated_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Declaration Clone()
			{
				return new Declaration(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearNumber()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearFullName()
			{
				fullName_ = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearType()
			{
				type_ = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearReserved()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearRepeated()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as Declaration);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(Declaration other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (Number != other.Number)
				{
					return false;
				}
				if (FullName != other.FullName)
				{
					return false;
				}
				if (Type != other.Type)
				{
					return false;
				}
				if (Reserved != other.Reserved)
				{
					return false;
				}
				if (Repeated != other.Repeated)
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
				if (HasNumber)
				{
					num ^= Number.GetHashCode();
				}
				if (HasFullName)
				{
					num ^= FullName.GetHashCode();
				}
				if (HasType)
				{
					num ^= Type.GetHashCode();
				}
				if (HasReserved)
				{
					num ^= Reserved.GetHashCode();
				}
				if (HasRepeated)
				{
					num ^= Repeated.GetHashCode();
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
				if (HasNumber)
				{
					output.WriteRawTag(8);
					output.WriteInt32(Number);
				}
				if (HasFullName)
				{
					output.WriteRawTag(18);
					output.WriteString(FullName);
				}
				if (HasType)
				{
					output.WriteRawTag(26);
					output.WriteString(Type);
				}
				if (HasReserved)
				{
					output.WriteRawTag(40);
					output.WriteBool(Reserved);
				}
				if (HasRepeated)
				{
					output.WriteRawTag(48);
					output.WriteBool(Repeated);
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
				if (HasNumber)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(Number);
				}
				if (HasFullName)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(FullName);
				}
				if (HasType)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(Type);
				}
				if (HasReserved)
				{
					num += 2;
				}
				if (HasRepeated)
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
			public void MergeFrom(Declaration other)
			{
				if (other != null)
				{
					if (other.HasNumber)
					{
						Number = other.Number;
					}
					if (other.HasFullName)
					{
						FullName = other.FullName;
					}
					if (other.HasType)
					{
						Type = other.Type;
					}
					if (other.HasReserved)
					{
						Reserved = other.Reserved;
					}
					if (other.HasRepeated)
					{
						Repeated = other.Repeated;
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
						Number = input.ReadInt32();
						break;
					case 18u:
						FullName = input.ReadString();
						break;
					case 26u:
						Type = input.ReadString();
						break;
					case 40u:
						Reserved = input.ReadBool();
						break;
					case 48u:
						Repeated = input.ReadBool();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<ExtensionRangeOptions> _parser = new MessageParser<ExtensionRangeOptions>(() => new ExtensionRangeOptions());

	private UnknownFieldSet _unknownFields;

	internal ExtensionSet<ExtensionRangeOptions> _extensions;

	private int _hasBits0;

	public const int UninterpretedOptionFieldNumber = 999;

	private static readonly FieldCodec<UninterpretedOption> _repeated_uninterpretedOption_codec = FieldCodec.ForMessage(7994u, Google.Protobuf.Reflection.UninterpretedOption.Parser);

	private readonly RepeatedField<UninterpretedOption> uninterpretedOption_ = new RepeatedField<UninterpretedOption>();

	public const int DeclarationFieldNumber = 2;

	private static readonly FieldCodec<Types.Declaration> _repeated_declaration_codec = FieldCodec.ForMessage(18u, Types.Declaration.Parser);

	private readonly RepeatedField<Types.Declaration> declaration_ = new RepeatedField<Types.Declaration>();

	public const int FeaturesFieldNumber = 50;

	private FeatureSet features_;

	public const int VerificationFieldNumber = 3;

	private static readonly Types.VerificationState VerificationDefaultValue = Types.VerificationState.Unverified;

	private Types.VerificationState verification_;

	private ExtensionSet<ExtensionRangeOptions> _Extensions => _extensions;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ExtensionRangeOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => DescriptorReflection.Descriptor.MessageTypes[3];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<UninterpretedOption> UninterpretedOption => uninterpretedOption_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Types.Declaration> Declaration => declaration_;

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
	public Types.VerificationState Verification
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return verification_;
			}
			return VerificationDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			verification_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVerification => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExtensionRangeOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExtensionRangeOptions(ExtensionRangeOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		uninterpretedOption_ = other.uninterpretedOption_.Clone();
		declaration_ = other.declaration_.Clone();
		features_ = ((other.features_ != null) ? other.features_.Clone() : null);
		verification_ = other.verification_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
		_extensions = ExtensionSet.Clone(other._extensions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExtensionRangeOptions Clone()
	{
		return new ExtensionRangeOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVerification()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ExtensionRangeOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ExtensionRangeOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!uninterpretedOption_.Equals(other.uninterpretedOption_))
		{
			return false;
		}
		if (!declaration_.Equals(other.declaration_))
		{
			return false;
		}
		if (!object.Equals(Features, other.Features))
		{
			return false;
		}
		if (Verification != other.Verification)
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
		num ^= uninterpretedOption_.GetHashCode();
		num ^= declaration_.GetHashCode();
		if (features_ != null)
		{
			num ^= Features.GetHashCode();
		}
		if (HasVerification)
		{
			num ^= Verification.GetHashCode();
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
		declaration_.WriteTo(ref output, _repeated_declaration_codec);
		if (HasVerification)
		{
			output.WriteRawTag(24);
			output.WriteEnum((int)Verification);
		}
		if (features_ != null)
		{
			output.WriteRawTag(146, 3);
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
		num += uninterpretedOption_.CalculateSize(_repeated_uninterpretedOption_codec);
		num += declaration_.CalculateSize(_repeated_declaration_codec);
		if (features_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(Features);
		}
		if (HasVerification)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Verification);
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
	public void MergeFrom(ExtensionRangeOptions other)
	{
		if (other == null)
		{
			return;
		}
		uninterpretedOption_.Add(other.uninterpretedOption_);
		declaration_.Add(other.declaration_);
		if (other.features_ != null)
		{
			if (features_ == null)
			{
				Features = new FeatureSet();
			}
			Features.MergeFrom(other.Features);
		}
		if (other.HasVerification)
		{
			Verification = other.Verification;
		}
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
			case 18u:
				declaration_.AddEntriesFrom(ref input, _repeated_declaration_codec);
				break;
			case 24u:
				Verification = (Types.VerificationState)input.ReadEnum();
				break;
			case 402u:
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

	public TValue GetExtension<TValue>(Extension<ExtensionRangeOptions, TValue> extension)
	{
		return ExtensionSet.Get(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<ExtensionRangeOptions, TValue> extension)
	{
		return ExtensionSet.Get(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<ExtensionRangeOptions, TValue> extension)
	{
		return ExtensionSet.GetOrInitialize(ref _extensions, extension);
	}

	public void SetExtension<TValue>(Extension<ExtensionRangeOptions, TValue> extension, TValue value)
	{
		ExtensionSet.Set(ref _extensions, extension, value);
	}

	public bool HasExtension<TValue>(Extension<ExtensionRangeOptions, TValue> extension)
	{
		return ExtensionSet.Has(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(Extension<ExtensionRangeOptions, TValue> extension)
	{
		ExtensionSet.Clear(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(RepeatedExtension<ExtensionRangeOptions, TValue> extension)
	{
		ExtensionSet.Clear(ref _extensions, extension);
	}
}
