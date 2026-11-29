using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class FeatureSetDefaults : IMessage<FeatureSetDefaults>, IMessage, IEquatable<FeatureSetDefaults>, IDeepCloneable<FeatureSetDefaults>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		[DebuggerDisplay("{ToString(),nq}")]
		public sealed class FeatureSetEditionDefault : IMessage<FeatureSetEditionDefault>, IMessage, IEquatable<FeatureSetEditionDefault>, IDeepCloneable<FeatureSetEditionDefault>, IBufferMessage
		{
			private static readonly MessageParser<FeatureSetEditionDefault> _parser = new MessageParser<FeatureSetEditionDefault>(() => new FeatureSetEditionDefault());

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int EditionFieldNumber = 3;

			private static readonly Edition EditionDefaultValue = Edition.Unknown;

			private Edition edition_;

			public const int OverridableFeaturesFieldNumber = 4;

			private FeatureSet overridableFeatures_;

			public const int FixedFeaturesFieldNumber = 5;

			private FeatureSet fixedFeatures_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FeatureSetEditionDefault> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => FeatureSetDefaults.Descriptor.NestedTypes[0];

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
			public FeatureSet OverridableFeatures
			{
				get
				{
					return overridableFeatures_;
				}
				set
				{
					overridableFeatures_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FeatureSet FixedFeatures
			{
				get
				{
					return fixedFeatures_;
				}
				set
				{
					fixedFeatures_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FeatureSetEditionDefault()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FeatureSetEditionDefault(FeatureSetEditionDefault other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				edition_ = other.edition_;
				overridableFeatures_ = ((other.overridableFeatures_ != null) ? other.overridableFeatures_.Clone() : null);
				fixedFeatures_ = ((other.fixedFeatures_ != null) ? other.fixedFeatures_.Clone() : null);
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FeatureSetEditionDefault Clone()
			{
				return new FeatureSetEditionDefault(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearEdition()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as FeatureSetEditionDefault);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(FeatureSetEditionDefault other)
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
				if (!object.Equals(OverridableFeatures, other.OverridableFeatures))
				{
					return false;
				}
				if (!object.Equals(FixedFeatures, other.FixedFeatures))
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
				if (overridableFeatures_ != null)
				{
					num ^= OverridableFeatures.GetHashCode();
				}
				if (fixedFeatures_ != null)
				{
					num ^= FixedFeatures.GetHashCode();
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
				if (HasEdition)
				{
					output.WriteRawTag(24);
					output.WriteEnum((int)Edition);
				}
				if (overridableFeatures_ != null)
				{
					output.WriteRawTag(34);
					output.WriteMessage(OverridableFeatures);
				}
				if (fixedFeatures_ != null)
				{
					output.WriteRawTag(42);
					output.WriteMessage(FixedFeatures);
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
				if (overridableFeatures_ != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(OverridableFeatures);
				}
				if (fixedFeatures_ != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(FixedFeatures);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FeatureSetEditionDefault other)
			{
				if (other == null)
				{
					return;
				}
				if (other.HasEdition)
				{
					Edition = other.Edition;
				}
				if (other.overridableFeatures_ != null)
				{
					if (overridableFeatures_ == null)
					{
						OverridableFeatures = new FeatureSet();
					}
					OverridableFeatures.MergeFrom(other.OverridableFeatures);
				}
				if (other.fixedFeatures_ != null)
				{
					if (fixedFeatures_ == null)
					{
						FixedFeatures = new FeatureSet();
					}
					FixedFeatures.MergeFrom(other.FixedFeatures);
				}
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
						_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
						break;
					case 24u:
						Edition = (Edition)input.ReadEnum();
						break;
					case 34u:
						if (overridableFeatures_ == null)
						{
							OverridableFeatures = new FeatureSet();
						}
						input.ReadMessage(OverridableFeatures);
						break;
					case 42u:
						if (fixedFeatures_ == null)
						{
							FixedFeatures = new FeatureSet();
						}
						input.ReadMessage(FixedFeatures);
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<FeatureSetDefaults> _parser = new MessageParser<FeatureSetDefaults>(() => new FeatureSetDefaults());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int DefaultsFieldNumber = 1;

	private static readonly FieldCodec<Types.FeatureSetEditionDefault> _repeated_defaults_codec = FieldCodec.ForMessage(10u, Types.FeatureSetEditionDefault.Parser);

	private readonly RepeatedField<Types.FeatureSetEditionDefault> defaults_ = new RepeatedField<Types.FeatureSetEditionDefault>();

	public const int MinimumEditionFieldNumber = 4;

	private static readonly Edition MinimumEditionDefaultValue = Edition.Unknown;

	private Edition minimumEdition_;

	public const int MaximumEditionFieldNumber = 5;

	private static readonly Edition MaximumEditionDefaultValue = Edition.Unknown;

	private Edition maximumEdition_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FeatureSetDefaults> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => DescriptorReflection.Descriptor.MessageTypes[20];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Types.FeatureSetEditionDefault> Defaults => defaults_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Edition MinimumEdition
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return minimumEdition_;
			}
			return MinimumEditionDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			minimumEdition_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinimumEdition => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Edition MaximumEdition
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return maximumEdition_;
			}
			return MaximumEditionDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			maximumEdition_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaximumEdition => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FeatureSetDefaults()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FeatureSetDefaults(FeatureSetDefaults other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		defaults_ = other.defaults_.Clone();
		minimumEdition_ = other.minimumEdition_;
		maximumEdition_ = other.maximumEdition_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FeatureSetDefaults Clone()
	{
		return new FeatureSetDefaults(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinimumEdition()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaximumEdition()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FeatureSetDefaults);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FeatureSetDefaults other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!defaults_.Equals(other.defaults_))
		{
			return false;
		}
		if (MinimumEdition != other.MinimumEdition)
		{
			return false;
		}
		if (MaximumEdition != other.MaximumEdition)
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
		num ^= defaults_.GetHashCode();
		if (HasMinimumEdition)
		{
			num ^= MinimumEdition.GetHashCode();
		}
		if (HasMaximumEdition)
		{
			num ^= MaximumEdition.GetHashCode();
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
		defaults_.WriteTo(ref output, _repeated_defaults_codec);
		if (HasMinimumEdition)
		{
			output.WriteRawTag(32);
			output.WriteEnum((int)MinimumEdition);
		}
		if (HasMaximumEdition)
		{
			output.WriteRawTag(40);
			output.WriteEnum((int)MaximumEdition);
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
		num += defaults_.CalculateSize(_repeated_defaults_codec);
		if (HasMinimumEdition)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MinimumEdition);
		}
		if (HasMaximumEdition)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MaximumEdition);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FeatureSetDefaults other)
	{
		if (other != null)
		{
			defaults_.Add(other.defaults_);
			if (other.HasMinimumEdition)
			{
				MinimumEdition = other.MinimumEdition;
			}
			if (other.HasMaximumEdition)
			{
				MaximumEdition = other.MaximumEdition;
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
			case 10u:
				defaults_.AddEntriesFrom(ref input, _repeated_defaults_codec);
				break;
			case 32u:
				MinimumEdition = (Edition)input.ReadEnum();
				break;
			case 40u:
				MaximumEdition = (Edition)input.ReadEnum();
				break;
			}
		}
	}
}
