using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Google.Protobuf.Compiler;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class CodeGeneratorResponse : IMessage<CodeGeneratorResponse>, IMessage, IEquatable<CodeGeneratorResponse>, IDeepCloneable<CodeGeneratorResponse>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum Feature
		{
			[OriginalName("FEATURE_NONE")]
			None,
			[OriginalName("FEATURE_PROTO3_OPTIONAL")]
			Proto3Optional,
			[OriginalName("FEATURE_SUPPORTS_EDITIONS")]
			SupportsEditions
		}

		[DebuggerDisplay("{ToString(),nq}")]
		public sealed class File : IMessage<File>, IMessage, IEquatable<File>, IDeepCloneable<File>, IBufferMessage
		{
			private static readonly MessageParser<File> _parser = new MessageParser<File>(() => new File());

			private UnknownFieldSet _unknownFields;

			public const int NameFieldNumber = 1;

			private static readonly string NameDefaultValue = "";

			private string name_;

			public const int InsertionPointFieldNumber = 2;

			private static readonly string InsertionPointDefaultValue = "";

			private string insertionPoint_;

			public const int ContentFieldNumber = 15;

			private static readonly string ContentDefaultValue = "";

			private string content_;

			public const int GeneratedCodeInfoFieldNumber = 16;

			private GeneratedCodeInfo generatedCodeInfo_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<File> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => CodeGeneratorResponse.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string Name
			{
				get
				{
					return name_ ?? NameDefaultValue;
				}
				set
				{
					name_ = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasName => name_ != null;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string InsertionPoint
			{
				get
				{
					return insertionPoint_ ?? InsertionPointDefaultValue;
				}
				set
				{
					insertionPoint_ = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasInsertionPoint => insertionPoint_ != null;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string Content
			{
				get
				{
					return content_ ?? ContentDefaultValue;
				}
				set
				{
					content_ = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasContent => content_ != null;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GeneratedCodeInfo GeneratedCodeInfo
			{
				get
				{
					return generatedCodeInfo_;
				}
				set
				{
					generatedCodeInfo_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public File()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public File(File other)
				: this()
			{
				name_ = other.name_;
				insertionPoint_ = other.insertionPoint_;
				content_ = other.content_;
				generatedCodeInfo_ = ((other.generatedCodeInfo_ != null) ? other.generatedCodeInfo_.Clone() : null);
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public File Clone()
			{
				return new File(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearName()
			{
				name_ = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearInsertionPoint()
			{
				insertionPoint_ = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearContent()
			{
				content_ = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as File);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(File other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (Name != other.Name)
				{
					return false;
				}
				if (InsertionPoint != other.InsertionPoint)
				{
					return false;
				}
				if (Content != other.Content)
				{
					return false;
				}
				if (!object.Equals(GeneratedCodeInfo, other.GeneratedCodeInfo))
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
				if (HasName)
				{
					num ^= Name.GetHashCode();
				}
				if (HasInsertionPoint)
				{
					num ^= InsertionPoint.GetHashCode();
				}
				if (HasContent)
				{
					num ^= Content.GetHashCode();
				}
				if (generatedCodeInfo_ != null)
				{
					num ^= GeneratedCodeInfo.GetHashCode();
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
				if (HasName)
				{
					output.WriteRawTag(10);
					output.WriteString(Name);
				}
				if (HasInsertionPoint)
				{
					output.WriteRawTag(18);
					output.WriteString(InsertionPoint);
				}
				if (HasContent)
				{
					output.WriteRawTag(122);
					output.WriteString(Content);
				}
				if (generatedCodeInfo_ != null)
				{
					output.WriteRawTag(130, 1);
					output.WriteMessage(GeneratedCodeInfo);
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
				if (HasName)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(Name);
				}
				if (HasInsertionPoint)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(InsertionPoint);
				}
				if (HasContent)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(Content);
				}
				if (generatedCodeInfo_ != null)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(GeneratedCodeInfo);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(File other)
			{
				if (other == null)
				{
					return;
				}
				if (other.HasName)
				{
					Name = other.Name;
				}
				if (other.HasInsertionPoint)
				{
					InsertionPoint = other.InsertionPoint;
				}
				if (other.HasContent)
				{
					Content = other.Content;
				}
				if (other.generatedCodeInfo_ != null)
				{
					if (generatedCodeInfo_ == null)
					{
						GeneratedCodeInfo = new GeneratedCodeInfo();
					}
					GeneratedCodeInfo.MergeFrom(other.GeneratedCodeInfo);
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
					case 10u:
						Name = input.ReadString();
						break;
					case 18u:
						InsertionPoint = input.ReadString();
						break;
					case 122u:
						Content = input.ReadString();
						break;
					case 130u:
						if (generatedCodeInfo_ == null)
						{
							GeneratedCodeInfo = new GeneratedCodeInfo();
						}
						input.ReadMessage(GeneratedCodeInfo);
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<CodeGeneratorResponse> _parser = new MessageParser<CodeGeneratorResponse>(() => new CodeGeneratorResponse());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ErrorFieldNumber = 1;

	private static readonly string ErrorDefaultValue = "";

	private string error_;

	public const int SupportedFeaturesFieldNumber = 2;

	private static readonly ulong SupportedFeaturesDefaultValue = 0uL;

	private ulong supportedFeatures_;

	public const int MinimumEditionFieldNumber = 3;

	private static readonly int MinimumEditionDefaultValue = 0;

	private int minimumEdition_;

	public const int MaximumEditionFieldNumber = 4;

	private static readonly int MaximumEditionDefaultValue = 0;

	private int maximumEdition_;

	public const int FileFieldNumber = 15;

	private static readonly FieldCodec<Types.File> _repeated_file_codec = FieldCodec.ForMessage(122u, Types.File.Parser);

	private readonly RepeatedField<Types.File> file_ = new RepeatedField<Types.File>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CodeGeneratorResponse> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => PluginReflection.Descriptor.MessageTypes[2];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Error
	{
		get
		{
			return error_ ?? ErrorDefaultValue;
		}
		set
		{
			error_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasError => error_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong SupportedFeatures
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return supportedFeatures_;
			}
			return SupportedFeaturesDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			supportedFeatures_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSupportedFeatures => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MinimumEdition
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return minimumEdition_;
			}
			return MinimumEditionDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			minimumEdition_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinimumEdition => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaximumEdition
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return maximumEdition_;
			}
			return MaximumEditionDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			maximumEdition_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaximumEdition => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Types.File> File => file_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CodeGeneratorResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CodeGeneratorResponse(CodeGeneratorResponse other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		error_ = other.error_;
		supportedFeatures_ = other.supportedFeatures_;
		minimumEdition_ = other.minimumEdition_;
		maximumEdition_ = other.maximumEdition_;
		file_ = other.file_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CodeGeneratorResponse Clone()
	{
		return new CodeGeneratorResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearError()
	{
		error_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSupportedFeatures()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinimumEdition()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaximumEdition()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CodeGeneratorResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CodeGeneratorResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Error != other.Error)
		{
			return false;
		}
		if (SupportedFeatures != other.SupportedFeatures)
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
		if (!file_.Equals(other.file_))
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
		if (HasError)
		{
			num ^= Error.GetHashCode();
		}
		if (HasSupportedFeatures)
		{
			num ^= SupportedFeatures.GetHashCode();
		}
		if (HasMinimumEdition)
		{
			num ^= MinimumEdition.GetHashCode();
		}
		if (HasMaximumEdition)
		{
			num ^= MaximumEdition.GetHashCode();
		}
		num ^= file_.GetHashCode();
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
		if (HasError)
		{
			output.WriteRawTag(10);
			output.WriteString(Error);
		}
		if (HasSupportedFeatures)
		{
			output.WriteRawTag(16);
			output.WriteUInt64(SupportedFeatures);
		}
		if (HasMinimumEdition)
		{
			output.WriteRawTag(24);
			output.WriteInt32(MinimumEdition);
		}
		if (HasMaximumEdition)
		{
			output.WriteRawTag(32);
			output.WriteInt32(MaximumEdition);
		}
		file_.WriteTo(ref output, _repeated_file_codec);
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
		if (HasError)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Error);
		}
		if (HasSupportedFeatures)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(SupportedFeatures);
		}
		if (HasMinimumEdition)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinimumEdition);
		}
		if (HasMaximumEdition)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaximumEdition);
		}
		num += file_.CalculateSize(_repeated_file_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodeGeneratorResponse other)
	{
		if (other != null)
		{
			if (other.HasError)
			{
				Error = other.Error;
			}
			if (other.HasSupportedFeatures)
			{
				SupportedFeatures = other.SupportedFeatures;
			}
			if (other.HasMinimumEdition)
			{
				MinimumEdition = other.MinimumEdition;
			}
			if (other.HasMaximumEdition)
			{
				MaximumEdition = other.MaximumEdition;
			}
			file_.Add(other.file_);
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
				Error = input.ReadString();
				break;
			case 16u:
				SupportedFeatures = input.ReadUInt64();
				break;
			case 24u:
				MinimumEdition = input.ReadInt32();
				break;
			case 32u:
				MaximumEdition = input.ReadInt32();
				break;
			case 122u:
				file_.AddEntriesFrom(ref input, _repeated_file_codec);
				break;
			}
		}
	}
}
