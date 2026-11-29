using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class EnumOptions : IExtendableMessage<EnumOptions>, IMessage<EnumOptions>, IMessage, IEquatable<EnumOptions>, IDeepCloneable<EnumOptions>, IBufferMessage
{
	private static readonly MessageParser<EnumOptions> _parser = new MessageParser<EnumOptions>(() => new EnumOptions());

	private UnknownFieldSet _unknownFields;

	internal ExtensionSet<EnumOptions> _extensions;

	private int _hasBits0;

	public const int AllowAliasFieldNumber = 2;

	private static readonly bool AllowAliasDefaultValue = false;

	private bool allowAlias_;

	public const int DeprecatedFieldNumber = 3;

	private static readonly bool DeprecatedDefaultValue = false;

	private bool deprecated_;

	public const int DeprecatedLegacyJsonFieldConflictsFieldNumber = 6;

	private static readonly bool DeprecatedLegacyJsonFieldConflictsDefaultValue = false;

	private bool deprecatedLegacyJsonFieldConflicts_;

	public const int FeaturesFieldNumber = 7;

	private FeatureSet features_;

	public const int UninterpretedOptionFieldNumber = 999;

	private static readonly FieldCodec<UninterpretedOption> _repeated_uninterpretedOption_codec = FieldCodec.ForMessage(7994u, Google.Protobuf.Reflection.UninterpretedOption.Parser);

	private readonly RepeatedField<UninterpretedOption> uninterpretedOption_ = new RepeatedField<UninterpretedOption>();

	private ExtensionSet<EnumOptions> _Extensions => _extensions;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EnumOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => DescriptorReflection.Descriptor.MessageTypes[14];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AllowAlias
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return allowAlias_;
			}
			return AllowAliasDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			allowAlias_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAllowAlias => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Deprecated
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return deprecated_;
			}
			return DeprecatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			deprecated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecated => (_hasBits0 & 2) != 0;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DeprecatedLegacyJsonFieldConflicts
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return deprecatedLegacyJsonFieldConflicts_;
			}
			return DeprecatedLegacyJsonFieldConflictsDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			deprecatedLegacyJsonFieldConflicts_ = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecatedLegacyJsonFieldConflicts => (_hasBits0 & 4) != 0;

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
	public EnumOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnumOptions(EnumOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		allowAlias_ = other.allowAlias_;
		deprecated_ = other.deprecated_;
		deprecatedLegacyJsonFieldConflicts_ = other.deprecatedLegacyJsonFieldConflicts_;
		features_ = ((other.features_ != null) ? other.features_.Clone() : null);
		uninterpretedOption_ = other.uninterpretedOption_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
		_extensions = ExtensionSet.Clone(other._extensions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnumOptions Clone()
	{
		return new EnumOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAllowAlias()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecated()
	{
		_hasBits0 &= -3;
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecatedLegacyJsonFieldConflicts()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EnumOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EnumOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AllowAlias != other.AllowAlias)
		{
			return false;
		}
		if (Deprecated != other.Deprecated)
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
		if (HasAllowAlias)
		{
			num ^= AllowAlias.GetHashCode();
		}
		if (HasDeprecated)
		{
			num ^= Deprecated.GetHashCode();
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
		if (HasAllowAlias)
		{
			output.WriteRawTag(16);
			output.WriteBool(AllowAlias);
		}
		if (HasDeprecated)
		{
			output.WriteRawTag(24);
			output.WriteBool(Deprecated);
		}
		if (HasDeprecatedLegacyJsonFieldConflicts)
		{
			output.WriteRawTag(48);
			output.WriteBool(DeprecatedLegacyJsonFieldConflicts);
		}
		if (features_ != null)
		{
			output.WriteRawTag(58);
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
		if (HasAllowAlias)
		{
			num += 2;
		}
		if (HasDeprecated)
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
	public void MergeFrom(EnumOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasAllowAlias)
		{
			AllowAlias = other.AllowAlias;
		}
		if (other.HasDeprecated)
		{
			Deprecated = other.Deprecated;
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
			case 16u:
				AllowAlias = input.ReadBool();
				break;
			case 24u:
				Deprecated = input.ReadBool();
				break;
			case 48u:
				DeprecatedLegacyJsonFieldConflicts = input.ReadBool();
				break;
			case 58u:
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

	public TValue GetExtension<TValue>(Extension<EnumOptions, TValue> extension)
	{
		return ExtensionSet.Get(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<EnumOptions, TValue> extension)
	{
		return ExtensionSet.Get(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<EnumOptions, TValue> extension)
	{
		return ExtensionSet.GetOrInitialize(ref _extensions, extension);
	}

	public void SetExtension<TValue>(Extension<EnumOptions, TValue> extension, TValue value)
	{
		ExtensionSet.Set(ref _extensions, extension, value);
	}

	public bool HasExtension<TValue>(Extension<EnumOptions, TValue> extension)
	{
		return ExtensionSet.Has(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(Extension<EnumOptions, TValue> extension)
	{
		ExtensionSet.Clear(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(RepeatedExtension<EnumOptions, TValue> extension)
	{
		ExtensionSet.Clear(ref _extensions, extension);
	}
}
