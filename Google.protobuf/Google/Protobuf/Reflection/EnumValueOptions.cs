using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class EnumValueOptions : IExtendableMessage<EnumValueOptions>, IMessage<EnumValueOptions>, IMessage, IEquatable<EnumValueOptions>, IDeepCloneable<EnumValueOptions>, IBufferMessage
{
	private static readonly MessageParser<EnumValueOptions> _parser = new MessageParser<EnumValueOptions>(() => new EnumValueOptions());

	private UnknownFieldSet _unknownFields;

	internal ExtensionSet<EnumValueOptions> _extensions;

	private int _hasBits0;

	public const int DeprecatedFieldNumber = 1;

	private static readonly bool DeprecatedDefaultValue = false;

	private bool deprecated_;

	public const int FeaturesFieldNumber = 2;

	private FeatureSet features_;

	public const int DebugRedactFieldNumber = 3;

	private static readonly bool DebugRedactDefaultValue = false;

	private bool debugRedact_;

	public const int FeatureSupportFieldNumber = 4;

	private FieldOptions.Types.FeatureSupport featureSupport_;

	public const int UninterpretedOptionFieldNumber = 999;

	private static readonly FieldCodec<UninterpretedOption> _repeated_uninterpretedOption_codec = FieldCodec.ForMessage(7994u, Google.Protobuf.Reflection.UninterpretedOption.Parser);

	private readonly RepeatedField<UninterpretedOption> uninterpretedOption_ = new RepeatedField<UninterpretedOption>();

	private ExtensionSet<EnumValueOptions> _Extensions => _extensions;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EnumValueOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => DescriptorReflection.Descriptor.MessageTypes[15];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Deprecated
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return deprecated_;
			}
			return DeprecatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			deprecated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecated => (_hasBits0 & 1) != 0;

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
	public bool DebugRedact
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return debugRedact_;
			}
			return DebugRedactDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			debugRedact_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDebugRedact => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldOptions.Types.FeatureSupport FeatureSupport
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
	public EnumValueOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnumValueOptions(EnumValueOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		deprecated_ = other.deprecated_;
		features_ = ((other.features_ != null) ? other.features_.Clone() : null);
		debugRedact_ = other.debugRedact_;
		featureSupport_ = ((other.featureSupport_ != null) ? other.featureSupport_.Clone() : null);
		uninterpretedOption_ = other.uninterpretedOption_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
		_extensions = ExtensionSet.Clone(other._extensions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnumValueOptions Clone()
	{
		return new EnumValueOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecated()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDebugRedact()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EnumValueOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EnumValueOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Deprecated != other.Deprecated)
		{
			return false;
		}
		if (!object.Equals(Features, other.Features))
		{
			return false;
		}
		if (DebugRedact != other.DebugRedact)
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
		if (HasDeprecated)
		{
			num ^= Deprecated.GetHashCode();
		}
		if (features_ != null)
		{
			num ^= Features.GetHashCode();
		}
		if (HasDebugRedact)
		{
			num ^= DebugRedact.GetHashCode();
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
		if (HasDeprecated)
		{
			output.WriteRawTag(8);
			output.WriteBool(Deprecated);
		}
		if (features_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(Features);
		}
		if (HasDebugRedact)
		{
			output.WriteRawTag(24);
			output.WriteBool(DebugRedact);
		}
		if (featureSupport_ != null)
		{
			output.WriteRawTag(34);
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
		if (HasDeprecated)
		{
			num += 2;
		}
		if (features_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Features);
		}
		if (HasDebugRedact)
		{
			num += 2;
		}
		if (featureSupport_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FeatureSupport);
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
	public void MergeFrom(EnumValueOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasDeprecated)
		{
			Deprecated = other.Deprecated;
		}
		if (other.features_ != null)
		{
			if (features_ == null)
			{
				Features = new FeatureSet();
			}
			Features.MergeFrom(other.Features);
		}
		if (other.HasDebugRedact)
		{
			DebugRedact = other.DebugRedact;
		}
		if (other.featureSupport_ != null)
		{
			if (featureSupport_ == null)
			{
				FeatureSupport = new FieldOptions.Types.FeatureSupport();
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
				Deprecated = input.ReadBool();
				break;
			case 18u:
				if (features_ == null)
				{
					Features = new FeatureSet();
				}
				input.ReadMessage(Features);
				break;
			case 24u:
				DebugRedact = input.ReadBool();
				break;
			case 34u:
				if (featureSupport_ == null)
				{
					FeatureSupport = new FieldOptions.Types.FeatureSupport();
				}
				input.ReadMessage(FeatureSupport);
				break;
			case 7994u:
				uninterpretedOption_.AddEntriesFrom(ref input, _repeated_uninterpretedOption_codec);
				break;
			}
		}
	}

	public TValue GetExtension<TValue>(Extension<EnumValueOptions, TValue> extension)
	{
		return ExtensionSet.Get(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<EnumValueOptions, TValue> extension)
	{
		return ExtensionSet.Get(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<EnumValueOptions, TValue> extension)
	{
		return ExtensionSet.GetOrInitialize(ref _extensions, extension);
	}

	public void SetExtension<TValue>(Extension<EnumValueOptions, TValue> extension, TValue value)
	{
		ExtensionSet.Set(ref _extensions, extension, value);
	}

	public bool HasExtension<TValue>(Extension<EnumValueOptions, TValue> extension)
	{
		return ExtensionSet.Has(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(Extension<EnumValueOptions, TValue> extension)
	{
		ExtensionSet.Clear(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(RepeatedExtension<EnumValueOptions, TValue> extension)
	{
		ExtensionSet.Clear(ref _extensions, extension);
	}
}
